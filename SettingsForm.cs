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
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            AppSettings.CheckForUpdatesOnStartup = cboNewVersionCheck.SelectedItem?.ToString() ?? "Yes";
            AppSettings.DefaultOutputFolder = txtDefaultOutputFolder.Text.Trim();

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

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
