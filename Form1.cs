using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace SplitMediaFiles;

public partial class Form1 : Form
{
    // Caption for the app's message boxes (same as the window title)
    internal const string AppTitle = "Split Media Files";

    private static readonly string[] AudioExtensions =
        [".mp3", ".wav", ".aac", ".m4a", ".flac", ".ogg", ".opus", ".wma"];
    private static readonly string[] VideoExtensions =
        [".mp4", ".m4v", ".mov", ".mkv", ".avi", ".webm", ".flv", ".wmv"];

    // FFmpeg can decode these (RealVideo/RealAudio) but has no encoder/muxer for them, so they're
    // accepted as input only — never valid as an output extension.
    private static readonly string[] InputOnlyVideoExtensions = [".rm", ".rmvb"];

    /// <summary>One selectable entry in the Output File Type combo - displays as "ext - Description"
    /// (no leading dot), same "wrapper object + ToString()" convention as SoundLibrary's SoundOption.</summary>
    private sealed record FileTypeOption(string Extension, string Description)
    {
        public override string ToString() => $"{Extension.TrimStart('.')} - {Description}";
    }

    private static readonly Dictionary<string, string> FileTypeDescriptions = new()
    {
        [".mp3"] = "MP3 Audio File",
        [".wav"] = "WAV Audio File",
        [".aac"] = "AAC Audio File",
        [".m4a"] = "MPEG-4 Audio File",
        [".flac"] = "FLAC Audio File",
        [".ogg"] = "Ogg Vorbis Audio File",
        [".opus"] = "Opus Audio File",
        [".wma"] = "Windows Media Audio File",
        [".mp4"] = "MPEG-4 Video File",
        [".m4v"] = "MPEG-4 Video File",
        [".mov"] = "QuickTime Video File",
        [".mkv"] = "Matroska Video File",
        [".avi"] = "AVI Video File",
        [".webm"] = "WebM Video File",
        [".flv"] = "Flash Video File",
        [".wmv"] = "Windows Media Video File",
    };

    private sealed record Segment(TimeSpan Start, TimeSpan End, bool IsFirst, bool IsLast);

    /// <summary>Severity of a status message, used to color-code <see cref="txtStatus"/>.</summary>
    private enum StatusLevel { Info, Success, Warning, Error, InProgress }

    private Process? _ffmpegProcess;
    private Process? _scenedetectProcess;
    private bool _cancelRequested;
    private string? _lastLogFile;
    private string? _firstOutputFile;
    private List<string> _currentOutputFiles = [];

    // "Overwrite Existing File": the new file is made in a "_new" folder next to the original, and
    // _finishing is true while the original is being swapped for it. That step must never be
    // interrupted (Cancel or closing the window), or the original could end up missing.
    private string? _tempNewFolder;
    private bool _finishing;

    // Command-line mode (-ss and/or -to given): the trim runs on its own with "Overwrite Existing
    // File", no message boxes, and the app closes with one of these exit codes when done.
    private const int ExitSuccess = 0;
    private const int ExitFailed = -1;
    private const int ExitCanceled = -2;
    private bool _automated;
    private int _lastResult = ExitFailed;
    private string? _pendingStartError;

    // Once a split has actually been started this session, stop auto-picking a default Output
    // File Type for unsupported input extensions (e.g. .rm/.rmvb) - respect whatever the user
    // already has selected instead.
    private bool _hasStartedASplit;

    // Whichever of optSegmentLength/optNumberOfSegments was checked last - used to revert back
    // to it if the user picks Scene Detect but PySceneDetect turns out not to be installed.
    private RadioButton? _lastValidSegmentModeRadio;

    private string? _updateReleasePageUrl;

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
        toolTip.SetToolTip(chkTrimToRange,
            "Unchecked: use the complete file.\n" +
            "Checked: shows Start at/End at (and Fade in/out) fields to trim the file to a specific range.\n" +
            "Cannot be combined with Remove a Range.");
        toolTip.SetToolTip(chkRemoveRange,
            "Cuts a section out of the middle of the file: the part before Start at and the part after End at " +
            "are joined into one file.\n" +
            "Both Start at and End at are required. Fade out fades the end of the first part, and Fade in " +
            "fades the start of the second part; the length of the result is not changed by the fades.\n" +
            "Cannot be combined with Trim to a Range or Split into Segments.");
        toolTip.SetToolTip(chkOverwriteExistingFile,
            "Replaces output files that already exist.\n" +
            "Unchecked: an existing file is never overwritten.");
        toolTip.SetToolTip(btnSplit,
            "Starts converting/splitting/trimming the media file, depending on the options selected above.");

        // Populate before wiring SelectedIndexChanged so the initial default doesn't fire it.
        cboOutputFileType.Items.AddRange(AudioExtensions.Concat(VideoExtensions)
            .Select(ext => (object)new FileTypeOption(ext, FileTypeDescriptions.GetValueOrDefault(ext, "")))
            .ToArray());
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
        btnClear.Click += BtnClear_Click;

        txtMediaFile.TextChanged += TxtMediaFile_TextChanged;
        txtMediaFile.Leave += (_, _) => UpdateMediaLength();
        txtOutputFile.TextChanged += TxtOutputFile_TextChanged;

        chkTrimToRange.CheckedChanged += ChkTrimToRange_CheckedChanged;
        chkRemoveRange.CheckedChanged += ChkRemoveRange_CheckedChanged;
        chkSplitIntoSegments.CheckedChanged += ChkSplitIntoSegments_CheckedChanged;
        chkOverwriteExistingFile.CheckedChanged += (_, _) => UpdateOutputTargetControls();
        optSegmentLength.CheckedChanged += (_, _) =>
        {
            if (optSegmentLength.Checked) _lastValidSegmentModeRadio = optSegmentLength;
            UpdateSegmentModeControls();
        };
        optNumberOfSegments.CheckedChanged += (_, _) =>
        {
            if (optNumberOfSegments.Checked) _lastValidSegmentModeRadio = optNumberOfSegments;
            UpdateSegmentModeControls();
        };
        radSplitAtTimestamps.CheckedChanged += (_, _) =>
        {
            if (radSplitAtTimestamps.Checked) _lastValidSegmentModeRadio = radSplitAtTimestamps;
            UpdateSegmentModeControls();
        };
        string timestampsTip =
            "The times where the file is cut, separated by semicolons. The first part always starts at 0, so 0 is not entered; " +
            "n timestamps give n + 1 files.\n" +
            "Each time can be written as h:mm:ss.f, m:ss, or plain seconds (e.g. 1:23:45, 2:07, 90, 7.5) - '.' or ',' both work for the fraction - " +
            "or as a percentage of the media file's length (e.g. 45%).";
        toolTip.SetToolTip(radSplitAtTimestamps, timestampsTip);
        toolTip.SetToolTip(txtSplitTimestamps, timestampsTip);
        radSceneDetect.CheckedChanged += RadSceneDetect_CheckedChanged;
        radSceneDetect.CheckedChanged += (_, _) => UpdateApproveTimestampsVisibility();
        toolTip.SetToolTip(radSceneDetect, "Splits the video at its detected scene/shot changes, using PySceneDetect.");
        toolTip.SetToolTip(chkApproveTimestamps,
            "Before splitting, opens a window listing every detected scene's start/end time so you can " +
            "review, edit, add, or delete them (chronologically re-sorted if needed) before the file is actually split.");

        // Drag & drop a file either straight onto the Media File textbox or anywhere else in the
        // Input group box.
        txtMediaFile.AllowDrop = true;
        txtMediaFile.DragEnter += OnMediaFileDragEnter;
        txtMediaFile.DragDrop += TxtMediaFile_DragDrop;
        grpInput.AllowDrop = true;
        grpInput.DragEnter += OnMediaFileDragEnter;
        grpInput.DragDrop += TxtMediaFile_DragDrop;

        UpdateRangeControls(); // sets the fade fields' tooltips (and hides the range fields)

        // Initial visibility matches the checkbox/radio defaults set in the designer.
        ChkSplitIntoSegments_CheckedChanged(this, EventArgs.Empty);
        UpdateSceneDetectAvailability("");

        // Pre-fill (not a hidden runtime fallback) with the configured default output folder,
        // if any - the user can still blank it out to genuinely mean "same folder as input".
        txtOutputFolder.Text = AppSettings.DefaultOutputFolder;

        WireSelectAllOnFocus(this);

        // Allow launching with a file path as an argument (e.g. a shortcut or Send To entry), or
        // with FFmpeg-style options to trim the file - see ParseCommandLine. With -overwrite the
        // file is trimmed in place and the window closes by itself; without it the window opens
        // with the values filled in and the user finishes it (output folder and name, Split).
        string[] args = Environment.GetCommandLineArgs().Skip(1).ToArray();
        var cmd = ParseCommandLine(args);
        bool hasOptions = cmd.Start != null || cmd.End != null || cmd.FadeIn != null || cmd.FadeOut != null
            || cmd.Remove || cmd.Split != null || cmd.Run;
        if (hasOptions)
        {
            // With -overwrite or -run the program does the work by itself and closes; otherwise the
            // window opens with the values filled in.
            _automated = cmd.Overwrite || cmd.Run;
            _pendingStartError = cmd.Error ?? ValidateCommandLine(cmd);
            if (_pendingStartError == null) FillFromCommandLine(cmd);

            if (_automated)
            {
                // Nothing can be changed while it runs; only Cancel stays available.
                menuStrip.Enabled = false;
                grpInput.Enabled = false;
                groupBox2.Enabled = false;
                btnSplit.Enabled = false;
                btnClear.Enabled = false;
            }
        }
        else if (cmd.Media != null && File.Exists(cmd.Media))
        {
            txtMediaFile.Text = cmd.Media;
            UpdateMediaLength();
        }

