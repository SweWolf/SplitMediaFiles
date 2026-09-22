namespace SplitMediaFiles
{
    partial class SettingsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            grpUpdate = new GroupBox();
            cboNewVersionCheck = new ComboBox();
            label4 = new Label();
            grpOutputFolder = new GroupBox();
            btnBrowseDefaultOutputFolder = new Button();
            txtDefaultOutputFolder = new TextBox();
            lblDefaultOutputFolder = new Label();
            grpPySceneDetect = new GroupBox();
            btnBrowsePySceneDetectPath = new Button();
            txtPySceneDetectPath = new TextBox();
            lblPySceneDetectPath = new Label();
            btnOK = new Button();
            btnCancel = new Button();
            grpUpdate.SuspendLayout();
            grpOutputFolder.SuspendLayout();
            grpPySceneDetect.SuspendLayout();
            SuspendLayout();
            // 
            // grpUpdate
            // 
            grpUpdate.Controls.Add(cboNewVersionCheck);
            grpUpdate.Controls.Add(label4);
            grpUpdate.Location = new Point(12, 12);
            grpUpdate.Name = "grpUpdate";
            grpUpdate.Size = new Size(360, 90);
            grpUpdate.TabIndex = 0;
            grpUpdate.TabStop = false;
            grpUpdate.Text = "Check for new version";
            // 
            // cboNewVersionCheck
            // 
            cboNewVersionCheck.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNewVersionCheck.FormattingEnabled = true;
            cboNewVersionCheck.Items.AddRange(new object[] { "Yes", "No" });
            cboNewVersionCheck.Location = new Point(10, 46);
            cboNewVersionCheck.Name = "cboNewVersionCheck";
            cboNewVersionCheck.Size = new Size(218, 23);
            cboNewVersionCheck.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(10, 28);
            label4.Name = "label4";
            label4.Size = new Size(177, 15);
            label4.TabIndex = 0;
            label4.Text = "Check for new version at startup";
            // 
            // grpOutputFolder
            // 
            grpOutputFolder.Controls.Add(btnBrowseDefaultOutputFolder);
            grpOutputFolder.Controls.Add(txtDefaultOutputFolder);
            grpOutputFolder.Controls.Add(lblDefaultOutputFolder);
            grpOutputFolder.Location = new Point(12, 108);
            grpOutputFolder.Name = "grpOutputFolder";
            grpOutputFolder.Size = new Size(360, 90);
            grpOutputFolder.TabIndex = 3;
            grpOutputFolder.TabStop = false;
            grpOutputFolder.Text = "Default output folder";
            // 
            // btnBrowseDefaultOutputFolder
            // 
            btnBrowseDefaultOutputFolder.Location = new Point(316, 45);
            btnBrowseDefaultOutputFolder.Name = "btnBrowseDefaultOutputFolder";
            btnBrowseDefaultOutputFolder.Size = new Size(34, 25);
            btnBrowseDefaultOutputFolder.TabIndex = 2;
            btnBrowseDefaultOutputFolder.Text = "...";
            btnBrowseDefaultOutputFolder.UseVisualStyleBackColor = true;
            btnBrowseDefaultOutputFolder.Click += btnBrowseDefaultOutputFolder_Click;
            // 
            // txtDefaultOutputFolder
            // 
            txtDefaultOutputFolder.Location = new Point(10, 46);
            txtDefaultOutputFolder.Name = "txtDefaultOutputFolder";
            txtDefaultOutputFolder.Size = new Size(300, 23);
            txtDefaultOutputFolder.TabIndex = 1;
            // 
            // lblDefaultOutputFolder
            // 
            lblDefaultOutputFolder.AutoSize = true;
            lblDefaultOutputFolder.Location = new Point(10, 28);
            lblDefaultOutputFolder.Name = "lblDefaultOutputFolder";
            lblDefaultOutputFolder.Size = new Size(237, 15);
            lblDefaultOutputFolder.TabIndex = 0;
            lblDefaultOutputFolder.Text = "Blank = use the same folder as the input file";
            // 
            // grpPySceneDetect
            // 
            grpPySceneDetect.Controls.Add(btnBrowsePySceneDetectPath);
            grpPySceneDetect.Controls.Add(txtPySceneDetectPath);
            grpPySceneDetect.Controls.Add(lblPySceneDetectPath);
            grpPySceneDetect.Location = new Point(12, 204);
            grpPySceneDetect.Name = "grpPySceneDetect";
            grpPySceneDetect.Size = new Size(360, 90);
            grpPySceneDetect.TabIndex = 4;
            grpPySceneDetect.TabStop = false;
            grpPySceneDetect.Text = "PySceneDetect (used by the \"Detect Scenes\" split mode)";
            // 
            // btnBrowsePySceneDetectPath
            // 
            btnBrowsePySceneDetectPath.Location = new Point(316, 45);
            btnBrowsePySceneDetectPath.Name = "btnBrowsePySceneDetectPath";
            btnBrowsePySceneDetectPath.Size = new Size(34, 25);
            btnBrowsePySceneDetectPath.TabIndex = 2;
            btnBrowsePySceneDetectPath.Text = "...";
            btnBrowsePySceneDetectPath.UseVisualStyleBackColor = true;
            btnBrowsePySceneDetectPath.Click += btnBrowsePySceneDetectPath_Click;
            // 
            // txtPySceneDetectPath
            // 
            txtPySceneDetectPath.Location = new Point(10, 46);
            txtPySceneDetectPath.Name = "txtPySceneDetectPath";
            txtPySceneDetectPath.Size = new Size(300, 23);
            txtPySceneDetectPath.TabIndex = 1;
            // 
            // lblPySceneDetectPath
            // 
            lblPySceneDetectPath.AutoSize = true;
            lblPySceneDetectPath.Location = new Point(10, 28);
            lblPySceneDetectPath.Name = "lblPySceneDetectPath";
            lblPySceneDetectPath.Size = new Size(312, 15);
            lblPySceneDetectPath.TabIndex = 0;
            lblPySceneDetectPath.Text = "Folder or scenedetect.exe path (if set, only this is checked)";
            // 
            // btnOK
            // 
            btnOK.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnOK.Location = new Point(216, 312);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(75, 27);
            btnOK.TabIndex = 5;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(297, 312);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 27);
            btnCancel.TabIndex = 6;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // SettingsForm
            // 
            AcceptButton = btnOK;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(384, 351);
            ControlBox = false;
            Controls.Add(grpPySceneDetect);
            Controls.Add(grpOutputFolder);
            Controls.Add(grpUpdate);
            Controls.Add(btnOK);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SettingsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Settings";
            Load += SettingsForm_Load;
            grpUpdate.ResumeLayout(false);
            grpUpdate.PerformLayout();
            grpOutputFolder.ResumeLayout(false);
            grpOutputFolder.PerformLayout();
            grpPySceneDetect.ResumeLayout(false);
            grpPySceneDetect.PerformLayout();
            ResumeLayout(false);
        }

        private GroupBox grpUpdate;
        private ComboBox cboNewVersionCheck;
        private Label label4;
        private GroupBox grpOutputFolder;
        private Button btnBrowseDefaultOutputFolder;
        private TextBox txtDefaultOutputFolder;
        private Label lblDefaultOutputFolder;
        private GroupBox grpPySceneDetect;
        private Button btnBrowsePySceneDetectPath;
        private TextBox txtPySceneDetectPath;
        private Label lblPySceneDetectPath;
        private Button btnOK;
        private Button btnCancel;
    }
}
