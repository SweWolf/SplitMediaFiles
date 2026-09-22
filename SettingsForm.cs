namespace SplitMediaFiles
{
    internal partial class SettingsForm : Form
    {
        private const string CustomSoundSentinel = "Custom Sound File...";

        public SettingsForm()
        {
            InitializeComponent();
            Form1.WireSelectAllOnFocus(this);
        }

        private void SettingsForm_Load(object sender, EventArgs e)
        {
            cboNewVersionCheck.SelectedItem = AppSettings.CheckForUpdatesOnStartup;
            txtDefaultOutputFolder.Text = AppSettings.DefaultOutputFolder;
            txtPySceneDetectPath.Text = AppSettings.PySceneDetectPath;

            cboFinishedSplitSound.Items.AddRange(SoundLibrary.GetAvailableSounds().ToArray());
            cboFinishedSplitSound.Items.Add(CustomSoundSentinel);

            cboActionWhenSplitFinished.SelectedItem = AppSettings.ActionWhenSplitFinished;

            string savedSound = AppSettings.FinishedSplitSoundFile;
            if (string.IsNullOrEmpty(savedSound))
                savedSound = SoundLibrary.DefaultSoundFileName;

            var soundOptions = cboFinishedSplitSound.Items.OfType<SoundOption>().ToList();
            SoundOption? match = soundOptions.FirstOrDefault(o => o.FileName == savedSound);
            if (match != null)
            {
                cboFinishedSplitSound.SelectedItem = match;
            }
            else
            {
                // Not one of the bundled sounds — treat the saved value as a custom file path
                cboFinishedSplitSound.SelectedItem = CustomSoundSentinel;
                txtCustomSoundFile.Text = savedSound;
            }

            cboActionWhenSplitFinished.SelectedIndexChanged += CboActionWhenSplitFinished_SelectedIndexChanged;
            cboFinishedSplitSound.SelectedIndexChanged += CboFinishedSplitSound_SelectedIndexChanged;
            UpdateSoundControlsVisibility();
        }

        private void CboActionWhenSplitFinished_SelectedIndexChanged(object? sender, EventArgs e) => UpdateSoundControlsVisibility();

        private void CboFinishedSplitSound_SelectedIndexChanged(object? sender, EventArgs e) => UpdateSoundControlsVisibility();

        private void UpdateSoundControlsVisibility()
        {
            bool playSound = cboActionWhenSplitFinished.SelectedItem?.ToString() == "Play a Sound";
            cboFinishedSplitSound.Visible = playSound;
            lblFinishedSplitSound.Visible = playSound;
            btnPlayFinishedSplitSound.Visible = playSound;

            bool customSound = playSound && IsCustomSoundSelected;
            lblCustomSoundFile.Visible = customSound;
            txtCustomSoundFile.Visible = customSound;
            btnBrowseCustomSoundFile.Visible = customSound;
        }

        private bool IsCustomSoundSelected => (cboFinishedSplitSound.SelectedItem as string) == CustomSoundSentinel;

        /// <summary>
        /// Returns the sound identifier to persist/play for the current selection: the bundled
        /// file name, or the full path typed/browsed into the custom-sound text box.
        /// </summary>
        private string GetSelectedSoundIdentifier()
        {
            if (IsCustomSoundSelected)
                return txtCustomSoundFile.Text.Trim();

            return (cboFinishedSplitSound.SelectedItem as SoundOption)?.FileName ?? string.Empty;
        }

        private void BtnPlayFinishedSplitSound_Click(object? sender, EventArgs e)
        {
            SoundLibrary.Play(GetSelectedSoundIdentifier());
        }

        private void BtnBrowseCustomSoundFile_Click(object? sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog
            {
                Title = "Select custom sound file",
                Filter = "WAV audio files (*.wav)|*.wav",
                DefaultExt = "wav"
            };
            Form1.SeedDialogLocation(dlg, txtCustomSoundFile.Text);

            if (dlg.ShowDialog() != DialogResult.OK) return;

            if (!string.Equals(Path.GetExtension(dlg.FileName), ".wav", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Audio file must be of the type WAV.", "Invalid File", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            txtCustomSoundFile.Text = dlg.FileName;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            bool playSound = cboActionWhenSplitFinished.SelectedItem?.ToString() == "Play a Sound";
            if (playSound && IsCustomSoundSelected)
            {
                string customPath = txtCustomSoundFile.Text.Trim();
                if (string.IsNullOrEmpty(customPath) || !string.Equals(Path.GetExtension(customPath), ".wav", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Audio file must be of the type WAV.", "Invalid File", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            AppSettings.CheckForUpdatesOnStartup = cboNewVersionCheck.SelectedItem?.ToString() ?? "Yes";
            AppSettings.DefaultOutputFolder = txtDefaultOutputFolder.Text.Trim();
            AppSettings.PySceneDetectPath = txtPySceneDetectPath.Text.Trim();
            AppSettings.ActionWhenSplitFinished = cboActionWhenSplitFinished.SelectedItem?.ToString() ?? "Play a Sound";
            AppSettings.FinishedSplitSoundFile = GetSelectedSoundIdentifier();

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnBrowseDefaultOutputFolder_Click(object sender, EventArgs e)
        {
            using var dlg = new FolderBrowserDialog { Description = "Select default output folder", UseDescriptionForTitle = true };

            string current = txtDefaultOutputFolder.Text.Trim();
            if (Directory.Exists(current))
                // A trailing separator is required for the shell folder picker to navigate
                // straight into this folder - see the same fix in Form1's own folder browse button.
                dlg.SelectedPath = Path.TrimEndingDirectorySeparator(current) + Path.DirectorySeparatorChar;

            if (dlg.ShowDialog() == DialogResult.OK)
                txtDefaultOutputFolder.Text = dlg.SelectedPath;
        }

        private void btnBrowsePySceneDetectPath_Click(object sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog
            {
                Title = "Select scenedetect.exe",
                Filter = "scenedetect.exe|scenedetect.exe|Executable files (*.exe)|*.exe|All files (*.*)|*.*"
            };
            Form1.SeedDialogLocation(dlg, txtPySceneDetectPath.Text);

            if (dlg.ShowDialog() == DialogResult.OK)
                txtPySceneDetectPath.Text = dlg.FileName;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
