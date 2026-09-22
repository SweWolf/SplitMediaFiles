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
    }
}
