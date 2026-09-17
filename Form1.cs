using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace SplitMediaFiles;

public partial class Form1 : Form
{
    private static readonly string[] AudioExtensions =
        [".mp3", ".wav", ".aac", ".m4a", ".flac", ".ogg", ".opus", ".wma"];
    private static readonly string[] VideoExtensions =
        [".mp4", ".m4v", ".mov", ".mkv", ".avi", ".webm", ".flv", ".wmv"];

    // FFmpeg can decode these (RealVideo/RealAudio) but has no encoder/muxer for them, so they're
    // accepted as input only — never valid as an output extension.
    private static readonly string[] InputOnlyVideoExtensions = [".rm", ".rmvb"];

    private sealed record Segment(TimeSpan Start, TimeSpan End, bool IsFirst, bool IsLast);

    private Process? _ffmpegProcess;
    private bool _cancelRequested;
    private string? _lastLogFile;
    private string? _firstOutputFile;
    private List<string> _currentOutputFiles = [];

    // Once a split has actually been started this session, stop auto-picking a default Output
    // File Type for unsupported input extensions (e.g. .rm/.rmvb) - respect whatever the user
    // already has selected instead.
    private bool _hasStartedASplit;

    public Form1()
    {
        InitializeComponent();

        // Lock the minimum window size to the size laid out in the designer, computed here
        // (rather than hardcoded) so it accounts for the current display's DPI/font scaling.
        // The window can still be made larger, and can still be minimized.
        MinimumSize = Size;

        toolTip.SetToolTip(txtMediaFile,
            "Supported input formats:\n" +
            $"Audio: {string.Join(", ", AudioExtensions)}\n" +
            $"Video: {string.Join(", ", VideoExtensions)}\n" +
            $"Video (input only): {string.Join(", ", InputOnlyVideoExtensions)}");
        toolTip.SetToolTip(cboOutputFileType,
            "Supported output formats:\n" +
            $"Audio: {string.Join(", ", AudioExtensions)}\n" +
            $"Video: {string.Join(", ", VideoExtensions)}");
        toolTip.SetToolTip(txtOutputFile,
            "Typing your own extension here overrides the Output File Type selection.");

        // Populate before wiring SelectedIndexChanged so the initial default doesn't fire it.
        cboOutputFileType.Items.AddRange(AudioExtensions.Concat(VideoExtensions).Cast<object>().ToArray());
        cboOutputFileType.SelectedIndex = 0;

        try
        {
            string iconPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "SplitMediaFiles.ico");
            if (File.Exists(iconPath))
                Icon = new Icon(iconPath);
        }
        catch { }

        btnBrowseForMediaFile.Click += BtnBrowseForMediaFile_Click;
        btnBrowseForOutputFile.Click += BtnBrowseForOutputFile_Click;
        btnBrowseOutputFolder.Click += BtnBrowseOutputFolder_Click;
        cboOutputFileType.SelectedIndexChanged += CboOutputFileType_SelectedIndexChanged;
        btnCancel.Click += BtnCancel_Click;
        btnOpenFile.Click += BtnOpenFile_Click;
        btnOpenFolder.Click += BtnOpenFolder_Click;
        btnOpenLogFile.Click += BtnOpenLogFile_Click;

        txtMediaFile.TextChanged += TxtMediaFile_TextChanged;
        txtMediaFile.Leave += (_, _) => UpdateMediaLength();
        txtOutputFile.TextChanged += TxtOutputFile_TextChanged;

        chkUseTheCompleteFile.CheckedChanged += ChkUseTheCompleteFile_CheckedChanged;
        chkSplitIntoSegments.CheckedChanged += ChkSplitIntoSegments_CheckedChanged;
        optSegmentLength.CheckedChanged += (_, _) => UpdateSegmentModeControls();
        optNumberOfSegments.CheckedChanged += (_, _) => UpdateSegmentModeControls();

        // Drag & drop a file either straight onto the Media File textbox or anywhere else in the
        // Input group box.
        txtMediaFile.AllowDrop = true;
        txtMediaFile.DragEnter += OnMediaFileDragEnter;
        txtMediaFile.DragDrop += TxtMediaFile_DragDrop;
        grpInput.AllowDrop = true;
        grpInput.DragEnter += OnMediaFileDragEnter;
        grpInput.DragDrop += TxtMediaFile_DragDrop;

        // Initial visibility matches the checkbox/radio defaults set in the designer.
        ChkSplitIntoSegments_CheckedChanged(this, EventArgs.Empty);

