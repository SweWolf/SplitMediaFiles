namespace SplitMediaFiles
{
    /// <summary>
    /// Persists application settings to flat files under
    /// %APPDATA%\SweWolfSoftware\SplitMediaFiles\.
    ///
    /// All I/O failures are silently swallowed so the host app is never affected.
    /// </summary>
    internal static class AppSettings
    {
        // -------------------------------------------------------------------------
        // Check for updates on startup: "Yes" (default) | "No"
        // -------------------------------------------------------------------------

        private static readonly string UpdateCheckFile = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SweWolfSoftware", "SplitMediaFiles", "check-for-updates.txt");

        private static string? _cachedUpdateCheck;

        public static string CheckForUpdatesOnStartup
        {
            get
            {
                if (_cachedUpdateCheck != null) return _cachedUpdateCheck;
                try
                {
                    if (File.Exists(UpdateCheckFile))
                    {
                        string v = File.ReadAllText(UpdateCheckFile, System.Text.Encoding.UTF8).Trim();
                        if (v == "Yes" || v == "No")
                        {
                            _cachedUpdateCheck = v;
                            return v;
                        }
                    }
                }
                catch { }
                _cachedUpdateCheck = "Yes";
                return _cachedUpdateCheck;
            }
            set
            {
                _cachedUpdateCheck = value;
                try
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(UpdateCheckFile)!);
                    File.WriteAllText(UpdateCheckFile, value, System.Text.Encoding.UTF8);
                }
                catch { /* never crash the host app */ }
            }
        }

        // -------------------------------------------------------------------------
        // Default output folder: "" (default, meaning "same folder as the input file")
        // -------------------------------------------------------------------------

        private static readonly string DefaultOutputFolderFile = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SweWolfSoftware", "SplitMediaFiles", "default-output-folder.txt");

        private static string? _cachedDefaultOutputFolder;

        public static string DefaultOutputFolder
        {
            get
            {
                if (_cachedDefaultOutputFolder != null) return _cachedDefaultOutputFolder;
                try
                {
                    if (File.Exists(DefaultOutputFolderFile))
                    {
                        _cachedDefaultOutputFolder = File.ReadAllText(DefaultOutputFolderFile, System.Text.Encoding.UTF8).Trim();
                        return _cachedDefaultOutputFolder;
                    }
                }
                catch { }
                _cachedDefaultOutputFolder = "";
                return _cachedDefaultOutputFolder;
            }
            set
            {
                _cachedDefaultOutputFolder = value;
                try
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(DefaultOutputFolderFile)!);
                    File.WriteAllText(DefaultOutputFolderFile, value, System.Text.Encoding.UTF8);
                }
                catch { /* never crash the host app */ }
            }
        }

        // -------------------------------------------------------------------------
        // Folder for the original file when "Overwrite Existing File" is used: "" (default,
        // meaning a "_old" subfolder next to the media file). A relative name is a subfolder of the
        // media file's folder; a full path may contain environment variables, e.g. %USERPROFILE%.
        // -------------------------------------------------------------------------

        private static readonly string OldFolderFile = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SweWolfSoftware", "SplitMediaFiles", "old-folder.txt");

        private static string? _cachedOldFolder;

        public static string OldFolder
        {
            get
            {
                if (_cachedOldFolder != null) return _cachedOldFolder;
                try
                {
                    if (File.Exists(OldFolderFile))
                    {
                        _cachedOldFolder = File.ReadAllText(OldFolderFile, System.Text.Encoding.UTF8).Trim();
                        return _cachedOldFolder;
                    }
                }
                catch { }
                _cachedOldFolder = "";
                return _cachedOldFolder;
            }
            set
            {
                _cachedOldFolder = value;
                try
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(OldFolderFile)!);
                    File.WriteAllText(OldFolderFile, value, System.Text.Encoding.UTF8);
                }
                catch { /* never crash the host app */ }
            }
        }

        // -------------------------------------------------------------------------
        // Hide the folder for the original file: true (default) | false. Applied every time the
        // original is moved there: hidden if true, made visible again if false. Also applies when
        // the folder setting itself is blank ("_old").
        // -------------------------------------------------------------------------

        private static readonly string HideOldFolderFile = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SweWolfSoftware", "SplitMediaFiles", "hide-old-folder.txt");

        private static bool? _cachedHideOldFolder;

        public static bool HideOldFolder
        {
            get
            {
                if (_cachedHideOldFolder != null) return _cachedHideOldFolder.Value;
                try
                {
                    if (File.Exists(HideOldFolderFile))
                    {
                        string v = File.ReadAllText(HideOldFolderFile, System.Text.Encoding.UTF8).Trim();
                        if (v == "Yes" || v == "No")
                        {
                            _cachedHideOldFolder = v == "Yes";
                            return _cachedHideOldFolder.Value;
                        }
                    }
                }
                catch { }
                _cachedHideOldFolder = true;
                return true;
            }
            set
            {
                _cachedHideOldFolder = value;
                try
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(HideOldFolderFile)!);
                    File.WriteAllText(HideOldFolderFile, value ? "Yes" : "No", System.Text.Encoding.UTF8);
                }
                catch { /* never crash the host app */ }
            }
        }

        // -------------------------------------------------------------------------
        // PySceneDetect executable path override: "" (default, meaning "auto-detect" -
        // app folder, then PATH, then a common install location)
        // -------------------------------------------------------------------------

        private static readonly string PySceneDetectPathFile = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SweWolfSoftware", "SplitMediaFiles", "pyscenedetect-path.txt");

        private static string? _cachedPySceneDetectPath;

        public static string PySceneDetectPath
        {
            get
            {
                if (_cachedPySceneDetectPath != null) return _cachedPySceneDetectPath;
                try
                {
                    if (File.Exists(PySceneDetectPathFile))
                    {
                        _cachedPySceneDetectPath = File.ReadAllText(PySceneDetectPathFile, System.Text.Encoding.UTF8).Trim();
                        return _cachedPySceneDetectPath;
                    }
                }
                catch { }
                _cachedPySceneDetectPath = "";
                return _cachedPySceneDetectPath;
            }
            set
            {
                _cachedPySceneDetectPath = value;
                try
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(PySceneDetectPathFile)!);
                    File.WriteAllText(PySceneDetectPathFile, value, System.Text.Encoding.UTF8);
                }
                catch { /* never crash the host app */ }
            }
        }

        // -------------------------------------------------------------------------
        // Action to take when a split finishes: "Play a Sound" (default, matching FFmpegAssistant -
        // this app hasn't been publicly released yet, so there's no existing behavior to preserve)
        // | "Message Box" | "None"
        // -------------------------------------------------------------------------

        private static readonly string ActionWhenSplitFinishedFile = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SweWolfSoftware", "SplitMediaFiles", "action-when-split-finished.txt");

        private static string? _cachedActionWhenSplitFinished;

        public static string ActionWhenSplitFinished
        {
            get
            {
                if (_cachedActionWhenSplitFinished != null) return _cachedActionWhenSplitFinished;
                try
                {
                    if (File.Exists(ActionWhenSplitFinishedFile))
                    {
                        string v = File.ReadAllText(ActionWhenSplitFinishedFile, System.Text.Encoding.UTF8).Trim();
                        if (v == "Play a Sound" || v == "Message Box" || v == "None")
                        {
                            _cachedActionWhenSplitFinished = v;
                            return v;
                        }
                    }
                }
                catch { }
                _cachedActionWhenSplitFinished = "Play a Sound";
                return _cachedActionWhenSplitFinished;
            }
            set
            {
                _cachedActionWhenSplitFinished = value;
                try
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(ActionWhenSplitFinishedFile)!);
                    File.WriteAllText(ActionWhenSplitFinishedFile, value, System.Text.Encoding.UTF8);
                }
                catch { /* never crash the host app */ }
            }
        }

        // -------------------------------------------------------------------------
        // Optimize audio for: "Quality" (default) | "Smaller File Size". Picks the bitrate or
        // quality level of lossy audio output (MP3, AAC/M4A, OGG, Opus, WMA and the audio track of
        // video output). WAV and FLAC are lossless and not affected.
        // -------------------------------------------------------------------------

        private static readonly string OptimizeAudioForFile = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SweWolfSoftware", "SplitMediaFiles", "optimize-audio-for.txt");

        private static string? _cachedOptimizeAudioFor;

        public static string OptimizeAudioFor
        {
            get
            {
                if (_cachedOptimizeAudioFor != null) return _cachedOptimizeAudioFor;
                try
                {
                    if (File.Exists(OptimizeAudioForFile))
                    {
                        string v = File.ReadAllText(OptimizeAudioForFile, System.Text.Encoding.UTF8).Trim();
                        if (v == "Quality" || v == "Smaller File Size")
                        {
                            _cachedOptimizeAudioFor = v;
                            return v;
                        }
                    }
                }
                catch { }
                _cachedOptimizeAudioFor = "Quality";
                return _cachedOptimizeAudioFor;
            }
            set
            {
                _cachedOptimizeAudioFor = value;
                try
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(OptimizeAudioForFile)!);
                    File.WriteAllText(OptimizeAudioForFile, value, System.Text.Encoding.UTF8);
                }
                catch { /* never crash the host app */ }
            }
        }

        // -------------------------------------------------------------------------
        // Sound file (Resources\*.wav, or a full path to a custom file) used when
        // ActionWhenSplitFinished == "Play a Sound"
        // -------------------------------------------------------------------------

        private static readonly string FinishedSplitSoundFileSetting = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SweWolfSoftware", "SplitMediaFiles", "finished-split-sound.txt");

        private static string? _cachedFinishedSplitSound;

        public static string FinishedSplitSoundFile
        {
            get
            {
                if (_cachedFinishedSplitSound != null) return _cachedFinishedSplitSound;
                try
                {
                    if (File.Exists(FinishedSplitSoundFileSetting))
                    {
                        _cachedFinishedSplitSound = File.ReadAllText(FinishedSplitSoundFileSetting, System.Text.Encoding.UTF8).Trim();
                        return _cachedFinishedSplitSound;
                    }
                }
                catch { }
                _cachedFinishedSplitSound = "";
                return _cachedFinishedSplitSound;
            }
            set
            {
                _cachedFinishedSplitSound = value;
                try
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(FinishedSplitSoundFileSetting)!);
                    File.WriteAllText(FinishedSplitSoundFileSetting, value, System.Text.Encoding.UTF8);
                }
                catch { /* never crash the host app */ }
            }
        }
    }
}