        // Check for updates in the background - does not block startup.
        if (!_automated && AppSettings.CheckForUpdatesOnStartup == "Yes")
            _ = CheckForUpdatesAsync();
    }

    /// <summary>Puts the command-line values into the window (already validated by <see cref="ValidateCommandLine"/>).</summary>
    private void FillFromCommandLine(CommandLineOptions cmd)
    {
        txtMediaFile.Text = cmd.Media!;
        if (!_automated) UpdateMediaLength();

        bool hasRange = cmd.Start != null || cmd.End != null || cmd.FadeIn != null || cmd.FadeOut != null;
        if (cmd.Remove) chkRemoveRange.Checked = true;
        else if (hasRange) chkTrimToRange.Checked = true;
        txtInputStart.Text = cmd.Start ?? "";
        txtInputEnd.Text = cmd.End ?? "";
        txtFadeInLength.Text = cmd.FadeIn ?? "0";
        txtFadeOutLength.Text = cmd.FadeOut ?? "0";

        if (cmd.Split != null)
        {
            chkSplitIntoSegments.Checked = true;
            radSplitAtTimestamps.Checked = true;
            txtSplitTimestamps.Text = cmd.Split;
        }

        if (cmd.Overwrite)
        {
            chkOverwriteExistingFile.Checked = true;
            return;
        }

        // -run: the new files go in the folder of the input file. (Without -run the window keeps the
        // default output folder from Settings, and the user can change it.)
        if (_automated) txtOutputFolder.Text = "";

        // Split files get " - part1", " - part2", ... from their name, so the name of the input file is fine.
        if (cmd.Split != null) return;

        // The suggested name is the name of the input file: add a word before the extension
        // (the Output File Type adds it to the name), so that it is not the same file when the
        // output folder is the folder of the input file.
        string suggested = txtOutputFile.Text;
        string ext = (cboOutputFileType.SelectedItem as FileTypeOption)?.Extension ?? "";
        string word = cmd.Remove ? " (cut)" : " (trimmed)";
        if (ext.Length > 0 && suggested.EndsWith(ext, StringComparison.OrdinalIgnoreCase))
            suggested = suggested[..^ext.Length] + word + suggested[^ext.Length..];
        else
            suggested += word;
        txtOutputFile.Text = suggested;
    }

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        if (!_automated)
        {
            // A bad command line without -overwrite: the window is open, so say what is wrong.
            if (_pendingStartError != null)
                MessageBox.Show(_pendingStartError, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_pendingStartError != null)
            Report(_pendingStartError);
        else
            await StartSplitAsync();

        if (!IsDisposed) Close();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        base.OnFormClosed(e);
        if (_automated) Environment.ExitCode = _lastResult;
    }

    private sealed record CommandLineOptions(string? Media, string? Start, string? End, string? FadeIn, string? FadeOut, string? Error, bool Overwrite, bool Remove, string? Split, bool Run);

    /// <summary>
    /// FFmpeg-style command line: <c>-i file</c> (or just a file path), <c>-ss start</c>, <c>-to end</c>,
    /// plus <c>-fadein seconds</c> and <c>-fadeout seconds</c>. Times use the same formats as the
    /// Start at/End at fields (1:23:45, 2:07, 90, 7.5, 45%); fades are lengths in seconds (2, 3.5).
    /// <c>-split "1:30;4:00;7:15"</c> cuts the file at those times (semicolons between them, so that both
    /// '.' and ',' work as the decimal sign) into n + 1 files, named "name - part1", "name - part2", ...;
    /// the original is never replaced, so it cannot be combined with -overwrite or -remove. With -ss/-to the
    /// cuts have to be inside that range. <c>-run</c> does the work by itself, without a window, and saves
    /// the new file(s) next to the input file (like -overwrite, but keeping the original).
    /// With <c>-remove</c>, -ss and -to (both required) are the range to cut out of the middle of the
    /// file, instead of the range to keep; the part before and the part after are joined, and the
    /// fades apply at the cut (-fadeout ends the first part, -fadein starts the second).
    /// With <c>-overwrite</c> the file is trimmed in place and the program runs by itself (exit code
    /// 0, -1 or -2); without it the window opens with the values filled in, for the user to finish.
    /// </summary>
    private static CommandLineOptions ParseCommandLine(string[] args)
    {
        string? media = null, start = null, end = null, fadeIn = null, fadeOut = null, error = null;
        string? split = null;
        bool overwrite = false, remove = false, run = false;
        for (int i = 0; i < args.Length; i++)
        {
            string a = args[i];
            switch (a.ToLowerInvariant())
            {
                case "-overwrite":
                    overwrite = true;
                    break;
                case "-remove":
                    remove = true;
                    break;
                case "-run":
                    run = true;
                    break;
                case "-i":
                case "-split":
                case "-ss":
                case "-to":
                case "-fadein":
                case "-fadeout":
                    if (i + 1 >= args.Length)
                    {
                        error ??= $"The option {a} needs a value.";
                        break;
                    }
                    string value = args[++i];
                    if (a.Equals("-i", StringComparison.OrdinalIgnoreCase)) media = value;
                    else if (a.Equals("-ss", StringComparison.OrdinalIgnoreCase)) start = value;
                    else if (a.Equals("-to", StringComparison.OrdinalIgnoreCase)) end = value;
                    else if (a.Equals("-split", StringComparison.OrdinalIgnoreCase)) split = value;
                    else if (a.Equals("-fadein", StringComparison.OrdinalIgnoreCase)) fadeIn = value;
                    else fadeOut = value;
                    break;
                default:
                    if (!a.StartsWith('-') && media == null) media = a;
                    else error ??= $"Unknown argument: {a}";
                    break;
            }
        }
        return new CommandLineOptions(media, start, end, fadeIn, fadeOut, error, overwrite, remove, split, run);
    }

    /// <summary>Checks the arguments up front (the normal flow silently ignores an unparsable time).</summary>
    private static string? ValidateCommandLine(CommandLineOptions cmd)
    {
        if (string.IsNullOrEmpty(cmd.Media) || !File.Exists(cmd.Media))
            return "Please specify an existing media file with -i.";

        if (cmd.Remove && (cmd.Start == null || cmd.End == null))
            return "-remove needs both -ss and -to: the range to remove.";
        if (cmd.Remove && cmd.Split != null)
            return "-remove and -split cannot be used together.";
        if (cmd.Split != null && cmd.Overwrite)
            return "-overwrite cannot be used with -split: the original file is never replaced when it is split.";
        if (cmd.Run && cmd.Start == null && cmd.End == null && !cmd.Remove && cmd.Split == null)
            return "-run needs something to do: -ss and/or -to, -remove, or -split.";
        if (cmd.Split != null && !TryParseTimestampList(cmd.Split, TimeSpan.FromHours(1), out _, out string splitError))
            return $"Invalid timestamps (-split): {splitError}";

        // A percentage needs the real length, so any length will do for the syntax check here.
        var dummy = TimeSpan.FromHours(1);
        if (cmd.Start != null && !TryParseRangeValue(cmd.Start, dummy, out _))
            return $"Invalid start time (-ss): {cmd.Start}";
        if (cmd.End != null && !TryParseRangeValue(cmd.End, dummy, out _))
            return $"Invalid end time (-to): {cmd.End}";
        if (cmd.FadeIn != null && !IsValidFadeLength(cmd.FadeIn))
            return $"Invalid fade in length (-fadein): {cmd.FadeIn}";
        if (cmd.FadeOut != null && !IsValidFadeLength(cmd.FadeOut))
            return $"Invalid fade out length (-fadeout): {cmd.FadeOut}";
        return null;
    }

    /// <summary>A fade length in seconds: a number of 0 or more ("0" means no fade).</summary>
    private static bool IsValidFadeLength(string value) =>
        double.TryParse(value.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double v) && v >= 0;

    /// <summary>
    /// Message box, except in command-line mode where nobody is there to click it: the text goes to
    /// Logs\command-line.log instead and the answer is "Cancel" (never "Yes"/"OK" to a question).
    /// </summary>
    private DialogResult ShowMessage(string text, string caption, MessageBoxButtons buttons,
        MessageBoxIcon icon, MessageBoxDefaultButton defaultButton = MessageBoxDefaultButton.Button1)
    {
        if (!_automated) return MessageBox.Show(text, caption, buttons, icon, defaultButton);

        Report(text);
        return DialogResult.Cancel;
    }

    private void Report(string text)
    {
        SetStatus(text, StatusLevel.Error);
        try
        {
            string dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "SweWolfSoftware", "SplitMediaFiles", "Logs");
            Directory.CreateDirectory(dir);
            File.AppendAllText(Path.Combine(dir, "command-line.log"),
                $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {Environment.CommandLine}{Environment.NewLine}    {text.Replace("\n", " ").Trim()}{Environment.NewLine}");
        }
        catch { }
    }

    private async Task CheckForUpdatesAsync()
    {
        var currentVersion = System.Reflection.Assembly
            .GetExecutingAssembly().GetName().Version ?? new Version(1, 0, 0);

        var result = await GitHubUpdateChecker.CheckAsync(
            "SweWolf", "SplitMediaFiles", currentVersion);

        if (result is { IsUpdateAvailable: true })
        {
            _updateReleasePageUrl = result.ReleasePageUrl;
            menuNewVersion.Visible = true;
        }
    }

    private void menuNewVersion_Click(object? sender, EventArgs e)
    {
        if (_updateReleasePageUrl != null)
            Process.Start(new ProcessStartInfo(_updateReleasePageUrl) { UseShellExecute = true });
    }

    /// <summary>Shows a message in the status box, color-coded by severity (mirrors FFmpegAssistant's status box).</summary>
    private void SetStatus(string message, StatusLevel level = StatusLevel.Info)
    {
        // Only success (green) and error (red) get a color - everything else (in-progress,
        // warnings, plain info) is the default text color, per explicit request.
        Color color = level switch
        {
            StatusLevel.Success => Color.Green,
            StatusLevel.Error => Color.Red,
            _ => SystemColors.WindowText,
        };

        if (InvokeRequired)
            Invoke(() =>
            {
                txtStatus.ForeColor = color;
                txtStatus.Text = message;
            });
        else
        {
            txtStatus.ForeColor = color;
            txtStatus.Text = message;
        }
    }

    /// <summary>
    /// Reacts to a finished split per the "Action When Split Finished" setting: play a sound
    /// (default), show the completion message box, or do nothing (the status box already shows "Done").
    /// </summary>
    private void NotifySplitFinished(List<string> outputFiles, string noun)
    {
        switch (AppSettings.ActionWhenSplitFinished)
        {
            case "Play a Sound":
                SoundLibrary.Play(AppSettings.FinishedSplitSoundFile);
                break;
            case "None":
                break;
            default: // "Message Box"
                MessageBox.Show(
                    outputFiles.Count == 1
                        ? $"{noun} completed successfully!\n\nOutput file:\n{outputFiles[0]}"
                        : $"{noun} completed successfully!\n\n{outputFiles.Count} output files created.",
                    AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
                break;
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

    // Trim to a Range and Remove a Range work like radio buttons that can both be off.
    private void ChkTrimToRange_CheckedChanged(object? sender, EventArgs e)
    {
        if (chkTrimToRange.Checked) chkRemoveRange.Checked = false;
        UpdateRangeControls();
    }

    private void ChkRemoveRange_CheckedChanged(object? sender, EventArgs e)
    {
        if (chkRemoveRange.Checked) chkTrimToRange.Checked = false;
        UpdateRangeControls();

        // Splitting into segments makes no sense when a range is removed.
        if (chkRemoveRange.Checked) chkSplitIntoSegments.Checked = false;
        chkSplitIntoSegments.Visible = !chkRemoveRange.Checked;
    }

    private void UpdateRangeControls()
    {
        bool show = chkTrimToRange.Checked || chkRemoveRange.Checked;
        lblInputStart.Visible = show;
        txtInputStart.Visible = show;
        lblInputEnd.Visible = show;
        txtInputEnd.Visible = show;
        lblFadeIn.Visible = show;
        txtFadeInLength.Visible = show;
        lblFadeOut.Visible = show;
        txtFadeOutLength.Visible = show;

        // Left to right the fields follow the timeline. Trim: the file starts with a fade in and ends with a
        // fade out. Remove: the first part ends with a fade out, then the second part starts with a fade in
        // (Start at goes with Fade out, End at with Fade in), so the two pairs change places.
        bool remove = chkRemoveRange.Checked;

        // The labels and tooltips of the range fields (the tooltips are set below, with the fades').
        lblInputStart.Text = remove ? "Remove from" : "Start at";
        lblInputEnd.Text = remove ? "Remove to" : "End at";
        const string timeFormatTip =
            "Time format: h:mm:ss.f, m:ss, or plain seconds (e.g. 1:23:45, 2:07, 90, 7.5) - '.' or ',' both work for the fraction.\n" +
            "Or a percentage of the media file's length (e.g. 45%).";
        string startTip = remove
            ? "Required - the time where the removed range starts. Everything before it is kept.\n" + timeFormatTip
            : "Optional - leave blank to start at the beginning of the file.\n" + timeFormatTip;
        string endTip = remove
            ? "Required - the time where the removed range ends. Everything after it is kept.\n" + timeFormatTip
            : "Optional - leave blank to end at the end of the file.\n" + timeFormatTip;
        toolTip.SetToolTip(lblInputStart, startTip);
        toolTip.SetToolTip(txtInputStart, startTip);
        toolTip.SetToolTip(lblInputEnd, endTip);
        toolTip.SetToolTip(txtInputEnd, endTip);

        // The longer labels push the fields to the right (the label sizes follow their text).
        // Everything is placed relative to the label that never moves, so it follows the DPI scaling.
        int labelGap = LogicalToDeviceUnits(6);
        txtInputStart.Left = lblInputStart.Right + labelGap;
        lblInputEnd.Left = txtInputStart.Right + LogicalToDeviceUnits(remove ? 15 : 35);
        txtInputEnd.Left = lblInputEnd.Right + labelGap;
        int fadesLeft = txtInputEnd.Right + LogicalToDeviceUnits(remove ? 10 : 55);

        Control firstLabel = remove ? lblFadeOut : lblFadeIn, secondLabel = remove ? lblFadeIn : lblFadeOut;
        Control firstText = remove ? txtFadeOutLength : txtFadeInLength, secondText = remove ? txtFadeInLength : txtFadeOutLength;
        firstLabel.Left = fadesLeft;
        firstText.Left = firstLabel.Right + labelGap;
        secondLabel.Left = firstText.Right + LogicalToDeviceUnits(10);
        secondText.Left = secondLabel.Right + labelGap;
        // Keep Tab order the same as the screen order.
        firstText.TabIndex = 6;
        secondText.TabIndex = 7;

        string fadeInTip, fadeOutTip;
        if (remove)
        {
            fadeOutTip = "How many seconds the sound fades out (and the picture fades to black) at the end of the first part, just before the removed range.\n" +
                         "0 = no fade.";
            fadeInTip = "How many seconds the sound fades in (and the picture fades up from black) at the start of the second part, just after the removed range.\n" +
                        "0 = no fade. The fades do not change the length of the result.";
        }
        else
        {
            fadeInTip = "How many seconds the sound fades in (and the picture fades up from black) at the start of the output.\n" +
                        "0 = no fade. When the file is split into segments, only the first segment fades in.";
            fadeOutTip = "How many seconds the sound fades out (and the picture fades to black) at the end of the output.\n" +
                         "0 = no fade. When the file is split into segments, only the last segment fades out.";
        }
        toolTip.SetToolTip(lblFadeIn, fadeInTip);
        toolTip.SetToolTip(txtFadeInLength, fadeInTip);
        toolTip.SetToolTip(lblFadeOut, fadeOutTip);
        toolTip.SetToolTip(txtFadeOutLength, fadeOutTip);
    }

    private void ChkSplitIntoSegments_CheckedChanged(object? sender, EventArgs e)
    {
        bool show = chkSplitIntoSegments.Checked;
        optSegmentLength.Visible = show;
        optNumberOfSegments.Visible = show;
        radSceneDetect.Visible = show;
        radSplitAtTimestamps.Visible = show;
        txtSplitTimestamps.Visible = show;
        txtSegmentLenght.Visible = show;
        txtNoOfSegments.Visible = show;
        if (show) UpdateSegmentModeControls();
        UpdateApproveTimestampsVisibility();

        // Overwriting the input file makes no sense for several output files.
        if (show) chkOverwriteExistingFile.Checked = false;
        chkOverwriteExistingFile.Visible = !show;
    }

    /// <summary>When the existing file is overwritten, the output folder, file type and file name are not used.</summary>
    private void UpdateOutputTargetControls()
    {
        bool show = !chkOverwriteExistingFile.Checked;
        label2.Visible = show;
        txtOutputFolder.Visible = show;
        btnBrowseOutputFolder.Visible = show;
        label4.Visible = show;
        cboOutputFileType.Visible = show;
        label3.Visible = show;
        txtOutputFile.Visible = show;
        btnBrowseForOutputFile.Visible = show;
    }

    private void UpdateSegmentModeControls()
    {
        txtSegmentLenght.Enabled = optSegmentLength.Checked;
        txtNoOfSegments.Enabled = optNumberOfSegments.Checked;
        txtSplitTimestamps.Enabled = radSplitAtTimestamps.Checked;
    }

    /// <summary>Only relevant (and visible) once both "Split into Segments" and "Scene Detect" are selected.</summary>
    private void UpdateApproveTimestampsVisibility()
    {
        chkApproveTimestamps.Visible = chkSplitIntoSegments.Checked && radSceneDetect.Checked;
    }

    /// <summary>
    /// "Detect Scenes" only makes sense for video input, so it's disabled for audio files (same
    /// spirit as the .rm/.rmvb-input-only output gating) - falling back to Length mode if it was
    /// the selected option when a non-video file gets loaded.
    /// </summary>
    private void UpdateSceneDetectAvailability(string media)
    {
        string ext = Path.GetExtension(media);
        bool isVideo = !string.IsNullOrEmpty(ext) &&
            (VideoExtensions.Contains(ext, StringComparer.OrdinalIgnoreCase) ||
             InputOnlyVideoExtensions.Contains(ext, StringComparer.OrdinalIgnoreCase));

        radSceneDetect.Enabled = isVideo;
        if (!isVideo && radSceneDetect.Checked)
            optSegmentLength.Checked = true;
    }

    /// <summary>
    /// Checks for PySceneDetect as soon as the user picks "Scene Detect", rather than waiting
    /// until Split - if it's missing, prompts and reverts back to whichever mode was selected
    /// before. This is only a heads-up, though: the user might not actually install it before
    /// clicking Split, so the same check (and the same prompt) happens again there too.
    /// </summary>
    private void RadSceneDetect_CheckedChanged(object? sender, EventArgs e)
    {
        if (!radSceneDetect.Checked) return;
        if (FindPySceneDetect() != null) return;

        // Only snap back to the previous mode on Cancel - clicking OK means the user is going to
        // go install it, so keep Scene Detect selected as their stated intent rather than
        // silently reverting the choice they just made.
        if (ShowPySceneDetectNotFoundPrompt() == DialogResult.Cancel)
            (_lastValidSegmentModeRadio ?? optSegmentLength).Checked = true;
    }

    /// <summary>
    /// "Do you want to go to that website now?" - opens scenedetect.com on OK, does nothing on
    /// Cancel. Either way, the caller is still responsible for not proceeding with Scene Detect.
    /// </summary>
    private static DialogResult ShowPySceneDetectNotFoundPrompt()
    {
        var result = MessageBox.Show(
            "The application PySceneDetect was not found. That application must be installed in order to use this feature. " +
            "It is either missing or not configured correctly in the settings. It can be downloaded from the website scenedetect.com .\n\n" +
            "Do you want to go to that website now?",
            AppTitle, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);

        if (result == DialogResult.OK)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "https://www.scenedetect.com",
                UseShellExecute = true
            });
        }

        return result;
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

        UpdateSceneDetectAvailability(media);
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
            if (cboOutputFileType.Items[i] is FileTypeOption opt &&
                string.Equals(opt.Extension, ext, StringComparison.OrdinalIgnoreCase))
            {
                cboOutputFileType.SelectedIndex = i;
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// Returns an error message if <paramref name="path"/> contains a character that isn't
    /// allowed in a file or folder name on this OS (on Windows " &lt; &gt; | : * ? and control
    /// characters), otherwise null. FFmpeg only reports a cryptic exit code (-22) for those.
    /// (Same routine in all the SweWolf FFmpeg apps.)
    /// </summary>
    private static string? GetInvalidPathCharError(string path)
    {
        char[] invalid = Path.GetInvalidFileNameChars();
        string root = Path.GetPathRoot(path) ?? "";
        foreach (string name in path[root.Length..].Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar))
        {
            int i = name.IndexOfAny(invalid);
            if (i < 0) continue;

            string found = char.IsControl(name[i]) ? "an invisible control character" : $"the character \"{name[i]}\"";
            string shown = string.Join(" ", invalid.Where(c => !char.IsControl(c)
                && c != Path.DirectorySeparatorChar && c != Path.AltDirectorySeparatorChar));
            return $"\"{name}\" contains {found}, which is not allowed in file and folder names."
                + (shown.Length > 0 ? $"\n\nThese characters are not allowed: {shown}" : "");
        }
        return null;
    }

    /// <summary>True if both paths resolve to the same file (case-insensitive, full-path normalized).</summary>
    private static bool IsSamePath(string a, string b) =>
        string.Equals(Path.GetFullPath(a), Path.GetFullPath(b), StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// True if <paramref name="name"/>'s trailing dot-segment (per Path.GetExtension) is just the
    /// ?/# segment-number placeholder run (e.g. "The.Faculty.??") rather than a real extension -
    /// so it must not be mistaken for one when combining with the Output File Type combo.
    /// </summary>
    private static bool HasPlaceholderOnlyExtension(string name)
    {
        if (!Path.HasExtension(name)) return false;
        string ext = Path.GetExtension(name); // includes the leading '.', e.g. ".??"
        for (int i = 1; i < ext.Length; i++)
            if (ext[i] != '?' && ext[i] != '#') return false;
        return true;
    }

    /// <summary>
    /// Changing the Output File Type replaces whatever extension is currently on the Output File
    /// Name field (same convention as a typical Save As "type" dropdown) - unless that "extension"
    /// is actually just the ?/# placeholder run, in which case it's kept and the new extension is
    /// appended after it instead of being stripped away.
    /// </summary>
    private void CboOutputFileType_SelectedIndexChanged(object? sender, EventArgs e)
    {
        string name = txtOutputFile.Text.Trim();
        if (string.IsNullOrEmpty(name)) return;

        string? newExt = (cboOutputFileType.SelectedItem as FileTypeOption)?.Extension;
        if (string.IsNullOrEmpty(newExt)) return;

        string baseName = HasPlaceholderOnlyExtension(name) ? name : Path.GetFileNameWithoutExtension(name);
        txtOutputFile.Text = baseName + newExt;
    }

    /// <summary>
    /// The Output Folder textbox, falling back to the Media File's own folder when blank. Blank
    /// always means "same as input" - the configured default output folder (Setup → Settings...)
    /// is only ever used to pre-fill this textbox (on startup and on Clear), not as a hidden
    /// runtime fallback, so what's shown in the box is always the whole story.
    /// </summary>
    private string GetEffectiveOutputFolder(string media)
    {
        string folder = txtOutputFolder.Text.Trim();
        if (!string.IsNullOrEmpty(folder)) return folder;

        return Path.GetDirectoryName(media) ?? "";
    }

    /// <summary>
    /// Common convention for every Browse button in this app: point a file-open/save dialog at
    /// whatever <paramref name="currentText"/> currently refers to - an existing file gets
    /// pre-selected (which also implies its folder as the initial directory), an existing folder
    /// just opens showing it, anything else (blank, a path that doesn't exist yet, etc.) leaves
    /// the dialog at its own default. <see cref="Directory.Exists"/>/<see cref="File.Exists"/>
    /// already treat a trailing "\" the same as without one, so that's handled for free.
    /// </summary>
    internal static void SeedDialogLocation(FileDialog dlg, string currentText)
    {
        string text = currentText.Trim();
        if (string.IsNullOrEmpty(text)) return;

        if (File.Exists(text))
            dlg.FileName = text;
        else if (Directory.Exists(text))
            dlg.InitialDirectory = text;
    }

    /// <summary>
    /// Recursively wires every TextBox (including ones nested inside GroupBoxes etc.) under
    /// <paramref name="root"/> so its existing content is selected as soon as it gets focus -
    /// standard convention (matches most browsers/Office), applied app-wide so any new textbox
    /// added later picks it up automatically without needing its own wiring. Deferred via
    /// BeginInvoke because a mouse click's own caret positioning happens after focus is gained,
    /// and would otherwise immediately collapse the selection SelectAll just made.
    /// </summary>
    internal static void WireSelectAllOnFocus(Control root)
    {
        foreach (Control c in root.Controls)
        {
            if (c is TextBoxBase tb)
                tb.Enter += (_, _) => tb.BeginInvoke((MethodInvoker)(() => tb.SelectAll()));
            if (c.HasChildren)
                WireSelectAllOnFocus(c);
        }
    }

    private void BtnBrowseOutputFolder_Click(object? sender, EventArgs e)
    {
        using var dlg = new FolderBrowserDialog { Description = "Select output folder", UseDescriptionForTitle = true };

        string current = GetEffectiveOutputFolder(txtMediaFile.Text.Trim());
        if (Directory.Exists(current))
            // A trailing separator is required for the shell folder picker to navigate straight
            // into this folder - without one, it can instead show the parent folder with just the
            // leaf name sitting, unresolved, in the picker's own folder-name field.
            dlg.SelectedPath = Path.TrimEndingDirectorySeparator(current) + Path.DirectorySeparatorChar;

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
        SeedDialogLocation(dlg, txtMediaFile.Text);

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
        static string Pattern(IEnumerable<string> exts) => string.Join(";", exts.Select(e => $"*{e}"));

        string videoPattern = Pattern(VideoExtensions.Concat(InputOnlyVideoExtensions));
        string audioPattern = Pattern(AudioExtensions);
        string allPattern = Pattern(AudioExtensions.Concat(VideoExtensions).Concat(InputOnlyVideoExtensions));
        return $"Media files ({allPattern})|{allPattern}"
             + $"|Video files ({videoPattern})|{videoPattern}"
             + $"|Audio files ({audioPattern})|{audioPattern}"
             + "|All files (*.*)|*.*";
    }

    private void BtnBrowseForOutputFile_Click(object? sender, EventArgs e)
    {
        var selectedType = cboOutputFileType.SelectedItem as FileTypeOption;
        string filter = selectedType is not null
            ? $"{selectedType.Description} (*{selectedType.Extension})|*{selectedType.Extension}|All files (*.*)|*.*"
            : "All files (*.*)|*.*";

        using var dlg = new SaveFileDialog
        {
            Title = "Save output file as",
            Filter = filter,
            FilterIndex = 1,
            OverwritePrompt = false
        };

        string name = txtOutputFile.Text.Trim();
        if (!string.IsNullOrEmpty(name))
        {
            string ext = selectedType?.Extension ?? AudioExtensions[0];
            dlg.FileName = Path.HasExtension(name) ? name : name + ext;
        }

        string folder = GetEffectiveOutputFolder(txtMediaFile.Text.Trim());
        if (Directory.Exists(folder)) dlg.InitialDirectory = folder;

        if (dlg.ShowDialog() != DialogResult.OK) return;

        txtOutputFolder.Text = Path.GetDirectoryName(dlg.FileName) ?? "";
        txtOutputFile.Text = Path.GetFileNameWithoutExtension(dlg.FileName);
        TrySelectComboExtension(Path.GetExtension(dlg.FileName));
    }

    /// <summary>Resets every field to how it looks when the window is first opened.</summary>
    private void BtnClear_Click(object? sender, EventArgs e)
    {
        txtMediaFile.Text = "";
        lblLength.Text = "";

        chkTrimToRange.Checked = false;
        chkRemoveRange.Checked = false;
        txtInputStart.Text = "";
        txtInputEnd.Text = "";
        txtFadeInLength.Text = "0";
        txtFadeOutLength.Text = "0";

        chkSplitIntoSegments.Checked = false;
        optSegmentLength.Checked = true;
        txtSegmentLenght.Text = "";
        txtNoOfSegments.Text = "";
        txtSplitTimestamps.Text = "";
        chkApproveTimestamps.Checked = false;
        chkOverwriteExistingFile.Checked = false;

        txtOutputFolder.Text = AppSettings.DefaultOutputFolder;
        txtOutputFile.Text = "";
        cboOutputFileType.SelectedIndex = 0;

        progressBar.Value = 0;
        lblEstimatedRemaining.Text = "Estimated remaining time: —";
        SetStatus("");

        btnOpenFile.Enabled = false;
        btnOpenLogFile.Enabled = false;

        _firstOutputFile = null;
        _lastLogFile = null;
        _currentOutputFiles = [];
        _hasStartedASplit = false;
    }

    private async void btnSplit_Click(object sender, EventArgs e) => await StartSplitAsync();

    private async Task StartSplitAsync()
    {
        _lastResult = ExitFailed;
        SetStatus("");

        string media = txtMediaFile.Text.Trim();
        string outputName = txtOutputFile.Text.Trim();

        if (string.IsNullOrEmpty(media) || !File.Exists(media))
        {
            ShowMessage("Please select a valid media file.", AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtMediaFile.Focus();
            return;
        }
        bool overwrite = chkOverwriteExistingFile.Checked;
        if (!overwrite && string.IsNullOrEmpty(outputName))
        {
            ShowMessage("Please specify an output file name.", AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtOutputFile.Focus();
            return;
        }

        string output;
        string? oldFolder = null;
        if (overwrite)
        {
            // The new file has the same type as the original, so it has to be a type FFmpeg can write.
            string mediaExt = Path.GetExtension(media);
            if (InputOnlyVideoExtensions.Contains(mediaExt.ToLowerInvariant()))
            {
                ShowMessage(
                    $"Files of the type {mediaExt} can be read but not written, so this file cannot be overwritten." +
                    "\n\nUncheck \"Overwrite Existing File\" and choose an output file type instead.",
                    AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                chkOverwriteExistingFile.Focus();
                return;
            }

            // Resolve the folder for the original now, so a bad setting is reported before a long conversion.
            if (!TryResolveOldFolder(media, out string resolvedOldFolder, out string oldFolderError))
            {
                ShowMessage(oldFolderError, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            oldFolder = resolvedOldFolder;

            // Provisional: replaced by the file in the "_new" folder when the output files are built below.
            output = media;
        }
        else
        {
            // A manually-typed extension in the name wins over the Output File Type combo - unless
            // that "extension" is actually just the ?/# placeholder run (e.g. "The.Faculty.??"),
            // which isn't a real extension and should get the combo's extension appended after it.
            string outputFileName = (Path.HasExtension(outputName) && !HasPlaceholderOnlyExtension(outputName))
                ? outputName
                : outputName + ((cboOutputFileType.SelectedItem as FileTypeOption)?.Extension ?? AudioExtensions[0]);
            output = Path.Combine(GetEffectiveOutputFolder(media), outputFileName);

            // Illegal characters make FFmpeg fail with a cryptic exit code, so catch them here. The name
            // is checked with its ?/# placeholder run already replaced by a segment number: "?" is a
            // valid placeholder, and only illegal if one is still left over after that.
            if (GetInvalidPathCharError(txtOutputFolder.Text.Trim()) is string folderError)
            {
                ShowMessage(folderError, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtOutputFolder.Focus();
                return;
            }
            if (GetInvalidPathCharError(BuildSegmentFileName(outputFileName, 1, 1)) is string nameError)
            {
                if (outputFileName.Contains('?'))
                    nameError += "\n\nOnly the first run of ? (or #) is replaced by the segment number.";
                ShowMessage(nameError, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtOutputFile.Focus();
                return;
            }

            // Ask about creating a missing output folder up front, before any of the (potentially
            // slow - ffmpeg duration probe, scene detection) work below runs for nothing if declined.
            if (!EnsureOutputFolderExists(output)) return;
        }

        string inputExt = Path.GetExtension(media).ToLowerInvariant();
        string outputExt = Path.GetExtension(output).ToLowerInvariant();
        bool inputIsAudio = AudioExtensions.Contains(inputExt);
        bool inputIsVideo = VideoExtensions.Contains(inputExt) || InputOnlyVideoExtensions.Contains(inputExt);
        bool outputIsAudio = AudioExtensions.Contains(outputExt);
        bool outputIsVideo = VideoExtensions.Contains(outputExt);

        if (!inputIsAudio && !inputIsVideo)
        {
            ShowMessage($"Unsupported input file type: {inputExt}", AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtMediaFile.Focus();
            return;
        }
        if (!outputIsAudio && !outputIsVideo)
        {
            ShowMessage($"Unsupported output file type: {outputExt}", AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtOutputFile.Focus();
            return;
        }
        if (inputIsAudio && outputIsVideo)
        {
            ShowMessage("Cannot create a video file from an audio file. Choose an audio output format instead.",
                AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            cboOutputFileType.Focus();
            return;
        }

        string? ffmpeg = FindFFmpeg();
        if (ffmpeg == null)
        {
            ShowMessage("FFmpeg not found. Place ffmpeg.exe next to this application or add it to PATH.",
                AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        TimeSpan totalDuration = GetMediaDuration(ffmpeg, media);
        if (totalDuration <= TimeSpan.Zero)
        {
            ShowMessage("Could not determine the duration of the input file.", AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
            txtMediaFile.Focus();
            return;
        }

        TimeSpan rangeStart = TimeSpan.Zero;
        TimeSpan rangeEnd = totalDuration;
        double fadeIn = 0, fadeOut = 0;

        if (chkTrimToRange.Checked)
        {
            if (TryParseRangeValue(txtInputStart.Text, totalDuration, out var s)) rangeStart = s;
            if (TryParseRangeValue(txtInputEnd.Text, totalDuration, out var en)) rangeEnd = en;
            if (rangeEnd > totalDuration) rangeEnd = totalDuration;
            TryParseFade(txtFadeInLength.Text, out fadeIn);
            TryParseFade(txtFadeOutLength.Text, out fadeOut);
        }

        bool removeRange = chkRemoveRange.Checked;
        if (removeRange)
        {
            // Both ends are required: the range to cut out of the middle of the file.
            if (!TryParseRangeValue(txtInputStart.Text, totalDuration, out rangeStart))
            {
                ShowMessage("Enter the time where the removed range starts (Start at).", AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtInputStart.Focus();
                return;
            }
            if (!TryParseRangeValue(txtInputEnd.Text, totalDuration, out rangeEnd))
            {
                ShowMessage("Enter the time where the removed range ends (End at).", AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtInputEnd.Focus();
                return;
            }
            if (rangeEnd <= rangeStart)
            {
                ShowMessage("The end time must be after the start time.", AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtInputEnd.Focus();
                return;
            }
            if (rangeStart <= TimeSpan.Zero || rangeEnd >= totalDuration)
            {
                ShowMessage("The range to remove must be inside the file: it cannot start at the very beginning or end at the very end.\n\n" +
                            "To remove the beginning or the end of the file, use Trim to a Range instead.",
                    AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                (rangeStart <= TimeSpan.Zero ? txtInputStart : txtInputEnd).Focus();
                return;
            }
            TryParseFade(txtFadeInLength.Text, out fadeIn);
            TryParseFade(txtFadeOutLength.Text, out fadeOut);
        }

        if (rangeStart < TimeSpan.Zero) rangeStart = TimeSpan.Zero;
        if (rangeEnd <= rangeStart)
        {
            ShowMessage("The end time must be after the start time.", AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtInputEnd.Focus();
            return;
        }

        List<Segment> segments;
        if (chkSplitIntoSegments.Checked && radSceneDetect.Checked)
        {
            string? scenedetectExe = FindPySceneDetect();
            if (scenedetectExe == null)
            {
                // Same prompt as when Scene Detect was first selected - the user may have clicked
                // Cancel there (or OK without actually installing it yet), so check again here too.
                ShowPySceneDetectNotFoundPrompt();
                return;
            }

            // Scene detection shells out to an external process and can take a while, so enter
            // the busy state early - purely so Cancel is available during detection too. This is
            // restored immediately below; the ffmpeg phase re-enters it again further down.
            btnSplit.Enabled = false;
            btnClear.Enabled = false;
            btnCancel.Enabled = true;
            _cancelRequested = false;
            SetStatus("Detecting scenes...", StatusLevel.InProgress);

            // PySceneDetect doesn't give us anything easy to parse for real progress, so this is
            // a deliberately rough countdown (assumed ~30x realtime processing speed, based on the
            // full video length regardless of any Start at/End at trim) rather than an accurate one
            // - just so the label isn't frozen for the whole detection phase.
            double estimatedDetectSecs = Math.Max(totalDuration.TotalSeconds / 30.0, 1.0);
            using var detectTickCts = new CancellationTokenSource();
            Task detectTickTask = RunDetectionEtaTickerAsync(estimatedDetectSecs, detectTickCts.Token);

            List<(TimeSpan Start, TimeSpan End)> detected;
            string detectError, csvPath, sceneTempDir;
            try
            {
                (detected, detectError, csvPath, sceneTempDir) = await DetectScenesAsync(scenedetectExe, media, rangeStart, rangeEnd, totalDuration);
            }
            finally
            {
                detectTickCts.Cancel();
                try { await detectTickTask; } catch (OperationCanceledException) { }

                btnSplit.Enabled = true;
                btnClear.Enabled = true;
                btnCancel.Enabled = false;
                _scenedetectProcess = null;
            }

            // The temp folder (holding scenes.csv) has to survive until the "Approve Timestamps"
            // dialog below is done with it, so cleanup is deferred to this finally instead of
            // happening inside DetectScenesAsync itself.
            try
            {
                if (_cancelRequested)
                {
                    lblEstimatedRemaining.Text = "Estimated remaining time: —";
                    SetStatus("Cancelled.");
                    return;
                }
                if (detected.Count == 0)
                {
                    string detectFailMessage = string.IsNullOrEmpty(detectError) ? "No scenes were detected." : detectError;
                    ShowMessage(detectFailMessage, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    SetStatus(detectFailMessage, StatusLevel.Warning);
                    return;
                }

                if (chkApproveTimestamps.Checked)
                {
                    using var approveForm = new ApproveScenesForm(detected);
                    if (approveForm.ShowDialog(this) != DialogResult.OK)
                    {
                        lblEstimatedRemaining.Text = "Estimated remaining time: —";
                        SetStatus("Cancelled.");
                        return;
                    }

                    detected = approveForm.Scenes; // already validated and sorted chronologically
                    if (!string.IsNullOrEmpty(csvPath))
                    {
                        // Best-effort - the in-memory list below is authoritative regardless of
                        // whether this write succeeds.
                        try { WriteSceneListCsv(csvPath, detected); } catch { }
                    }
                }

                lblEstimatedRemaining.Text = "Estimated remaining time: —";
                segments = detected
                    .Select((s, i) => new Segment(s.Start, s.End, i == 0, i == detected.Count - 1))
                    .ToList();
            }
            finally
            {
                if (!string.IsNullOrEmpty(sceneTempDir)) { try { Directory.Delete(sceneTempDir, recursive: true); } catch { } }
            }
        }
        else if (!TryBuildSegments(rangeStart, rangeEnd, totalDuration, out segments, out string segError, out Control? invalidSegmentField))
        {
            ShowMessage(segError, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            invalidSegmentField?.Focus();
            return;
        }

        bool extractAudioOnly = !outputIsVideo;
        string codecArgs = GetCodecArgs(outputExt, outputIsVideo, ffmpeg, media);

        // Always run the name through placeholder substitution, even for a single output file -
        // otherwise a literal "?" left in the path reaches FFmpeg (illegal on Windows, fails
        // outright) and a literal "#" would silently produce a weirdly-named file.
        string? newFolder = null;
        List<string> outputFiles;
        if (overwrite)
        {
            // Same name as the original, in a "_new" folder next to it (so the final move is just a
            // rename). Never reuse a file that is already there: it may not be ours.
            newFolder = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(media))!, "_new");
            outputFiles = [GetUniquePath(Path.Combine(newFolder, Path.GetFileName(media)))];
        }
        else
        {
            outputFiles = Enumerable.Range(1, segments.Count)
                .Select(i => BuildSegmentFileName(output, i, segments.Count))
                .ToList();
        }

        // Checked against the final, fully-built names (not just the base "output" path) so this
        // only fires on a real collision - e.g. Split into segments would normally produce
        // differently-suffixed files even if the typed name matches the input's.
        if (!overwrite && outputFiles.Any(f => IsSamePath(f, media)))
        {
            ShowMessage("The output file cannot be the same as the input file.", AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtOutputFile.Focus();
            return;
        }

        var existing = overwrite ? [] : outputFiles.Where(File.Exists).ToList();
        if (existing.Count > 0)
        {
            var answer = ShowMessage(
                (existing.Count == 1
                    ? $"The output file already exists:\n{existing[0]}"
                    : $"{existing.Count} of the output files already exist, e.g.:\n{existing[0]}")
                + "\n\nDo you want to overwrite it?",
                AppTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

            if (answer != DialogResult.Yes) return;
        }

        if (newFolder != null)
        {
            try
            {
                // A "_new" folder we create is hidden; one that already existed keeps its status.
                bool existed = Directory.Exists(newFolder);
                Directory.CreateDirectory(newFolder);
                if (!existed) SetFolderHidden(newFolder, true);
            }
            catch (Exception ex)
            {
                ShowMessage($"Could not create the folder:\n{newFolder}\n\n{ex.Message}",
                    AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _tempNewFolder = newFolder;
        }

        _hasStartedASplit = true;
        btnSplit.Enabled = false;
        btnClear.Enabled = false;
        btnCancel.Enabled = true;
        btnOpenFile.Enabled = false;
        btnOpenLogFile.Enabled = false;
        _cancelRequested = false;
        progressBar.Value = 0;
        lblEstimatedRemaining.Text = "Estimated remaining time: —";

        // Say what is actually being done: the same words in the status text and the messages afterwards.
        (string doing, string noun) = removeRange ? ("Removing the range", "Removal")
            : chkSplitIntoSegments.Checked ? ("Splitting", "Split")
            : chkTrimToRange.Checked ? ("Trimming", "Trim")
            : ("Converting", "Conversion");
        SetStatus(doing + "...", StatusLevel.InProgress);
        _currentOutputFiles = outputFiles;

        string logDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SweWolfSoftware", "SplitMediaFiles", "Logs");
        Directory.CreateDirectory(logDir);
        _lastLogFile = Path.Combine(logDir, $"split_{DateTime.Now:yyyyMMdd_HHmmss}.log");
        btnOpenLogFile.Enabled = true;

        var jobs = new List<(string Output, string Args, TimeSpan Duration)>();
        if (removeRange)
        {
            // One output file: everything except rangeStart..rangeEnd.
            var (hasVideo, hasAudio) = GetStreamKinds(ffmpeg, media);
            string? removeArgs = BuildRemoveRangeArgs(media, outputFiles[0], rangeStart, rangeEnd, totalDuration,
                !extractAudioOnly && hasVideo, hasAudio, codecArgs, fadeIn, fadeOut);
            if (removeArgs == null)
            {
                ShowMessage("The input file has no audio or video to process.", AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
                SetStatus("The input file has no audio or video to process.", StatusLevel.Error);
                btnSplit.Enabled = true;
                btnClear.Enabled = true;
                btnCancel.Enabled = false;
                RemoveFolderIfEmpty(newFolder);
                _tempNewFolder = null;
                return;
            }
            jobs.Add((outputFiles[0], removeArgs, totalDuration - (rangeEnd - rangeStart)));
        }
        else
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

            string statusDone = "Done";
            if (overwrite)
            {
                // Point of no return: from here the original is moved out of the way, so Cancel is
                // disabled (and ignored) until the new file is in place.
                _finishing = true;
                btnCancel.Enabled = false;
                SetStatus("Replacing the original file...", StatusLevel.InProgress);

                string newFile = outputFiles[0];
                try
                {
                    string oldPath = await Task.Run(() => ReplaceOriginalFile(media, newFile, oldFolder!));
                    statusDone = $"Done. The original file was moved to {oldPath}";
                }
                catch (Exception ex)
                {
                    // The original is back in place (or its new location is in the message), and the
                    // finished new file is kept in the "_new" folder.
                    ShowMessage($"The original file could not be replaced:\n{ex.Message}\n\nThe new file was left here:\n{newFile}",
                        AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    SetStatus("The original file could not be replaced: " + ex.Message, StatusLevel.Error);
                    progressBar.Value = 0;
                    lblEstimatedRemaining.Text = "Estimated remaining time: —";
                    return;
                }

                RemoveFolderIfEmpty(newFolder);
                outputFiles = [media];
                _currentOutputFiles = outputFiles;
            }

            _firstOutputFile = outputFiles[0];
            btnOpenFile.Enabled = File.Exists(_firstOutputFile);
            progressBar.Value = progressBar.Maximum;
            lblEstimatedRemaining.Text = "Estimated remaining time: —";
            SetStatus(statusDone, StatusLevel.Success);
            _lastResult = ExitSuccess;
            if (!_automated) NotifySplitFinished(outputFiles, noun);
        }
        catch (OperationCanceledException)
        {
            _lastResult = ExitCanceled;
            if (overwrite) DiscardNewFile(outputFiles[0], newFolder);
            progressBar.Value = 0;
            lblEstimatedRemaining.Text = "Estimated remaining time: —";
            SetStatus("Cancelled.");
        }
        catch (Exception ex)
        {
            if (overwrite) DiscardNewFile(outputFiles[0], newFolder);
            ShowMessage($"{noun} failed: " + ex.Message, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
            SetStatus($"{noun} failed: " + ex.Message, StatusLevel.Error);
        }
        finally
        {
            _finishing = false;
            _tempNewFolder = null;
            btnSplit.Enabled = true;
            btnClear.Enabled = true;
            btnCancel.Enabled = false;
            _ffmpegProcess = null;
            _scenedetectProcess = null;
        }
    }

    /// <summary>
    /// Computes the [start,end) window of every output file. When segmenting is off, this is a
    /// single segment covering the whole trimmed range. Segment math always operates on the
    /// already-trimmed range (Start at/End at), never the full original file.
    /// </summary>
    private bool TryBuildSegments(TimeSpan rangeStart, TimeSpan rangeEnd, TimeSpan totalDuration, out List<Segment> segments, out string error, out Control? invalidField)
    {
        segments = [];
        error = "";
        invalidField = null;

        TimeSpan rangeDuration = rangeEnd - rangeStart;
        if (rangeDuration <= TimeSpan.Zero)
        {
            error = "The selected range is empty.";
            invalidField = txtInputEnd;
            return false;
        }

        if (!chkSplitIntoSegments.Checked)
        {
            segments.Add(new Segment(rangeStart, rangeEnd, true, true));
            return true;
        }

        if (radSplitAtTimestamps.Checked)
        {
            if (!TryParseTimestampList(txtSplitTimestamps.Text, totalDuration, out List<TimeSpan> cuts, out string cutError)
                || !TryCheckCuts(cuts, rangeStart, rangeEnd, out cutError))
            {
                error = cutError;
                invalidField = txtSplitTimestamps;
                return false;
            }

            // The cuts are times in the file; with Trim to a Range on, they have to be inside that range.
            var edges = new List<TimeSpan> { rangeStart };
            edges.AddRange(cuts);
            edges.Add(rangeEnd);
            for (int i = 0; i < edges.Count - 1; i++)
                segments.Add(new Segment(edges[i], edges[i + 1], i == 0, i == edges.Count - 2));
        }
        else if (optSegmentLength.Checked)
        {
            if (!TryParseDuration(txtSegmentLenght.Text, out TimeSpan length) || length <= TimeSpan.Zero)
            {
                error = "Enter a valid segment length (e.g. 7, 0:07, or 0:00:07).";
                invalidField = txtSegmentLenght;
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
                invalidField = txtNoOfSegments;
                return false;
            }

            // Rounded to whole seconds by design: segment boundaries are computed in integer
            // seconds so a 20s range split 3 ways is 7s/7s/6s rather than fractional lengths.
            int totalSecs = (int)Math.Round(rangeDuration.TotalSeconds, MidpointRounding.AwayFromZero);
            if (totalSecs < count)
            {
                error = "The selected range is too short to split into that many segments.";
                invalidField = txtNoOfSegments;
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
    /// "1:30; 4:00; 7,5" -&gt; the times, sorted. Semicolons separate the timestamps, so that both '.' and ','
    /// can be used as the decimal sign inside a time. Each time can also be a percentage ("45%").
    /// A trailing semicolon is ignored. The times are checked against the file by <see cref="TryCheckCuts"/>.
    /// </summary>
    internal static bool TryParseTimestampList(string? input, TimeSpan totalDuration, out List<TimeSpan> cuts, out string error)
    {
        cuts = [];
        error = "";

        var items = (input ?? "").Split(';', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (items.Length == 0)
        {
            error = "Enter at least one timestamp, separated by semicolons (e.g. 1:30; 4:00).";
            return false;
        }

        foreach (string item in items)
        {
            if (!TryParseRangeValue(item, totalDuration, out TimeSpan t))
            {
                error = $"This is not a valid time: {item}";
                return false;
            }
            cuts.Add(t);
        }

        cuts.Sort();
        return true;
    }

    /// <summary>Every cut must be after the start and before the end of the range, and no two may be the same.</summary>
    private static bool TryCheckCuts(List<TimeSpan> cuts, TimeSpan rangeStart, TimeSpan rangeEnd, out string error)
    {
        error = "";
        for (int i = 0; i < cuts.Count; i++)
        {
            if (cuts[i] <= rangeStart || cuts[i] >= rangeEnd)
            {
                error = $"Every timestamp must be after the start ({FormatLengthDisplay(rangeStart)}) and before the end " +
                        $"({FormatLengthDisplay(rangeEnd)}) of the file. This one is not: {FormatLengthDisplay(cuts[i])}";
                return false;
            }
            if (i > 0 && cuts[i] == cuts[i - 1])
            {
                error = $"The same timestamp is entered twice: {FormatLengthDisplay(cuts[i])}";
                return false;
            }
        }
        return true;
    }

    /// <summary>
    /// Parses "7", "0:07", "0:00:07" and fractional/comma variants ("7.5", "7,5") as a duration.
    /// </summary>
    internal static bool TryParseDuration(string? input, out TimeSpan result)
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

    /// <summary>
    /// Same as <see cref="TryParseDuration"/>, but also accepts a trailing "%" (e.g. "45%",
    /// "45.5 %") meaning that percentage of <paramref name="totalDuration"/>. Deliberately does
    /// NOT rewrite the textbox to the resolved time - the percentage is meant to stay reusable
    /// across different media files of different lengths, re-evaluated fresh each time.
    /// </summary>
    private static bool TryParseRangeValue(string? input, TimeSpan totalDuration, out TimeSpan result)
    {
        result = TimeSpan.Zero;
        if (string.IsNullOrWhiteSpace(input)) return false;

        string trimmed = input.Trim();
        if (trimmed.EndsWith('%'))
        {
            string normalized = trimmed[..^1].Trim().Replace(',', '.');
            if (!double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out double percent) || percent < 0)
                return false;

            result = TimeSpan.FromSeconds(totalDuration.TotalSeconds * percent / 100.0);
            return true;
        }

        return TryParseDuration(trimmed, out result);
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
            AppTitle, MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

        if (answer != DialogResult.OK) return false;

        try
        {
            Directory.CreateDirectory(folder); // creates any missing intermediate subfolders too
            return true;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not create the folder:\n{folder}\n\n{ex.Message}",
                AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }

    /// <summary>
    /// Works out the folder for the original file when overwriting: the "Folder for the Original
    /// File" setting (blank = "_old"), with environment variables like %USERPROFILE% expanded. A
    /// relative name is a subfolder of the media file's own folder.
    /// </summary>
    private static bool TryResolveOldFolder(string media, out string folder, out string error)
    {
        folder = "";
        error = "";

        string setting = AppSettings.OldFolder.Trim();
        if (setting.Length == 0) setting = "_old";

        string expanded = Environment.ExpandEnvironmentVariables(setting);
        Match unknown = Regex.Match(expanded, "%[^%\\\\/]+%");
        if (unknown.Success)
        {
            error = $"The folder for the original file contains an unknown variable: {unknown.Value}\n\nChange it in Tools > Settings.";
            return false;
        }
        if (GetInvalidPathCharError(expanded) is string charError)
        {
            error = $"The folder for the original file is not valid.\n\n{charError}\n\nChange it in Tools > Settings.";
            return false;
        }

        try
        {
            folder = Path.GetFullPath(Path.IsPathRooted(expanded)
                ? expanded
                : Path.Combine(Path.GetDirectoryName(Path.GetFullPath(media))!, expanded));
            return true;
        }
        catch (Exception ex)
        {
            error = $"The folder for the original file is not valid.\n\n{ex.Message}\n\nChange it in Tools > Settings.";
            return false;
        }
    }

    /// <summary>"C:\x\a.mp3" -&gt; the same path if free, otherwise "C:\x\a (2).mp3", "a (3).mp3", ... Never picks an existing file.</summary>
    private static string GetUniquePath(string path)
    {
        if (!File.Exists(path) && !Directory.Exists(path)) return path;

        string dir = Path.GetDirectoryName(path) ?? "";
        string name = Path.GetFileNameWithoutExtension(path);
        string ext = Path.GetExtension(path);
        for (int n = 2; ; n++)
        {
            string candidate = Path.Combine(dir, $"{name} ({n}){ext}");
            if (!File.Exists(candidate) && !Directory.Exists(candidate)) return candidate;
        }
    }

    /// <summary>
    /// Swaps the original for the new file: the original goes to <paramref name="oldFolder"/> (created
    /// if needed, never overwriting anything there), then the new file takes its place. If the second
    /// step fails, the original is moved back. Returns where the original ended up.
    /// </summary>
    private static string ReplaceOriginalFile(string media, string newFile, string oldFolder)
    {
        Directory.CreateDirectory(oldFolder);
        SetFolderHidden(oldFolder, AppSettings.HideOldFolder);
        string oldPath = GetUniquePath(Path.Combine(oldFolder, Path.GetFileName(media)));

        File.Move(media, oldPath);
        try
        {
            File.Move(newFile, media);
        }
        catch (Exception ex)
        {
            try
            {
                File.Move(oldPath, media);
            }
            catch (Exception backEx)
            {
                throw new IOException($"{ex.Message}\n\nThe original file could not be moved back either ({backEx.Message}). It is here:\n{oldPath}");
            }
            throw;
        }
        return oldPath;
    }

    /// <summary>Sets or clears the Hidden attribute of a folder. Failure is ignored on purpose.</summary>
    private static void SetFolderHidden(string folder, bool hidden)
    {
        try
        {
            var attributes = File.GetAttributes(folder);
            var wanted = hidden ? attributes | FileAttributes.Hidden : attributes & ~FileAttributes.Hidden;
            if (wanted != attributes) File.SetAttributes(folder, wanted);
        }
        catch { }
    }

    /// <summary>Deletes the unfinished new file and removes its "_new" folder if nothing else is in it.</summary>
    private static void DiscardNewFile(string newFile, string? newFolder)
    {
        try { if (File.Exists(newFile)) File.Delete(newFile); } catch { }
        RemoveFolderIfEmpty(newFolder);
    }

    private static void RemoveFolderIfEmpty(string? folder)
    {
        try
        {
            if (folder != null && Directory.Exists(folder) && !Directory.EnumerateFileSystemEntries(folder).Any())
                Directory.Delete(folder);
        }
        catch { }
    }

    /// <summary>
    /// "Output.mp3" -&gt; "Output - part1.mp3" (only when there's more than one output file - a lone
    /// output with no placeholder keeps the exact typed name). "Output??.mp3" -&gt; "Output01.mp3"
    /// ("?" wins over "#"; the run's length sets the zero-padded width exactly - it does NOT widen
    /// when the segment count exceeds what that width holds, e.g. two "?" gives 01..99 then plain
    /// 100, 101... since PadLeft only ever adds digits, never truncates). Placeholder substitution
    /// always runs, even for a single output file, since a literal "?" left in the path is an
    /// illegal Windows filename character and would otherwise make FFmpeg fail outright.
    /// </summary>
    private static string BuildSegmentFileName(string outputPath, int index, int totalCount)
    {
        string dir = Path.GetDirectoryName(outputPath) ?? "";
        string nameNoExt = Path.GetFileNameWithoutExtension(outputPath);
        string ext = Path.GetExtension(outputPath);

        string? substituted = ReplacePlaceholderRun(nameNoExt, '?', index)
                            ?? ReplacePlaceholderRun(nameNoExt, '#', index);
        string finalName = substituted ?? (totalCount > 1 ? $"{nameNoExt} - part{index}" : nameNoExt);

        return string.IsNullOrEmpty(dir) ? finalName + ext : Path.Combine(dir, finalName + ext);
    }

    private static string? ReplacePlaceholderRun(string name, char placeholder, int index)
    {
        int start = name.IndexOf(placeholder);
        if (start < 0) return null;

        int end = start;
        while (end < name.Length && name[end] == placeholder) end++;

        int width = end - start; // exactly the number of placeholder characters typed
        string numberStr = index.ToString(CultureInfo.InvariantCulture).PadLeft(width, '0');

        return name[..start] + numberStr + name[end..];
    }

    /// <summary>
    /// Picks the PCM codec for WAV output so the source's bit depth is kept (24-bit FLAC/WAV must
    /// not be reduced to 16-bit). Falls back to 16-bit when the source can't be probed.
    /// </summary>
    private static string GetWavPcmCodec(string ffmpeg, string mediaPath)
    {
        try
        {
            var psi = new ProcessStartInfo(DeriveFfprobePath(ffmpeg),
                $"-v error -select_streams a:0 -show_entries stream=codec_name,sample_fmt,bits_per_raw_sample -of default=noprint_wrappers=1 \"{FfmpegPath(mediaPath)}\"")
            {
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            using var proc = Process.Start(psi);
            if (proc == null) return "pcm_s16le";
            string text = proc.StandardOutput.ReadToEnd();
            proc.WaitForExit();

            string Value(string key) => text.Split('\n')
                .Select(l => l.Trim())
                .Where(l => l.StartsWith(key + "=", StringComparison.Ordinal))
                .Select(l => l[(key.Length + 1)..])
                .FirstOrDefault() ?? "";

            string codec = Value("codec_name");
            string sampleFmt = Value("sample_fmt");
            int.TryParse(Value("bits_per_raw_sample"), out int rawBits); // "N/A" -> 0

            if (codec is "pcm_f32le" or "pcm_f32be" || sampleFmt is "flt" or "fltp") return "pcm_f32le";
            if (codec is "pcm_f64le" or "pcm_f64be" || sampleFmt is "dbl" or "dblp") return "pcm_f64le";
            if (codec == "pcm_u8" || sampleFmt is "u8" or "u8p") return "pcm_u8";

            int bits = rawBits > 0 ? rawBits : sampleFmt is "s32" or "s32p" ? 32 : 16;
            return bits > 24 ? "pcm_s32le" : bits > 16 ? "pcm_s24le" : "pcm_s16le";
        }
        catch { return "pcm_s16le"; }
    }

    /// <summary>
    /// Lossy audio settings for the chosen output type. Quality vs Smaller File Size comes from
    /// Tools > Settings (AppSettings.OptimizeAudioFor); WAV and FLAC are lossless and unaffected.
    /// </summary>
    private static string GetLossyAudioArgs(string codec, bool smaller) => codec switch
    {
        "libmp3lame" => smaller ? "-c:a libmp3lame -b:a 192k" : "-c:a libmp3lame -q:a 0", // V0, about 245 kbit/s
        "libvorbis" => smaller ? "-c:a libvorbis -q:a 4" : "-c:a libvorbis -q:a 7",     // about 128 / 224 kbit/s
        "libopus" => smaller ? "-c:a libopus -b:a 96k" : "-c:a libopus -b:a 192k",
        "wmav2" => smaller ? "-c:a wmav2 -b:a 128k" : "-c:a wmav2 -b:a 320k",
        _ => smaller ? "-c:a aac -b:a 192k" : "-c:a aac -b:a 384k",
    };

    private static string GetCodecArgs(string outputExt, bool hasVideoOutput, string ffmpeg, string mediaPath)
    {
        bool smaller = AppSettings.OptimizeAudioFor == "Smaller File Size";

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
                ".webm" => GetLossyAudioArgs("libopus", smaller),
                ".wmv" => GetLossyAudioArgs("wmav2", smaller),
                // Constant bitrate: VBR MP3 in AVI can drift out of sync with the video.
                ".avi" => smaller ? "-c:a libmp3lame -b:a 192k" : "-c:a libmp3lame -b:a 320k",
                _ => GetLossyAudioArgs("aac", smaller),
            };
            return $"{videoCodec} {audioCodec}";
        }

        return outputExt switch
        {
            ".mp3" => GetLossyAudioArgs("libmp3lame", smaller),
            ".wav" => "-c:a " + GetWavPcmCodec(ffmpeg, mediaPath),
            ".flac" => "-c:a flac",
            ".ogg" => GetLossyAudioArgs("libvorbis", smaller),
            ".opus" => GetLossyAudioArgs("libopus", smaller),
            ".wma" => GetLossyAudioArgs("wmav2", smaller),
            _ => GetLossyAudioArgs("aac", smaller), // .aac .m4a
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

        // The same fades apply to sound ("afade") and picture ("fade", to/from black), the latter only
        // when the output has video.
        var audioFilters = new List<string>();
        var videoFilters = new List<string>();
        if (seg.IsFirst && fadeInSecs > 0)
        {
            string d = fadeInSecs.ToString("F3", CultureInfo.InvariantCulture);
            audioFilters.Add($"afade=t=in:st=0:d={d}");
            videoFilters.Add($"fade=t=in:st=0:d={d}");
        }
        if (seg.IsLast && fadeOutSecs > 0)
        {
            double segDur = (seg.End - seg.Start).TotalSeconds;
            string st = Math.Max(0, segDur - fadeOutSecs).ToString("F3", CultureInfo.InvariantCulture);
            string d = fadeOutSecs.ToString("F3", CultureInfo.InvariantCulture);
            audioFilters.Add($"afade=t=out:st={st}:d={d}");
            videoFilters.Add($"fade=t=out:st={st}:d={d}");
        }
        if (audioFilters.Count > 0)
            parts.Add($"-af \"{string.Join(",", audioFilters)}\"");
        if (!extractAudioOnly && videoFilters.Count > 0)
            parts.Add($"-vf \"{string.Join(",", videoFilters)}\"");

        parts.Add($"\"{FfmpegPath(output)}\"");
        return string.Join(" ", parts);
    }

    /// <summary>Which kinds of streams the file has, found with ffprobe (assumes both if it can't be probed).</summary>
    private static (bool HasVideo, bool HasAudio) GetStreamKinds(string ffmpeg, string mediaPath)
    {
        try
        {
            var psi = new ProcessStartInfo(DeriveFfprobePath(ffmpeg),
                $"-v error -show_entries stream=codec_type:stream_disposition=attached_pic -of csv=p=0 \"{FfmpegPath(mediaPath)}\"")
            {
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            using var proc = Process.Start(psi);
            if (proc == null) return (true, true);
            string text = proc.StandardOutput.ReadToEnd();
            proc.WaitForExit();

            // Lines look like "video,0", "video,1" (cover picture) or "audio,0".
            var lines = text.Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0).ToList();
            bool video = lines.Any(l => l.StartsWith("video,0", StringComparison.Ordinal));
            bool audio = lines.Any(l => l.StartsWith("audio", StringComparison.Ordinal));
            return (video, audio);
        }
        catch { return (true, true); }
    }

    /// <summary>
    /// One FFmpeg command that keeps 0..removeStart and removeEnd..end and joins them (concat filter,
    /// re-encoded). The fades happen at the cut: the first part fades out over its last fadeOut seconds
    /// and the second part fades in over its first fadeIn seconds, one after the other, so the length
    /// of the result is exactly what is kept. Returns null when there is nothing to process.
    /// </summary>
    private static string? BuildRemoveRangeArgs(string input, string output, TimeSpan removeStart, TimeSpan removeEnd,
        TimeSpan total, bool useVideo, bool useAudio, string codecArgs, double fadeInSecs, double fadeOutSecs)
    {
        if (!useVideo && !useAudio) return null;

        static string F(double v) => v.ToString("F3", CultureInfo.InvariantCulture);
        double s = removeStart.TotalSeconds, e = removeEnd.TotalSeconds;

        // A fade can't be longer than the part it is in.
        double fadeOut = Math.Min(fadeOutSecs, s);
        double fadeIn = Math.Min(fadeInSecs, total.TotalSeconds - e);

        var chains = new List<string>();
        var concatInputs = new StringBuilder();

        void AddChain(string kind, string trimFilter, string label, string fadeFilter)
        {
            // trim/atrim + reset timestamps, then the optional fade.
            string setpts = kind == "v" ? "setpts=PTS-STARTPTS" : "asetpts=PTS-STARTPTS";
            string chain = $"[0:{kind}]{trimFilter},{setpts}" + (fadeFilter.Length > 0 ? "," + fadeFilter : "") + $"[{label}]";
            chains.Add(chain);
        }

        string fadeOutV = fadeOut > 0 ? $"fade=t=out:st={F(s - fadeOut)}:d={F(fadeOut)}" : "";
        string fadeOutA = fadeOut > 0 ? $"afade=t=out:st={F(s - fadeOut)}:d={F(fadeOut)}" : "";
        string fadeInV = fadeIn > 0 ? $"fade=t=in:st=0:d={F(fadeIn)}" : "";
        string fadeInA = fadeIn > 0 ? $"afade=t=in:st=0:d={F(fadeIn)}" : "";

        if (useVideo)
        {
            AddChain("v", $"trim=start=0:end={F(s)}", "v0", fadeOutV);
            AddChain("v", $"trim=start={F(e)}", "v1", fadeInV);
        }
        if (useAudio)
        {
            AddChain("a", $"atrim=start=0:end={F(s)}", "a0", fadeOutA);
            AddChain("a", $"atrim=start={F(e)}", "a1", fadeInA);
        }

        if (useVideo && useAudio) concatInputs.Append("[v0][a0][v1][a1]concat=n=2:v=1:a=1[v][a]");
        else if (useVideo) concatInputs.Append("[v0][v1]concat=n=2:v=1:a=0[v]");
        else concatInputs.Append("[a0][a1]concat=n=2:v=0:a=1[a]");
        chains.Add(concatInputs.ToString());

        var parts = new List<string>
        {
            "-y",
            $"-i \"{FfmpegPath(input)}\"",
            $"-filter_complex \"{string.Join(";", chains)}\"",
        };
        if (useVideo) parts.Add("-map \"[v]\"");
        if (useAudio) parts.Add("-map \"[a]\"");
        parts.Add(codecArgs);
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

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        Button? button = keyData switch
        {
            Keys.Control | Keys.O => btnOpenFile,
            Keys.Control | Keys.Shift | Keys.O => btnOpenFolder,
            Keys.Control | Keys.E => btnSplit,
            Keys.Alt | Keys.B => btnBrowseForMediaFile,
            _ => null
        };

        if (button != null)
        {
            if (button.Enabled) button.PerformClick();
            return true;
        }

        if (keyData == Keys.F6)
        {
            txtMediaFile.Focus();
            txtMediaFile.SelectAll();
            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (_finishing)
        {
            MessageBox.Show("The original file is being replaced. Please wait a moment.",
                AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
            e.Cancel = true;
            return;
        }

        bool ffmpegBusy = _ffmpegProcess != null && !_ffmpegProcess.HasExited;
        bool scenedetectBusy = _scenedetectProcess != null && !_scenedetectProcess.HasExited;

        if (ffmpegBusy || scenedetectBusy)
        {
            var result = MessageBox.Show(
                "A split is in progress. If you close the application, the output file(s) will be deleted.",
                AppTitle,
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.OK)
            {
                e.Cancel = true;
                return;
            }

            _cancelRequested = true;
            _lastResult = ExitCanceled;
            try { _ffmpegProcess?.Kill(entireProcessTree: true); } catch { }
            try { _scenedetectProcess?.Kill(entireProcessTree: true); } catch { }

            foreach (string f in _currentOutputFiles)
            {
                try { if (File.Exists(f)) File.Delete(f); } catch { }
            }
            RemoveFolderIfEmpty(_tempNewFolder);
        }

        base.OnFormClosing(e);
    }

    private void BtnCancel_Click(object? sender, EventArgs e)
    {
        if (_finishing) return;

        var result = MessageBox.Show(
            "Are you sure you want to cancel the split?",
            AppTitle,
            MessageBoxButtons.OKCancel,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        // The conversion may have finished while the question was open: too late to cancel then.
        if (result != DialogResult.OK || _finishing) return;

        _cancelRequested = true;
        try { _ffmpegProcess?.Kill(entireProcessTree: true); } catch { }
        try { _scenedetectProcess?.Kill(entireProcessTree: true); } catch { }
    }

    private void BtnOpenFile_Click(object? sender, EventArgs e)
    {
        if (_firstOutputFile == null || !File.Exists(_firstOutputFile))
        {
            MessageBox.Show("File not found.", AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        // SweWolf Media Player if it is found, else the program Windows has for the file (see MediaPlayerLauncher).
        MediaPlayerLauncher.Play(_firstOutputFile);
    }

    private void BtnOpenFolder_Click(object? sender, EventArgs e)
    {
        if (_firstOutputFile != null && File.Exists(_firstOutputFile))
        {
            // SweWolf File Explorer if it is found, else the Windows Explorer (see FolderOpener).
            FolderOpener.Open(Path.GetDirectoryName(Path.GetFullPath(_firstOutputFile))!, _firstOutputFile);
            return;
        }

        string folder = GetEffectiveOutputFolder(txtMediaFile.Text.Trim());
        if (string.IsNullOrEmpty(folder))
        {
            MessageBox.Show("No output folder is set.", AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (!Directory.Exists(folder))
        {
            // Just informational - the folder is created (with confirmation) when Split runs, not from here.
            MessageBox.Show($"The output folder \"{folder}\" does not exist.", AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        FolderOpener.Open(folder);
    }

    private void BtnOpenLogFile_Click(object? sender, EventArgs e)
    {
        if (_lastLogFile == null || !File.Exists(_lastLogFile))
        {
            MessageBox.Show("Log file not found.", AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

    /// <summary>
    /// Same search order used everywhere PySceneDetect is located - both to actually run a split
    /// and to report its installed version in the About box - so the two never disagree.
    /// </summary>
    internal static string? FindPySceneDetect()
    {
        string configured = AppSettings.PySceneDetectPath;
        if (!string.IsNullOrEmpty(configured))
        {
            // An explicit setting is authoritative - unlike the auto-detect steps below, it does
            // NOT fall through to them if it doesn't resolve to a real file, since silently
            // ignoring a wrong setting would mask a misconfiguration. Accepts either a folder
            // (scenedetect.exe is assumed to live directly inside it) or the exe's own full path.
            string candidate = Directory.Exists(configured) && !File.Exists(configured)
                ? Path.Combine(configured, "scenedetect.exe")
                : configured;
            return File.Exists(candidate) ? candidate : null;
        }

        string local = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "scenedetect.exe");
        if (File.Exists(local)) return local;

        foreach (string dir in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator))
        {
            string candidate = Path.Combine(dir.Trim(), "scenedetect.exe");
            if (File.Exists(candidate)) return candidate;
        }

        string common = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
            "PySceneDetect", "scenedetect.exe");
        if (File.Exists(common)) return common;

        return null;
    }

    /// <summary>
    /// Ticks "Detecting scenes... Estimated remaining time: ..." down once a second, purely as a
    /// rough (not accurate) sense of progress while <see cref="DetectScenesAsync"/> runs - stops
    /// counting down once it hits zero rather than going negative, since the real detection could
    /// still be running longer than the rough estimate.
    /// </summary>
    private async Task RunDetectionEtaTickerAsync(double estimatedTotalSeconds, CancellationToken token)
    {
        var start = DateTime.UtcNow;
        try
        {
            while (true)
            {
                double remaining = Math.Max(estimatedTotalSeconds - (DateTime.UtcNow - start).TotalSeconds, 0);
                lblEstimatedRemaining.Text = $"Estimated remaining time: {FormatRemainingSeconds(remaining)}";
                await Task.Delay(1000, token);
            }
        }
        catch (OperationCanceledException) { }
    }

    private static string FormatRemainingSeconds(double seconds) =>
        seconds < 60 ? $"{(int)seconds}s" : $"{(int)(seconds / 60)}m {(int)(seconds % 60)}s";

    /// <summary>
    /// Runs PySceneDetect (detect-adaptive) to find scene/shot changes, windowed to [rangeStart,
    /// rangeEnd) unless that's the whole file. Detection itself only produces a CSV of cut points
    /// via "list-scenes" - the actual splitting is still done by this app's own ffmpeg pipeline
    /// (BuildFfmpegArgs/RunSplitAsync), so fades/naming/codec-choice/progress all keep working
    /// exactly as they do for the other two split modes.
    /// </summary>
    /// <remarks>
    /// Unlike before, this no longer deletes <paramref name="tempDir"/>-equivalent (returned as
    /// <c>TempDir</c>) itself - the caller may need the CSV to stay around a bit longer (for the
    /// "Approve Timestamps" review dialog) and is responsible for cleaning it up once truly done.
    /// </remarks>
    private async Task<(List<(TimeSpan Start, TimeSpan End)> Scenes, string Error, string CsvPath, string TempDir)> DetectScenesAsync(
        string scenedetectExe, string media, TimeSpan rangeStart, TimeSpan rangeEnd, TimeSpan totalDuration)
    {
        string tempDir = Path.Combine(Path.GetTempPath(), "SplitMediaFiles-SceneDetect-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        try
        {
            var argParts = new List<string> { $"-i \"{FfmpegPath(media)}\"" };

            bool isFullRange = rangeStart <= TimeSpan.Zero && rangeEnd >= totalDuration;
            if (!isFullRange)
            {
                argParts.Add("time");
                argParts.Add($"--start {FormatSceneDetectTimecode(rangeStart)}");
                argParts.Add($"--end {FormatSceneDetectTimecode(rangeEnd)}");
            }

            argParts.Add("detect-adaptive");
            argParts.Add("list-scenes");
            argParts.Add("--filename scenes.csv");
            argParts.Add($"--output \"{FfmpegPath(tempDir)}\"");
            argParts.Add("--skip-cuts"); // RFC 4180 CSV: header row, then one row per scene, no variable-width cut-list row
            argParts.Add("--quiet"); // suppress list-scenes' own console table dump; keeps default logging for error diagnostics

            var psi = new ProcessStartInfo
            {
                FileName = scenedetectExe,
                Arguments = string.Join(" ", argParts),
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using var process = new Process { StartInfo = psi };
            process.Start();
            _scenedetectProcess = process;

            string stderr = await process.StandardError.ReadToEndAsync();
            await process.StandardOutput.ReadToEndAsync(); // must drain to avoid a full pipe buffer deadlock; content unused
            await process.WaitForExitAsync();

            if (_cancelRequested) return ([], "", "", tempDir);

            if (process.ExitCode != 0)
                return ([], $"Scene detection failed (exit code {process.ExitCode}).\n{stderr}".Trim(), "", tempDir);

            string csvPath = Path.Combine(tempDir, "scenes.csv");
            if (!File.Exists(csvPath))
                return ([], "Scene detection did not produce a scene list.", "", tempDir);

            var scenes = ParseSceneListCsv(csvPath);
            return scenes.Count > 0 ? (scenes, "", csvPath, tempDir) : (scenes, "No scenes were detected.", csvPath, tempDir);
        }
        catch (Exception ex)
        {
            return ([], "Could not run PySceneDetect: " + ex.Message, "", tempDir);
        }
    }

    /// <summary>
    /// Reads the "Start Time (seconds)"/"End Time (seconds)" columns from a PySceneDetect
    /// list-scenes --skip-cuts CSV (header row, then one row per scene). Also reused to re-read
    /// the same file after <see cref="ApproveScenesForm"/> has rewritten it (see
    /// <see cref="WriteSceneListCsv"/>) - both use the same minimal header shape.
    /// </summary>
    internal static List<(TimeSpan Start, TimeSpan End)> ParseSceneListCsv(string csvPath)
    {
        var result = new List<(TimeSpan, TimeSpan)>();
        string[] lines = File.ReadAllLines(csvPath, Encoding.UTF8);
        if (lines.Length < 2) return result;

        string[] headers = lines[0].Split(',');
        int startIdx = Array.IndexOf(headers, "Start Time (seconds)");
        int endIdx = Array.IndexOf(headers, "End Time (seconds)");
        if (startIdx < 0 || endIdx < 0) return result;

        for (int i = 1; i < lines.Length; i++)
        {
            string[] cols = lines[i].Split(',');
            if (cols.Length <= Math.Max(startIdx, endIdx)) continue;

            if (double.TryParse(cols[startIdx], NumberStyles.Float, CultureInfo.InvariantCulture, out double startSecs) &&
                double.TryParse(cols[endIdx], NumberStyles.Float, CultureInfo.InvariantCulture, out double endSecs))
            {
                result.Add((TimeSpan.FromSeconds(startSecs), TimeSpan.FromSeconds(endSecs)));
            }
        }
        return result;
    }

    /// <summary>
    /// Rewrites the scene-list CSV with the (already-approved, already-sorted) scenes from
    /// <see cref="ApproveScenesForm"/> - same minimal header shape <see cref="ParseSceneListCsv"/>
    /// reads back, with a regenerated "Scene Number" column (1-based) since rows may have been
    /// added/removed/reordered. Only these three columns are written - PySceneDetect's own richer
    /// columns (timecodes, frame numbers, length) aren't recomputed since nothing here reads them back.
    /// </summary>
    internal static void WriteSceneListCsv(string csvPath, List<(TimeSpan Start, TimeSpan End)> scenes)
    {
        var lines = new List<string> { "Scene Number,Start Time (seconds),End Time (seconds)" };
        for (int i = 0; i < scenes.Count; i++)
        {
            lines.Add($"{i + 1},{scenes[i].Start.TotalSeconds.ToString(CultureInfo.InvariantCulture)},{scenes[i].End.TotalSeconds.ToString(CultureInfo.InvariantCulture)}");
        }
        File.WriteAllLines(csvPath, lines, Encoding.UTF8);
    }

    /// <summary>HH:MM:SS.fff, with HH not capped at 24 (unlike TimeSpan's own "hh" format specifier).</summary>
    internal static string FormatSceneDetectTimecode(TimeSpan t)
    {
        int totalHours = (int)t.TotalHours;
        return $"{totalHours:D2}:{t.Minutes:D2}:{t.Seconds:D2}.{t.Milliseconds:D3}";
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
