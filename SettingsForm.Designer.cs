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
            grpActionWhenFinished = new GroupBox();
            btnBrowseCustomSoundFile = new Button();
            txtCustomSoundFile = new TextBox();
            lblCustomSoundFile = new Label();
            btnPlayFinishedSplitSound = new Button();
            cboFinishedSplitSound = new ComboBox();
            lblFinishedSplitSound = new Label();
            lblAction = new Label();
            cboActionWhenSplitFinished = new ComboBox();
            grpAudioQuality = new GroupBox();
            cboOptimizeAudioFor = new ComboBox();
            lblOptimizeAudioFor = new Label();
            btnOK = new Button();
            btnCancel = new Button();
            grpOverwrite = new GroupBox();
            txtOldFolder = new TextBox();
            btnBrowseOldFolder = new Button();
            chkHideOldFolder = new CheckBox();
            lblOldFolder = new Label();
            grpUpdate.SuspendLayout();
            grpOutputFolder.SuspendLayout();
            grpPySceneDetect.SuspendLayout();
            grpActionWhenFinished.SuspendLayout();
            grpAudioQuality.SuspendLayout();
            grpOverwrite.SuspendLayout();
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
            grpOutputFolder.Location = new Point(12, 222);
            grpOutputFolder.Name = "grpOutputFolder";
            grpOutputFolder.Size = new Size(360, 90);
            grpOutputFolder.TabIndex = 4;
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
            grpPySceneDetect.Location = new Point(12, 318);
            grpPySceneDetect.Name = "grpPySceneDetect";
            grpPySceneDetect.Size = new Size(360, 90);
            grpPySceneDetect.TabIndex = 5;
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
            // grpActionWhenFinished
            // 
            grpActionWhenFinished.Controls.Add(btnBrowseCustomSoundFile);
            grpActionWhenFinished.Controls.Add(txtCustomSoundFile);
            grpActionWhenFinished.Controls.Add(lblCustomSoundFile);
            grpActionWhenFinished.Controls.Add(btnPlayFinishedSplitSound);
            grpActionWhenFinished.Controls.Add(cboFinishedSplitSound);
            grpActionWhenFinished.Controls.Add(lblFinishedSplitSound);
            grpActionWhenFinished.Controls.Add(lblAction);
            grpActionWhenFinished.Controls.Add(cboActionWhenSplitFinished);
            grpActionWhenFinished.Location = new Point(12, 420);
            grpActionWhenFinished.Name = "grpActionWhenFinished";
            grpActionWhenFinished.Size = new Size(360, 224);
            grpActionWhenFinished.TabIndex = 6;
            grpActionWhenFinished.TabStop = false;
            grpActionWhenFinished.Text = "Action When Split Finished";
            // 
            // btnBrowseCustomSoundFile
            // 
            btnBrowseCustomSoundFile.Location = new Point(316, 168);
            btnBrowseCustomSoundFile.Name = "btnBrowseCustomSoundFile";
            btnBrowseCustomSoundFile.Size = new Size(34, 23);
            btnBrowseCustomSoundFile.TabIndex = 7;
            btnBrowseCustomSoundFile.Text = "...";
            btnBrowseCustomSoundFile.UseVisualStyleBackColor = true;
            btnBrowseCustomSoundFile.Visible = false;
            btnBrowseCustomSoundFile.Click += BtnBrowseCustomSoundFile_Click;
            // 
            // txtCustomSoundFile
            // 
            txtCustomSoundFile.Location = new Point(10, 168);
            txtCustomSoundFile.Name = "txtCustomSoundFile";
            txtCustomSoundFile.Size = new Size(300, 23);
            txtCustomSoundFile.TabIndex = 6;
            txtCustomSoundFile.Visible = false;
            // 
            // lblCustomSoundFile
            // 
            lblCustomSoundFile.AutoSize = true;
            lblCustomSoundFile.Location = new Point(10, 150);
            lblCustomSoundFile.Name = "lblCustomSoundFile";
            lblCustomSoundFile.Size = new Size(107, 15);
            lblCustomSoundFile.TabIndex = 5;
            lblCustomSoundFile.Text = "Custom Sound File";
            lblCustomSoundFile.Visible = false;
            // 
            // btnPlayFinishedSplitSound
            // 
            btnPlayFinishedSplitSound.Location = new Point(316, 108);
            btnPlayFinishedSplitSound.Name = "btnPlayFinishedSplitSound";
            btnPlayFinishedSplitSound.Size = new Size(34, 23);
            btnPlayFinishedSplitSound.TabIndex = 4;
            btnPlayFinishedSplitSound.Text = "▶";
            btnPlayFinishedSplitSound.UseVisualStyleBackColor = true;
            btnPlayFinishedSplitSound.Visible = false;
            btnPlayFinishedSplitSound.Click += BtnPlayFinishedSplitSound_Click;
            // 
            // cboFinishedSplitSound
            // 
            cboFinishedSplitSound.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFinishedSplitSound.FormattingEnabled = true;
            cboFinishedSplitSound.Location = new Point(10, 108);
            cboFinishedSplitSound.Name = "cboFinishedSplitSound";
            cboFinishedSplitSound.Size = new Size(300, 23);
            cboFinishedSplitSound.TabIndex = 3;
            cboFinishedSplitSound.Visible = false;
            // 
            // lblFinishedSplitSound
            // 
            lblFinishedSplitSound.AutoSize = true;
            lblFinishedSplitSound.Location = new Point(10, 90);
            lblFinishedSplitSound.Name = "lblFinishedSplitSound";
            lblFinishedSplitSound.Size = new Size(41, 15);
            lblFinishedSplitSound.TabIndex = 2;
            lblFinishedSplitSound.Text = "Sound";
            lblFinishedSplitSound.Visible = false;
            // 
            // lblAction
            // 
            lblAction.AutoSize = true;
            lblAction.Location = new Point(10, 28);
            lblAction.Name = "lblAction";
            lblAction.Size = new Size(42, 15);
            lblAction.TabIndex = 0;
            lblAction.Text = "Action";
            // 
            // cboActionWhenSplitFinished
            // 
            cboActionWhenSplitFinished.DropDownStyle = ComboBoxStyle.DropDownList;
            cboActionWhenSplitFinished.FormattingEnabled = true;
            cboActionWhenSplitFinished.Items.AddRange(new object[] { "Play a Sound", "Message Box", "None" });
            cboActionWhenSplitFinished.Location = new Point(10, 46);
            cboActionWhenSplitFinished.Name = "cboActionWhenSplitFinished";
            cboActionWhenSplitFinished.Size = new Size(340, 23);
            cboActionWhenSplitFinished.TabIndex = 1;
            // 
            // grpAudioQuality
            // 
            grpAudioQuality.Controls.Add(cboOptimizeAudioFor);
            grpAudioQuality.Controls.Add(lblOptimizeAudioFor);
            grpAudioQuality.Location = new Point(12, 650);
            grpAudioQuality.Name = "grpAudioQuality";
            grpAudioQuality.Size = new Size(360, 90);
            grpAudioQuality.TabIndex = 7;
            grpAudioQuality.TabStop = false;
            grpAudioQuality.Text = "Audio Quality";
            // 
            // cboOptimizeAudioFor
            // 
            cboOptimizeAudioFor.DropDownStyle = ComboBoxStyle.DropDownList;
            cboOptimizeAudioFor.FormattingEnabled = true;
            cboOptimizeAudioFor.Items.AddRange(new object[] { "Quality (Recommended)", "Smaller File Size" });
            cboOptimizeAudioFor.Location = new Point(10, 46);
            cboOptimizeAudioFor.Name = "cboOptimizeAudioFor";
            cboOptimizeAudioFor.Size = new Size(340, 23);
            cboOptimizeAudioFor.TabIndex = 1;
            // 
            // lblOptimizeAudioFor
            // 
            lblOptimizeAudioFor.AutoSize = true;
            lblOptimizeAudioFor.Location = new Point(10, 28);
            lblOptimizeAudioFor.Name = "lblOptimizeAudioFor";
            lblOptimizeAudioFor.Size = new Size(219, 15);
            lblOptimizeAudioFor.TabIndex = 0;
            lblOptimizeAudioFor.Text = "Optimize Audio for (MP3, AAC, OGG, ...)";
            // 
            // btnOK
            // 
            btnOK.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnOK.Location = new Point(216, 753);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(75, 27);
            btnOK.TabIndex = 8;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(297, 753);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 27);
            btnCancel.TabIndex = 9;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // grpOverwrite
            // 
            grpOverwrite.Controls.Add(lblOldFolder);
            grpOverwrite.Controls.Add(txtOldFolder);
            grpOverwrite.Controls.Add(btnBrowseOldFolder);
            grpOverwrite.Controls.Add(chkHideOldFolder);
            grpOverwrite.Location = new Point(12, 108);
            grpOverwrite.Name = "grpOverwrite";
            grpOverwrite.Size = new Size(360, 108);
            grpOverwrite.TabIndex = 3;
            grpOverwrite.TabStop = false;
            grpOverwrite.Text = "Overwrite Media File";
            // 
            // txtOldFolder
            // 
            txtOldFolder.Location = new Point(10, 46);
            txtOldFolder.Name = "txtOldFolder";
            txtOldFolder.Size = new Size(300, 23);
            txtOldFolder.TabIndex = 1;
            // 
            // btnBrowseOldFolder
            // 
            btnBrowseOldFolder.Location = new Point(316, 45);
            btnBrowseOldFolder.Name = "btnBrowseOldFolder";
            btnBrowseOldFolder.Size = new Size(34, 25);
            btnBrowseOldFolder.TabIndex = 2;
            btnBrowseOldFolder.Text = "...";
            btnBrowseOldFolder.UseVisualStyleBackColor = true;
            btnBrowseOldFolder.Click += btnBrowseOldFolder_Click;
            // 
            // chkHideOldFolder
            // 
            chkHideOldFolder.AutoSize = true;
            chkHideOldFolder.Checked = true;
            chkHideOldFolder.CheckState = CheckState.Checked;
            chkHideOldFolder.Location = new Point(10, 76);
            chkHideOldFolder.Name = "chkHideOldFolder";
            chkHideOldFolder.Size = new Size(170, 19);
            chkHideOldFolder.TabIndex = 3;
            chkHideOldFolder.Text = "Set the Folder to Hidden";
            chkHideOldFolder.UseVisualStyleBackColor = true;
            // 
            // lblOldFolder
            // 
            lblOldFolder.AutoSize = true;
            lblOldFolder.Location = new Point(10, 28);
            lblOldFolder.Name = "lblOldFolder";
            lblOldFolder.Size = new Size(250, 15);
            lblOldFolder.TabIndex = 0;
            lblOldFolder.Text = "Folder for the Original File (blank = \"_old\")";
            // 
            // SettingsForm
            // 
            AcceptButton = btnOK;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(384, 778);
            ControlBox = false;
            Controls.Add(grpOverwrite);
            Controls.Add(grpAudioQuality);
            Controls.Add(grpActionWhenFinished);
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
            grpActionWhenFinished.ResumeLayout(false);
            grpActionWhenFinished.PerformLayout();
            grpAudioQuality.ResumeLayout(false);
            grpAudioQuality.PerformLayout();
            grpOverwrite.ResumeLayout(false);
            grpOverwrite.PerformLayout();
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
        private GroupBox grpActionWhenFinished;
        private Label lblAction;
        private ComboBox cboActionWhenSplitFinished;
        private Label lblFinishedSplitSound;
        private ComboBox cboFinishedSplitSound;
        private Button btnPlayFinishedSplitSound;
        private Label lblCustomSoundFile;
        private TextBox txtCustomSoundFile;
        private Button btnBrowseCustomSoundFile;
        private GroupBox grpAudioQuality;
        private Label lblOptimizeAudioFor;
        private ComboBox cboOptimizeAudioFor;
        private Button btnOK;
        private Button btnCancel;
        private GroupBox grpOverwrite;
        private Label lblOldFolder;
        private TextBox txtOldFolder;
        private Button btnBrowseOldFolder;
        private CheckBox chkHideOldFolder;
    }
}
