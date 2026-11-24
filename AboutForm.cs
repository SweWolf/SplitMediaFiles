namespace SplitMediaFiles;

public partial class AboutForm : Form
{
    public AboutForm()
    {
        InitializeComponent();

        var fvi = System.Diagnostics.FileVersionInfo.GetVersionInfo(Application.ExecutablePath);
        lblVersion.Text = $"Version {fvi.FileMajorPart}.{fvi.FileMinorPart}.{fvi.FileBuildPart}";

        lblFfmpegVer.Text = GetFfmpegVersion();
        lnkFfmpeg.LinkClicked += lnkFfmpeg_LinkClicked;

        string? scenedetectExe = Form1.FindPySceneDetect();
        grpSceneDetect.Visible = scenedetectExe != null;
        if (scenedetectExe != null)
            lblPySceneDetect.Text = GetPySceneDetectVersion(scenedetectExe);
        lnkPySceneDetect.LinkClicked += lnkPySceneDetect_LinkClicked;

        try
        {
            string iconPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Resources", "SplitMediaFiles.ico");
            if (File.Exists(iconPath))
            {
                using var ico = new Icon(iconPath, 48, 48);
                picIcon.Image = ico.ToBitmap();
            }
        }
        catch { }
    }

    private static string GetFfmpegVersion()
    {
        try
        {
            var psi = new System.Diagnostics.ProcessStartInfo("ffmpeg", "-version")
            {
                RedirectStandardOutput = true,
                RedirectStandardError  = true,
                UseShellExecute        = false,
                CreateNoWindow         = true
            };
            using var process = System.Diagnostics.Process.Start(psi);
            if (process == null) return "Not found";
            string firstLine = process.StandardOutput.ReadLine() ?? "";
            process.WaitForExit();
            // First line: "ffmpeg version 7.1.1 Copyright (c) ..."
            var match = System.Text.RegularExpressions.Regex.Match(firstLine, @"ffmpeg version (\S+)");
            return match.Success ? match.Groups[1].Value : "Unknown";
        }
        catch { return "Not found"; }
    }

    /// <summary>First line looks like "[PySceneDetect] PySceneDetect 0.7.1".</summary>
    private static string GetPySceneDetectVersion(string scenedetectExe)
    {
        try
        {
            var psi = new System.Diagnostics.ProcessStartInfo(scenedetectExe, "version")
            {
                RedirectStandardOutput = true,
                RedirectStandardError  = true,
                UseShellExecute        = false,
                CreateNoWindow         = true
            };
            using var process = System.Diagnostics.Process.Start(psi);
            if (process == null) return "Not found";
            string firstLine = process.StandardOutput.ReadLine() ?? "";
            process.WaitForExit();
            var match = System.Text.RegularExpressions.Regex.Match(firstLine, @"PySceneDetect (\S+)");
            return match.Success ? match.Groups[1].Value : "Unknown";
        }
        catch { return "Not found"; }
    }

    private void btnClose_Click(object sender, EventArgs e) => Close();

    private void lnkGitHub_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
        {
            FileName        = "https://github.com/SweWolf/SplitMediaFiles",
            UseShellExecute = true,
        });
    }

    private void lnkFfmpeg_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
        {
            FileName        = "https://ffmpeg.org",
            UseShellExecute = true,
        });
    }

    private void lnkPySceneDetect_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
        {
            FileName        = "https://www.scenedetect.com",
            UseShellExecute = true,
        });
    }

    private void lnkSoundCredit_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
        {
            FileName        = "https://pixabay.com/sound-effects/search/notification/",
            UseShellExecute = true,
        });
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.Escape) { Close(); return true; }
        return base.ProcessCmdKey(ref msg, keyData);
    }
}