        // Allow launching with a file path as an argument (e.g. a shortcut or Send To entry).
        string[] args = Environment.GetCommandLineArgs();
        if (args.Length > 1 && File.Exists(args[1]))
        {
            txtMediaFile.Text = args[1];
            UpdateMediaLength();
        }
    }

    private static void OnMediaFileDragEnter(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetDataPresent(DataFormats.FileDrop) == true)
            e.Effect = DragDropEffects.Copy;
    }

    private void TxtMediaFile_DragDrop(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetData(DataFormats.FileDrop) is not string[] files || files.Length == 0) return;
        txtMediaFile.Text = files[0];
        UpdateMediaLength();
    }

    private void ChkUseTheCompleteFile_CheckedChanged(object? sender, EventArgs e)
    {
        bool show = !chkUseTheCompleteFile.Checked;
        lblInputStart.Visible = show;
        txtInputStart.Visible = show;
        lblInputEnd.Visible = show;
        txtInputEnd.Visible = show;
        lblFadeIn.Visible = show;
        txtFadeInLength.Visible = show;
        lblFadeOut.Visible = show;
        txtFadeOutLength.Visible = show;
    }

    private void ChkSplitIntoSegments_CheckedChanged(object? sender, EventArgs e)
    {
        bool show = chkSplitIntoSegments.Checked;
        optSegmentLength.Visible = show;
        optNumberOfSegments.Visible = show;
        txtSegmentLenght.Visible = show;
        txtNoOfSegments.Visible = show;
        if (show) UpdateSegmentModeControls();
    }

    private void UpdateSegmentModeControls()
    {
        txtSegmentLenght.Enabled = optSegmentLength.Checked;
        txtNoOfSegments.Enabled = optNumberOfSegments.Checked;
    }

    private void TxtMediaFile_TextChanged(object? sender, EventArgs e)
    {
        // Strip surrounding quotes (Windows Explorer copies paths with quotes)
        string text = txtMediaFile.Text;
        if (text.Length >= 2 && text[0] == '"' && text[^1] == '"')
        {
            txtMediaFile.Text = text[1..^1]; // fires TextChanged again; let that call do the work
            return;
        }

        string media = text.Trim();
        if (!string.IsNullOrEmpty(media))
        {
            txtOutputFile.Text = Path.GetFileNameWithoutExtension(media);

            string inputExt = Path.GetExtension(media);
            if (!string.IsNullOrEmpty(inputExt) && !TrySelectComboExtension(inputExt) && !_hasStartedASplit)
            {
                // Input type isn't a valid output (e.g. .rm/.rmvb) - default to a sensible video
                // format, but only before the user's first split this session; once they've split
                // at least once, respect whatever they already have selected instead.
                TrySelectComboExtension(".mp4");
            }
        }
    }

    private void TxtOutputFile_TextChanged(object? sender, EventArgs e)
    {
        string text = txtOutputFile.Text;
        if (text.Length >= 2 && text[0] == '"' && text[^1] == '"')
        {
            txtOutputFile.Text = text[1..^1];
            return;
        }

        // Keep the combo in sync when the user types a name that already ends in a supported
        // extension - it just reflects what's typed, it doesn't force anything.
        string typedExt = Path.GetExtension(text);
        if (!string.IsNullOrEmpty(typedExt))
            TrySelectComboExtension(typedExt);
    }

    /// <summary>Selects the matching item in the Output File Type combo, if that extension is one of its choices.</summary>
    private bool TrySelectComboExtension(string ext)
    {
        for (int i = 0; i < cboOutputFileType.Items.Count; i++)
        {
            if (string.Equals(cboOutputFileType.Items[i] as string, ext, StringComparison.OrdinalIgnoreCase))
            {
                cboOutputFileType.SelectedIndex = i;
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// Changing the Output File Type replaces whatever extension is currently on the Output File
    /// Name field (same convention as a typical Save As "type" dropdown).
    /// </summary>
    private void CboOutputFileType_SelectedIndexChanged(object? sender, EventArgs e)
    {
        string name = txtOutputFile.Text.Trim();
        if (string.IsNullOrEmpty(name)) return;

        string? newExt = cboOutputFileType.SelectedItem as string;
        if (string.IsNullOrEmpty(newExt)) return;

        txtOutputFile.Text = Path.GetFileNameWithoutExtension(name) + newExt;
    }

    /// <summary>
    /// The Output Folder textbox, falling back to the configured default output folder
    /// (Setup → Settings...), and finally to the Media File's own folder if neither is set.
    /// </summary>
    private string GetEffectiveOutputFolder(string media)
    {
        string folder = txtOutputFolder.Text.Trim();
        if (!string.IsNullOrEmpty(folder)) return folder;

        string defaultFolder = AppSettings.DefaultOutputFolder;
        if (!string.IsNullOrEmpty(defaultFolder)) return defaultFolder;

        return Path.GetDirectoryName(media) ?? "";
    }

    private void BtnBrowseOutputFolder_Click(object? sender, EventArgs e)
    {
        using var dlg = new FolderBrowserDialog { Description = "Select output folder" };

        string current = GetEffectiveOutputFolder(txtMediaFile.Text.Trim());
        if (Directory.Exists(current)) dlg.SelectedPath = current;

        if (dlg.ShowDialog() != DialogResult.OK) return;
        txtOutputFolder.Text = dlg.SelectedPath;
    }

    private void BtnBrowseForMediaFile_Click(object? sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog
        {
            Title = "Select media file",
            Filter = BuildMediaFilter()
        };

        if (dlg.ShowDialog() != DialogResult.OK) return;
        txtMediaFile.Text = dlg.FileName;
        UpdateMediaLength();
    }

    /// <summary>
    /// Refreshes the "Length: ..." label from the current Media File. Triggered when the user
    /// leaves the textbox (typed/pasted a path) or right after picking one via the browse dialog —
    /// not on every keystroke, since that would spawn ffprobe far too often.
    /// </summary>
    private async void UpdateMediaLength()
    {
        string media = txtMediaFile.Text.Trim();
        if (string.IsNullOrEmpty(media) || !File.Exists(media))
        {
            lblLength.Text = "";
            return;
        }

        string? ffmpeg = FindFFmpeg();
        if (ffmpeg == null)
        {
            lblLength.Text = "";
            return;
        }

        TimeSpan duration = await Task.Run(() => GetMediaDuration(ffmpeg, media));

        // The textbox may have changed again while probing; don't overwrite with stale info.
        if (txtMediaFile.Text.Trim() != media) return;

        lblLength.Text = duration > TimeSpan.Zero ? $"Length: {FormatLengthDisplay(duration)}" : "";
    }

    /// <summary>"1:48:12" once an hour is reached, "3:48" under an hour, "59 s" under a minute.</summary>
    private static string FormatLengthDisplay(TimeSpan t)
    {
        // Round to whole seconds first so the bucket (h/m/s) is chosen from the displayed value,
        // not the raw fractional one — otherwise e.g. 59.6s would show "60 s" instead of "1:00".
        int totalSeconds = (int)Math.Round(t.TotalSeconds, MidpointRounding.AwayFromZero);
        int hours = totalSeconds / 3600;
        int minutes = totalSeconds % 3600 / 60;
        int seconds = totalSeconds % 60;

        if (hours >= 1) return $"{hours}:{minutes:D2}:{seconds:D2}";
        if (minutes >= 1) return $"{minutes}:{seconds:D2}";
        return $"{seconds} s";
    }

    private static string BuildMediaFilter()
    {
        string allPattern = string.Join(";",
            AudioExtensions.Concat(VideoExtensions).Concat(InputOnlyVideoExtensions).Select(e => $"*{e}"));
        return $"Media files ({allPattern})|{allPattern}|All files (*.*)|*.*";
    }

    private void BtnBrowseForOutputFile_Click(object? sender, EventArgs e)
    {
        using var dlg = new SaveFileDialog
        {
            Title = "Save output file as",
            Filter = "All files (*.*)|*.*",
            OverwritePrompt = false
        };

        string name = txtOutputFile.Text.Trim();
        if (!string.IsNullOrEmpty(name))
        {
            string ext = cboOutputFileType.SelectedItem as string ?? AudioExtensions[0];
            dlg.FileName = Path.HasExtension(name) ? name : name + ext;
        }

        string folder = GetEffectiveOutputFolder(txtMediaFile.Text.Trim());
        if (Directory.Exists(folder)) dlg.InitialDirectory = folder;

        if (dlg.ShowDialog() != DialogResult.OK) return;

        txtOutputFolder.Text = Path.GetDirectoryName(dlg.FileName) ?? "";
        txtOutputFile.Text = Path.GetFileNameWithoutExtension(dlg.FileName);
        TrySelectComboExtension(Path.GetExtension(dlg.FileName));
    }

    private async void btnSplit_Click(object sender, EventArgs e)
    {
        string media = txtMediaFile.Text.Trim();
        string outputName = txtOutputFile.Text.Trim();

        if (string.IsNullOrEmpty(media) || !File.Exists(media))
        {
            MessageBox.Show("Please select a valid media file.", "Split Media Files", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (string.IsNullOrEmpty(outputName))
        {
            MessageBox.Show("Please specify an output file name.", "Split Media Files", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // A manually-typed extension in the name wins over the Output File Type combo.
        string outputFileName = Path.HasExtension(outputName)
            ? outputName
            : outputName + (cboOutputFileType.SelectedItem as string ?? AudioExtensions[0]);
        string output = Path.Combine(GetEffectiveOutputFolder(media), outputFileName);

        string inputExt = Path.GetExtension(media).ToLowerInvariant();
        string outputExt = Path.GetExtension(output).ToLowerInvariant();
        bool inputIsAudio = AudioExtensions.Contains(inputExt);
        bool inputIsVideo = VideoExtensions.Contains(inputExt) || InputOnlyVideoExtensions.Contains(inputExt);
        bool outputIsAudio = AudioExtensions.Contains(outputExt);
        bool outputIsVideo = VideoExtensions.Contains(outputExt);

        if (!inputIsAudio && !inputIsVideo)
        {
            MessageBox.Show($"Unsupported input file type: {inputExt}", "Split Media Files", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (!outputIsAudio && !outputIsVideo)
        {
            MessageBox.Show($"Unsupported output file type: {outputExt}", "Split Media Files", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (inputIsAudio && outputIsVideo)
        {
            MessageBox.Show("Cannot create a video file from an audio file. Choose an audio output format instead.",
                "Split Media Files", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string? ffmpeg = FindFFmpeg();
        if (ffmpeg == null)
        {
            MessageBox.Show("FFmpeg not found. Place ffmpeg.exe next to this application or add it to PATH.",
                "Split Media Files", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        TimeSpan totalDuration = GetMediaDuration(ffmpeg, media);
        if (totalDuration <= TimeSpan.Zero)
        {
            MessageBox.Show("Could not determine the duration of the input file.", "Split Media Files", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        TimeSpan rangeStart = TimeSpan.Zero;
        TimeSpan rangeEnd = totalDuration;
        double fadeIn = 0, fadeOut = 0;

        if (!chkUseTheCompleteFile.Checked)
        {
            if (TryParseDuration(txtInputStart.Text, out var s)) rangeStart = s;
            if (TryParseDuration(txtInputEnd.Text, out var en)) rangeEnd = en;
            if (rangeEnd > totalDuration) rangeEnd = totalDuration;
            TryParseFade(txtFadeInLength.Text, out fadeIn);
            TryParseFade(txtFadeOutLength.Text, out fadeOut);
        }

        if (rangeStart < TimeSpan.Zero) rangeStart = TimeSpan.Zero;
        if (rangeEnd <= rangeStart)
        {
            MessageBox.Show("The end time must be after the start time.", "Split Media Files", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!TryBuildSegments(rangeStart, rangeEnd, out var segments, out string segError))
        {
            MessageBox.Show(segError, "Split Media Files", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        bool extractAudioOnly = !outputIsVideo;
        string codecArgs = GetCodecArgs(outputExt, outputIsVideo);

        var outputFiles = segments.Count == 1
            ? [output]
            : Enumerable.Range(1, segments.Count).Select(i => BuildSegmentFileName(output, i, segments.Count)).ToList();

        if (!EnsureOutputFolderExists(output)) return;

        var existing = outputFiles.Where(File.Exists).ToList();
        if (existing.Count > 0)
        {
            var answer = MessageBox.Show(
                (existing.Count == 1
                    ? $"The output file already exists:\n{existing[0]}"
                    : $"{existing.Count} of the output files already exist, e.g.:\n{existing[0]}")
                + "\n\nDo you want to overwrite it?",
                "File Already Exists", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

            if (answer != DialogResult.Yes) return;
        }

        _hasStartedASplit = true;
        btnSplit.Enabled = false;
        btnCancel.Enabled = true;
        btnOpenFile.Enabled = false;
        btnOpenFolder.Enabled = false;
        btnOpenLogFile.Enabled = false;
        _cancelRequested = false;
        progressBar.Value = 0;
        lblEstimatedRemaining.Text = "Estimated remaining time: —";
        _currentOutputFiles = outputFiles;

        string logDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SweWolfSoftware", "SplitMediaFiles", "Logs");
        Directory.CreateDirectory(logDir);
        _lastLogFile = Path.Combine(logDir, $"split_{DateTime.Now:yyyyMMdd_HHmmss}.log");
        btnOpenLogFile.Enabled = true;

        var jobs = new List<(string Output, string Args, TimeSpan Duration)>();
        for (int i = 0; i < segments.Count; i++)
        {
            var seg = segments[i];
            string args = BuildFfmpegArgs(media, outputFiles[i], seg, extractAudioOnly, codecArgs, fadeIn, fadeOut);
            jobs.Add((outputFiles[i], args, seg.End - seg.Start));
        }

        string header = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Input : {media}\n" +
                         string.Join("\n", outputFiles.Select(f => $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Output: {f}")) + "\n";

        try
        {
            await RunSplitAsync(ffmpeg, jobs, _lastLogFile, header);

            _firstOutputFile = outputFiles[0];
            btnOpenFile.Enabled = File.Exists(_firstOutputFile);
            btnOpenFolder.Enabled = true;
            progressBar.Value = progressBar.Maximum;
            lblEstimatedRemaining.Text = "Estimated remaining time: Done";
            MessageBox.Show(
                outputFiles.Count == 1
                    ? $"Split completed successfully!\n\nOutput file:\n{outputFiles[0]}"
                    : $"Split completed successfully!\n\n{outputFiles.Count} output files created.",
                "Split Media Files", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (OperationCanceledException)
        {
            progressBar.Value = 0;
            lblEstimatedRemaining.Text = "Estimated remaining time: —";
        }
        catch (Exception ex)
        {
            btnOpenFolder.Enabled = !string.IsNullOrEmpty(Path.GetDirectoryName(output));
            MessageBox.Show("Split failed: " + ex.Message, "Split Media Files", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnSplit.Enabled = true;
            btnCancel.Enabled = false;
            _ffmpegProcess = null;
        }
    }

    /// <summary>
    /// Computes the [start,end) window of every output file. When segmenting is off, this is a
    /// single segment covering the whole trimmed range. Segment math always operates on the
    /// already-trimmed range (Start at/End at), never the full original file.
    /// </summary>
    private bool TryBuildSegments(TimeSpan rangeStart, TimeSpan rangeEnd, out List<Segment> segments, out string error)
    {
        segments = [];
        error = "";

        TimeSpan rangeDuration = rangeEnd - rangeStart;
        if (rangeDuration <= TimeSpan.Zero)
        {
            error = "The selected range is empty.";
            return false;
        }

        if (!chkSplitIntoSegments.Checked)
        {
            segments.Add(new Segment(rangeStart, rangeEnd, true, true));
            return true;
        }

        if (optSegmentLength.Checked)
        {
            if (!TryParseDuration(txtSegmentLenght.Text, out TimeSpan length) || length <= TimeSpan.Zero)
            {
                error = "Enter a valid segment length (e.g. 7, 0:07, or 0:00:07).";
                return false;
            }

            TimeSpan cursor = rangeStart;
            while (cursor < rangeEnd)
            {
                TimeSpan segEnd = cursor + length;
                if (segEnd > rangeEnd) segEnd = rangeEnd;
                segments.Add(new Segment(cursor, segEnd, segments.Count == 0, segEnd >= rangeEnd));
                cursor = segEnd;
            }
        }
        else
        {
            if (!int.TryParse(txtNoOfSegments.Text.Trim(), out int count) || count < 2)
            {
                error = "Enter a number of segments greater than 1.";
                return false;
            }

            // Rounded to whole seconds by design: segment boundaries are computed in integer
            // seconds so a 20s range split 3 ways is 7s/7s/6s rather than fractional lengths.
            int totalSecs = (int)Math.Round(rangeDuration.TotalSeconds, MidpointRounding.AwayFromZero);
            if (totalSecs < count)
            {
                error = "The selected range is too short to split into that many segments.";
                return false;
            }

            int baseSecs = totalSecs / count;
            int remainder = totalSecs % count;

            TimeSpan cursor = rangeStart;
            for (int i = 0; i < count; i++)
            {
                int segSecs = baseSecs + (i < remainder ? 1 : 0);
                TimeSpan segEnd = cursor + TimeSpan.FromSeconds(segSecs);
                segments.Add(new Segment(cursor, segEnd, i == 0, i == count - 1));
                cursor = segEnd;
            }
        }

        return true;
    }

    /// <summary>
    /// Parses "7", "0:07", "0:00:07" and fractional/comma variants ("7.5", "7,5") as a duration.
    /// </summary>
    private static bool TryParseDuration(string? input, out TimeSpan result)
    {
        result = TimeSpan.Zero;
        if (string.IsNullOrWhiteSpace(input)) return false;

        string normalized = input.Trim().Replace(',', '.');
        var parts = normalized.Split(':');

        static bool TryNum(string s, out double v) => double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out v);

        if (parts.Length == 1 && TryNum(parts[0], out double secOnly) && secOnly >= 0)
        {
            result = TimeSpan.FromSeconds(secOnly);
            return true;
        }
        if (parts.Length == 2 && TryNum(parts[0], out double min) && TryNum(parts[1], out double sec) && min >= 0 && sec >= 0)
        {
            result = TimeSpan.FromSeconds(min * 60 + sec);
            return true;
        }
        if (parts.Length == 3 && TryNum(parts[0], out double hr) && TryNum(parts[1], out double mn) && TryNum(parts[2], out double sc) &&
            hr >= 0 && mn >= 0 && sc >= 0)
        {
            result = TimeSpan.FromSeconds(hr * 3600 + mn * 60 + sc);
            return true;
        }

        return false;
    }

    private static bool TryParseFade(string? input, out double seconds)
    {
        seconds = 0;
        if (string.IsNullOrWhiteSpace(input)) return false;
        string normalized = input.Trim().Replace(',', '.');
        if (!double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out double val)) return false;
        if (val <= 0) return false;
        seconds = val;
        return true;
    }

    /// <summary>
    /// Prompts to create the output folder (including any missing parent subfolders) if it
    /// doesn't exist yet. Returns false (without creating anything) if the user declines or the
    /// path has no folder component at all.
    /// </summary>
    private static bool EnsureOutputFolderExists(string outputPath)
    {
        string? folder = Path.GetDirectoryName(outputPath);
        if (string.IsNullOrEmpty(folder) || Directory.Exists(folder)) return true;

        var answer = MessageBox.Show(
            $"The folder \"{folder}\" does not exist.\n\nDo you want to create it now?",
            "Split Media Files", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

        if (answer != DialogResult.OK) return false;

        try
        {
            Directory.CreateDirectory(folder); // creates any missing intermediate subfolders too
            return true;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not create the folder:\n{folder}\n\n{ex.Message}",
                "Split Media Files", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }

    /// <summary>
    /// "Output.mp3" -&gt; "Output - part1.mp3". "Output??.mp3" -&gt; "Output01.mp3" ("?" wins over "#";
    /// the run's length sets the zero-padded width, widened only if more digits are needed).
    /// </summary>
    private static string BuildSegmentFileName(string outputPath, int index, int totalCount)
    {
        string dir = Path.GetDirectoryName(outputPath) ?? "";
        string nameNoExt = Path.GetFileNameWithoutExtension(outputPath);
        string ext = Path.GetExtension(outputPath);

        string finalName = ReplacePlaceholderRun(nameNoExt, '?', index, totalCount)
                         ?? ReplacePlaceholderRun(nameNoExt, '#', index, totalCount)
                         ?? $"{nameNoExt} - part{index}";

        return string.IsNullOrEmpty(dir) ? finalName + ext : Path.Combine(dir, finalName + ext);
    }

    private static string? ReplacePlaceholderRun(string name, char placeholder, int index, int totalCount)
    {
        int start = name.IndexOf(placeholder);
        if (start < 0) return null;

        int end = start;
        while (end < name.Length && name[end] == placeholder) end++;

        int runLength = end - start;
        int digitsNeeded = totalCount.ToString(CultureInfo.InvariantCulture).Length;
        int width = Math.Max(runLength, digitsNeeded);
        string numberStr = index.ToString(CultureInfo.InvariantCulture).PadLeft(width, '0');

        return name[..start] + numberStr + name[end..];
    }

    private static string GetCodecArgs(string outputExt, bool hasVideoOutput)
    {
        if (hasVideoOutput)
        {
            string videoCodec = outputExt switch
            {
                ".webm" => "-c:v libvpx-vp9",
                ".avi" => "-c:v mpeg4 -q:v 5",
                ".wmv" => "-c:v wmv2",
                _ => "-c:v libx264 -pix_fmt yuv420p", // .mp4 .m4v .mov .mkv .flv
            };
            string audioCodec = outputExt switch
            {
                ".webm" => "-c:a libopus",
                ".wmv" => "-c:a wmav2",
                ".avi" => "-c:a libmp3lame",
                _ => "-c:a aac -b:a 192k",
            };
            return $"{videoCodec} {audioCodec}";
        }

        return outputExt switch
        {
            ".mp3" => "-c:a libmp3lame -b:a 192k",
            ".wav" => "-c:a pcm_s16le",
            ".flac" => "-c:a flac",
            ".ogg" => "-c:a libvorbis",
            ".opus" => "-c:a libopus",
            ".wma" => "-c:a wmav2",
            _ => "-c:a aac -b:a 192k", // .aac .m4a
        };
    }

    /// <summary>
    /// Input-side -ss/-to with re-encoding (not -c copy): ffmpeg's default accurate_seek makes this
    /// exact, and re-encoding is required anyway to support fades and arbitrary output codecs.
    /// </summary>
    private static string BuildFfmpegArgs(string input, string output, Segment seg,
        bool extractAudioOnly, string codecArgs, double fadeInSecs, double fadeOutSecs)
    {
        var parts = new List<string>
        {
            "-y",
            $"-ss {seg.Start.TotalSeconds.ToString("F3", CultureInfo.InvariantCulture)}",
            $"-to {seg.End.TotalSeconds.ToString("F3", CultureInfo.InvariantCulture)}",
            $"-i \"{FfmpegPath(input)}\"",
        };

        if (extractAudioOnly) parts.Add("-vn");
        parts.Add(codecArgs);

        var audioFilters = new List<string>();
        if (seg.IsFirst && fadeInSecs > 0)
            audioFilters.Add($"afade=t=in:st=0:d={fadeInSecs.ToString("F3", CultureInfo.InvariantCulture)}");
        if (seg.IsLast && fadeOutSecs > 0)
        {
            double segDur = (seg.End - seg.Start).TotalSeconds;
            double st = Math.Max(0, segDur - fadeOutSecs);
            audioFilters.Add($"afade=t=out:st={st.ToString("F3", CultureInfo.InvariantCulture)}:d={fadeOutSecs.ToString("F3", CultureInfo.InvariantCulture)}");
        }
        if (audioFilters.Count > 0)
            parts.Add($"-af \"{string.Join(",", audioFilters)}\"");

        parts.Add($"\"{FfmpegPath(output)}\"");
        return string.Join(" ", parts);
    }

    private Task RunSplitAsync(string ffmpeg, List<(string Output, string Args, TimeSpan Duration)> jobs, string logFile, string logHeader)
    {
        return Task.Run(() =>
        {
            using var log = new StreamWriter(logFile, append: false, Encoding.UTF8);
            log.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] FFmpeg: {ffmpeg}");
            log.Write(logHeader);
            log.WriteLine();

            TimeSpan totalDuration = TimeSpan.FromSeconds(jobs.Sum(j => j.Duration.TotalSeconds));
            TimeSpan cumulativeCompleted = TimeSpan.Zero;
            var overallStart = DateTime.UtcNow;

            foreach (var job in jobs)
            {
                if (_cancelRequested) throw new OperationCanceledException();

                var psi = new ProcessStartInfo
                {
                    FileName = ffmpeg,
                    Arguments = job.Args,
                    UseShellExecute = false,
                    RedirectStandardError = true,
                    StandardErrorEncoding = Encoding.UTF8,
                    CreateNoWindow = true
                };

                using var process = new Process { StartInfo = psi };
                _ffmpegProcess = process;
                process.Start();

                log.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] -> {job.Output}");

                string? line;
                while ((line = process.StandardError.ReadLine()) != null)
                {
                    log.WriteLine(line);
                    var tm = Regex.Match(line, @"time=(\d+):(\d+):(\d+\.\d+)");
                    if (tm.Success && totalDuration > TimeSpan.Zero)
                    {
                        double segElapsed = int.Parse(tm.Groups[1].Value) * 3600
                                           + int.Parse(tm.Groups[2].Value) * 60
                                           + double.Parse(tm.Groups[3].Value, CultureInfo.InvariantCulture);
                        double overallElapsed = cumulativeCompleted.TotalSeconds + segElapsed;
                        double percent = Math.Min(overallElapsed / totalDuration.TotalSeconds, 1.0);
                        int progressValue = (int)(percent * 100);

                        string remaining = "—";
                        if (percent > 0.01)
                        {
                            var wallElapsed = DateTime.UtcNow - overallStart;
                            var left = TimeSpan.FromSeconds(wallElapsed.TotalSeconds / percent) - wallElapsed;
                            remaining = left.TotalSeconds < 60
                                ? $"{(int)left.TotalSeconds}s"
                                : $"{(int)left.TotalMinutes}m {left.Seconds}s";
                        }

                        Invoke(() =>
                        {
                            progressBar.Value = progressValue;
                            lblEstimatedRemaining.Text = $"Estimated remaining time: {remaining}";
                        });
                    }
                }

                process.WaitForExit();

                if (_cancelRequested)
                {
                    try { if (File.Exists(job.Output)) File.Delete(job.Output); } catch { }
                    throw new OperationCanceledException();
                }

                if (process.ExitCode != 0)
                    throw new Exception($"FFmpeg exited with code {process.ExitCode} while creating:\n{job.Output}");

                cumulativeCompleted += job.Duration;
            }
        });
    }

    private static TimeSpan GetMediaDuration(string ffmpeg, string mediaPath)
    {
        try
        {
            string ffprobe = DeriveFfprobePath(ffmpeg);
            var psi = new ProcessStartInfo(ffprobe,
                $"-v error -show_entries format=duration -of default=noprint_wrappers=1:nokey=1 \"{FfmpegPath(mediaPath)}\"")
            {
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            using var proc = Process.Start(psi);
            if (proc == null) return TimeSpan.Zero;
            string line = proc.StandardOutput.ReadLine() ?? "";
            proc.WaitForExit();
            return double.TryParse(line, NumberStyles.Float, CultureInfo.InvariantCulture, out double secs)
                ? TimeSpan.FromSeconds(secs)
                : TimeSpan.Zero;
        }
        catch { return TimeSpan.Zero; }
    }

    private static string DeriveFfprobePath(string ffmpeg)
    {
        string candidate = Path.Combine(Path.GetDirectoryName(ffmpeg) ?? "", "ffprobe.exe");
        return File.Exists(candidate) ? candidate : "ffprobe";
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (_ffmpegProcess != null && !_ffmpegProcess.HasExited)
        {
            var result = MessageBox.Show(
                "A split is in progress. If you close the application, the output file(s) will be deleted.",
                "Close Application",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.OK)
            {
                e.Cancel = true;
                return;
            }

            _cancelRequested = true;
            try { _ffmpegProcess.Kill(entireProcessTree: true); } catch { }

            foreach (string f in _currentOutputFiles)
            {
                try { if (File.Exists(f)) File.Delete(f); } catch { }
            }
        }

        base.OnFormClosing(e);
    }

    private void BtnCancel_Click(object? sender, EventArgs e)
    {
        var result = MessageBox.Show(
            "Are you sure you want to cancel the split?",
            "Cancel Split",
            MessageBoxButtons.OKCancel,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        if (result != DialogResult.OK) return;

        _cancelRequested = true;
        try { _ffmpegProcess?.Kill(entireProcessTree: true); } catch { }
    }

    private void BtnOpenFile_Click(object? sender, EventArgs e)
    {
        if (_firstOutputFile == null || !File.Exists(_firstOutputFile))
        {
            MessageBox.Show("File not found.", "Split Media Files", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        Process.Start(new ProcessStartInfo(_firstOutputFile) { UseShellExecute = true });
    }

    private void BtnOpenFolder_Click(object? sender, EventArgs e)
    {
        if (_firstOutputFile != null && File.Exists(_firstOutputFile))
        {
            Process.Start("explorer.exe", $"/select,\"{_firstOutputFile}\"");
            return;
        }
        string folder = GetEffectiveOutputFolder(txtMediaFile.Text.Trim());
        if (!string.IsNullOrEmpty(folder) && Directory.Exists(folder))
            Process.Start("explorer.exe", $"\"{folder}\"");
    }

    private void BtnOpenLogFile_Click(object? sender, EventArgs e)
    {
        if (_lastLogFile == null || !File.Exists(_lastLogFile))
        {
            MessageBox.Show("Log file not found.", "Split Media Files", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        Process.Start(new ProcessStartInfo(_lastLogFile) { UseShellExecute = true });
    }

    [System.Runtime.InteropServices.DllImport("kernel32.dll",
        CharSet = System.Runtime.InteropServices.CharSet.Unicode, SetLastError = true)]
    private static extern uint GetShortPathName(string lpszLongPath,
        StringBuilder lpszShortPath, uint cchBuffer);

    // Returns the 8.3 short path (always ASCII) so FFmpeg receives no Unicode in arguments.
    // Falls back to the original path if short names are unavailable on the volume.
    private static string FfmpegPath(string path)
    {
        var sb = new StringBuilder(512);
        uint n = GetShortPathName(path, sb, (uint)sb.Capacity);
        return (n > 0 && n < sb.Capacity) ? sb.ToString() : path;
    }

    private static string? FindFFmpeg()
    {
        string local = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ffmpeg.exe");
        if (File.Exists(local)) return local;

        foreach (string dir in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator))
        {
            string candidate = Path.Combine(dir.Trim(), "ffmpeg.exe");
            if (File.Exists(candidate)) return candidate;
        }

        string common = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
            "FFmpeg", "bin", "ffmpeg.exe");
        if (File.Exists(common)) return common;

        return null;
    }

    private void menuCreateShortcut_Click(object? sender, EventArgs e)
    {
        using var form = new CreateShortcutForm(Application.ExecutablePath);
        form.ShowDialog(this);
    }

    private void menuSettings_Click(object? sender, EventArgs e)
    {
        using var form = new SettingsForm();
        form.ShowDialog(this);
    }

    private void aboutToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        using var form = new AboutForm();
        form.ShowDialog(this);
    }
}
