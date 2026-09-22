namespace SplitMediaFiles
{
    internal partial class SettingsForm : Form
    {
        public SettingsForm()
        {
            InitializeComponent();
        }

        private void SettingsForm_Load(object sender, EventArgs e)
        {
            cboNewVersionCheck.SelectedItem = AppSettings.CheckForUpdatesOnStartup;
            txtDefaultOutputFolder.Text = AppSettings.DefaultOutputFolder;
            txtPySceneDetectPath.Text = AppSettings.PySceneDetectPath;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            AppSettings.CheckForUpdatesOnStartup = cboNewVersionCheck.SelectedItem?.ToString() ?? "Yes";
            AppSettings.DefaultOutputFolder = txtDefaultOutputFolder.Text.Trim();
            AppSettings.PySceneDetectPath = txtPySceneDetectPath.Text.Trim();

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnBrowseDefaultOutputFolder_Click(object sender, EventArgs e)
        {
            using var dlg = new FolderBrowserDialog { Description = "Select default output folder" };

            if (Directory.Exists(txtDefaultOutputFolder.Text.Trim()))
                dlg.SelectedPath = txtDefaultOutputFolder.Text.Trim();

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
