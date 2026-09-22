namespace SplitMediaFiles;

partial class AboutForm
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
        pnlHeader = new Panel();
        picIcon = new PictureBox();
        lblAppName = new Label();
        lblVersion = new Label();
        pnlContent = new Panel();
        grpFfmpeg = new GroupBox();
        lblFfmpegVer = new Label();
        lblFfmpegVerHeader = new Label();
        lnkFfmpeg = new LinkLabel();
        label1 = new Label();
        lblDescription = new Label();
        lblCopyright = new Label();
        lnkGitHub = new LinkLabel();
        lblBuiltWithHeader = new Label();
        lblBuiltWith = new Label();
        btnClose = new Button();
        grpSceneDetect = new GroupBox();
        lblPySceneDetect = new Label();
        label3 = new Label();
        lnkPySceneDetect = new LinkLabel();
        label4 = new Label();
        grpSound = new GroupBox();
        lnkSoundCredit = new LinkLabel();
        pnlHeader.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picIcon).BeginInit();
        pnlContent.SuspendLayout();
        grpFfmpeg.SuspendLayout();
        grpSceneDetect.SuspendLayout();
        grpSound.SuspendLayout();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(15, 52, 96);
        pnlHeader.Controls.Add(picIcon);
        pnlHeader.Controls.Add(lblAppName);
        pnlHeader.Controls.Add(lblVersion);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(440, 88);
        pnlHeader.TabIndex = 0;
        // 
        // picIcon
        // 
        picIcon.Location = new Point(20, 16);
        picIcon.Name = "picIcon";
        picIcon.Size = new Size(52, 52);
        picIcon.SizeMode = PictureBoxSizeMode.Zoom;
        picIcon.TabIndex = 0;
        picIcon.TabStop = false;
        // 
        // lblAppName
        // 
        lblAppName.AutoSize = true;
        lblAppName.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        lblAppName.ForeColor = Color.White;
        lblAppName.Location = new Point(84, 16);
        lblAppName.Name = "lblAppName";
        lblAppName.Size = new Size(168, 28);
        lblAppName.TabIndex = 1;
        lblAppName.Text = "Split Media Files";
        // 
        // lblVersion
        // 
        lblVersion.AutoSize = true;
        lblVersion.Font = new Font("Segoe UI", 9F);
        lblVersion.ForeColor = Color.FromArgb(160, 195, 225);
        lblVersion.Location = new Point(86, 54);
        lblVersion.Name = "lblVersion";
        lblVersion.Size = new Size(72, 15);
        lblVersion.TabIndex = 2;
        lblVersion.Text = "Version 1.0.0";
        // 
        // pnlContent
        // 
        pnlContent.BackColor = Color.White;
        pnlContent.Controls.Add(grpSound);
        pnlContent.Controls.Add(grpSceneDetect);
        pnlContent.Controls.Add(grpFfmpeg);
        pnlContent.Controls.Add(lblDescription);
        pnlContent.Controls.Add(lblCopyright);
        pnlContent.Controls.Add(lnkGitHub);
        pnlContent.Controls.Add(lblBuiltWithHeader);
        pnlContent.Controls.Add(lblBuiltWith);
        pnlContent.Controls.Add(btnClose);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(0, 88);
        pnlContent.Name = "pnlContent";
        pnlContent.Size = new Size(440, 500);
        pnlContent.TabIndex = 1;
        // 
        // grpFfmpeg
        // 
        grpFfmpeg.Controls.Add(lblFfmpegVer);
        grpFfmpeg.Controls.Add(lblFfmpegVerHeader);
        grpFfmpeg.Controls.Add(lnkFfmpeg);
        grpFfmpeg.Controls.Add(label1);
        grpFfmpeg.Location = new Point(15, 195);
        grpFfmpeg.Name = "grpFfmpeg";
        grpFfmpeg.Size = new Size(405, 78);
        grpFfmpeg.TabIndex = 6;
        grpFfmpeg.TabStop = false;
        grpFfmpeg.Text = "FFmpeg";
        // 
        // lblFfmpegVer
        // 
        lblFfmpegVer.AutoSize = true;
        lblFfmpegVer.Location = new Point(122, 50);
        lblFfmpegVer.Name = "lblFfmpegVer";
        lblFfmpegVer.Size = new Size(28, 15);
        lblFfmpegVer.TabIndex = 3;
        lblFfmpegVer.Text = "?.?.?";
        // 
        // lblFfmpegVerHeader
        // 
        lblFfmpegVerHeader.AutoSize = true;
        lblFfmpegVerHeader.Location = new Point(6, 50);
        lblFfmpegVerHeader.Name = "lblFfmpegVerHeader";
        lblFfmpegVerHeader.Size = new Size(98, 15);
        lblFfmpegVerHeader.TabIndex = 2;
        lblFfmpegVerHeader.Text = "Installed version: ";
        // 
        // lnkFfmpeg
        // 
        lnkFfmpeg.AutoSize = true;
        lnkFfmpeg.Location = new Point(122, 19);
        lnkFfmpeg.Name = "lnkFfmpeg";
        lnkFfmpeg.Size = new Size(107, 15);
        lnkFfmpeg.TabIndex = 1;
        lnkFfmpeg.TabStop = true;
        lnkFfmpeg.Text = "https://ffmpeg.org";
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Location = new Point(6, 19);
        label1.Name = "label1";
        label1.Size = new Size(66, 15);
        label1.TabIndex = 0;
        label1.Text = "Web Page: ";
        // 
        // lblDescription
        // 
        lblDescription.Font = new Font("Segoe UI", 9.5F);
        lblDescription.ForeColor = Color.FromArgb(50, 50, 50);
        lblDescription.Location = new Point(20, 18);
        lblDescription.Name = "lblDescription";
        lblDescription.Size = new Size(400, 36);
        lblDescription.TabIndex = 7;
        lblDescription.Text = "Splits a media file into one or more output files using FFmpeg.";
        // 
        // lblCopyright
        // 
        lblCopyright.AutoSize = true;
        lblCopyright.Font = new Font("Segoe UI", 9F);
        lblCopyright.ForeColor = Color.FromArgb(120, 120, 120);
        lblCopyright.Location = new Point(20, 62);
        lblCopyright.Name = "lblCopyright";
        lblCopyright.Size = new Size(102, 15);
        lblCopyright.TabIndex = 1;
        lblCopyright.Text = "SweWolf Software";
        // 
        // lnkGitHub
        // 
        lnkGitHub.AutoSize = true;
        lnkGitHub.Font = new Font("Segoe UI", 9F);
        lnkGitHub.Location = new Point(20, 84);
        lnkGitHub.Name = "lnkGitHub";
        lnkGitHub.Size = new Size(244, 15);
        lnkGitHub.TabIndex = 2;
        lnkGitHub.TabStop = true;
        lnkGitHub.Text = "https://github.com/SweWolf/SplitMediaFiles";
        lnkGitHub.LinkClicked += lnkGitHub_LinkClicked;
        // 
        // lblBuiltWithHeader
        // 
        lblBuiltWithHeader.AutoSize = true;
        lblBuiltWithHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblBuiltWithHeader.ForeColor = Color.FromArgb(50, 50, 50);
        lblBuiltWithHeader.Location = new Point(20, 116);
        lblBuiltWithHeader.Name = "lblBuiltWithHeader";
        lblBuiltWithHeader.Size = new Size(64, 15);
        lblBuiltWithHeader.TabIndex = 3;
        lblBuiltWithHeader.Text = "Built with:";
        // 
        // lblBuiltWith
        // 
        lblBuiltWith.Font = new Font("Segoe UI", 9F);
        lblBuiltWith.ForeColor = Color.FromArgb(80, 80, 80);
        lblBuiltWith.Location = new Point(20, 136);
        lblBuiltWith.Name = "lblBuiltWith";
        lblBuiltWith.Size = new Size(400, 52);
        lblBuiltWith.TabIndex = 4;
        lblBuiltWith.Text = "• .NET 10 / Windows Forms";
        // 
        // btnClose
        // 
        btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnClose.BackColor = Color.FromArgb(15, 52, 96);
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnClose.ForeColor = Color.White;
        btnClose.Location = new Point(340, 451);
        btnClose.Name = "btnClose";
        btnClose.Size = new Size(80, 28);
        btnClose.TabIndex = 10;
        btnClose.Text = "Close";
        btnClose.UseVisualStyleBackColor = false;
        btnClose.Click += btnClose_Click;
        // 
        // grpSceneDetect
        // 
        grpSceneDetect.Controls.Add(lblPySceneDetect);
        grpSceneDetect.Controls.Add(label3);
        grpSceneDetect.Controls.Add(lnkPySceneDetect);
        grpSceneDetect.Controls.Add(label4);
        grpSceneDetect.Location = new Point(15, 290);
        grpSceneDetect.Name = "grpSceneDetect";
        grpSceneDetect.Size = new Size(405, 78);
        grpSceneDetect.TabIndex = 8;
        grpSceneDetect.TabStop = false;
        grpSceneDetect.Text = "PySceneDetect";
        grpSceneDetect.Visible = false;
        // 
        // lblPySceneDetect
        // 
        lblPySceneDetect.AutoSize = true;
        lblPySceneDetect.Location = new Point(122, 50);
        lblPySceneDetect.Name = "lblPySceneDetect";
        lblPySceneDetect.Size = new Size(28, 15);
        lblPySceneDetect.TabIndex = 3;
        lblPySceneDetect.Text = "?.?.?";
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.Location = new Point(6, 50);
        label3.Name = "label3";
        label3.Size = new Size(98, 15);
        label3.TabIndex = 2;
        label3.Text = "Installed version: ";
        // 
        // lnkPySceneDetect
        // 
        lnkPySceneDetect.AutoSize = true;
        lnkPySceneDetect.Location = new Point(122, 19);
        lnkPySceneDetect.Name = "lnkPySceneDetect";
        lnkPySceneDetect.Size = new Size(167, 15);
        lnkPySceneDetect.TabIndex = 1;
        lnkPySceneDetect.TabStop = true;
        lnkPySceneDetect.Text = "https://www.scenedetect.com";
        // 
        // label4
        // 
        label4.AutoSize = true;
        label4.Location = new Point(6, 19);
        label4.Name = "label4";
        label4.Size = new Size(66, 15);
        label4.TabIndex = 0;
        label4.Text = "Web Page: ";
        //
        // grpSound
        //
        grpSound.Controls.Add(lnkSoundCredit);
        grpSound.Location = new Point(15, 385);
        grpSound.Name = "grpSound";
        grpSound.Size = new Size(405, 50);
        grpSound.TabIndex = 9;
        grpSound.TabStop = false;
        grpSound.Text = "Sound";
        //
        // lnkSoundCredit
        //
        lnkSoundCredit.AutoSize = true;
        lnkSoundCredit.Location = new Point(6, 20);
        lnkSoundCredit.Name = "lnkSoundCredit";
        lnkSoundCredit.Size = new Size(244, 15);
        lnkSoundCredit.TabIndex = 0;
        lnkSoundCredit.TabStop = true;
        lnkSoundCredit.Text = "Notification sounds downloaded from pixabay.com";
        lnkSoundCredit.LinkClicked += lnkSoundCredit_LinkClicked;
        //
        // AboutForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(440, 588);
        Controls.Add(pnlContent);
        Controls.Add(pnlHeader);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "AboutForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "About Split Media Files";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)picIcon).EndInit();
        pnlContent.ResumeLayout(false);
        pnlContent.PerformLayout();
        grpFfmpeg.ResumeLayout(false);
        grpFfmpeg.PerformLayout();
        grpSceneDetect.ResumeLayout(false);
        grpSceneDetect.PerformLayout();
        grpSound.ResumeLayout(false);
        grpSound.PerformLayout();
        ResumeLayout(false);
    }

    private Panel pnlHeader;
    private PictureBox picIcon;
    private Label lblAppName;
    private Label lblVersion;
    private Panel pnlContent;
    private GroupBox grpFfmpeg;
    private Label lblFfmpegVerHeader;
    private LinkLabel lnkFfmpeg;
    private Label label1;
    private Label lblFfmpegVer;
    private Label lblDescription;
    private Label lblCopyright;
    private Label lblBuiltWithHeader;
    private Label lblBuiltWith;
    private LinkLabel lnkGitHub;
    private Button btnClose;
    private GroupBox grpSceneDetect;
    private Label lblPySceneDetect;
    private Label label3;
    private LinkLabel lnkPySceneDetect;
    private Label label4;
    private GroupBox grpSound;
    private LinkLabel lnkSoundCredit;
}
