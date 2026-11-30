namespace SplitMediaFiles;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        txtMediaFile = new TextBox();
        label1 = new Label();
        btnBrowseForMediaFile = new Button();
        grpInput = new GroupBox();
        lblLength = new Label();
        lblFadeOut = new Label();
        lblFadeIn = new Label();
        txtFadeOutLength = new TextBox();
        txtFadeInLength = new TextBox();
        lblInputEnd = new Label();
        lblInputStart = new Label();
        txtInputEnd = new TextBox();
        txtInputStart = new TextBox();
        chkTrimToRange = new CheckBox();
        chkRemoveRange = new CheckBox();
        groupBox2 = new GroupBox();
        chkOverwriteExistingFile = new CheckBox();
        radSceneDetect = new RadioButton();
        radSplitAtTimestamps = new RadioButton();
        txtSplitTimestamps = new TextBox();
        chkApproveTimestamps = new CheckBox();
        cboOutputFileType = new ComboBox();
        label4 = new Label();
        btnBrowseOutputFolder = new Button();
        label2 = new Label();
        txtOutputFolder = new TextBox();
        txtNoOfSegments = new TextBox();
        optNumberOfSegments = new RadioButton();
        optSegmentLength = new RadioButton();
        txtSegmentLenght = new TextBox();
        chkSplitIntoSegments = new CheckBox();
        txtOutputFile = new TextBox();
        label3 = new Label();
        btnBrowseForOutputFile = new Button();
        btnSplit = new Button();
        lblStatus = new Label();
        txtStatus = new Label();
        lblEstimatedRemaining = new Label();
        progressBar = new TextProgressBar();
        btnCancel = new Button();
        menuStrip = new MenuStrip();
        menuTools = new ToolStripMenuItem();
        menuCreateShortcut = new ToolStripMenuItem();
        menuSettings = new ToolStripMenuItem();
        helpToolStripMenuItem = new ToolStripMenuItem();
        menuViewHelp = new ToolStripMenuItem();
        menuViewHelpSeparator = new ToolStripSeparator();
        aboutToolStripMenuItem = new ToolStripMenuItem();
        menuNewVersion = new ToolStripMenuItem();
        btnOpenLogFile = new Button();
        btnOpenFolder = new Button();
        btnOpenFile = new Button();
        toolTip = new ToolTip(components);
        btnClear = new Button();
        grpInput.SuspendLayout();
        groupBox2.SuspendLayout();
        menuStrip.SuspendLayout();
        SuspendLayout();
        // 
        // txtMediaFile
        // 
        txtMediaFile.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtMediaFile.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        txtMediaFile.Location = new Point(20, 49);
        txtMediaFile.Name = "txtMediaFile";
        txtMediaFile.Size = new Size(645, 29);
        txtMediaFile.TabIndex = 0;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Font = new Font("Segoe UI", 12F);
        label1.Location = new Point(20, 25);
        label1.Name = "label1";
        label1.Size = new Size(81, 21);
        label1.TabIndex = 1;
        label1.Text = "Media File";
        // 
        // btnBrowseForMediaFile
        // 
        btnBrowseForMediaFile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnBrowseForMediaFile.Location = new Point(696, 49);
        btnBrowseForMediaFile.Name = "btnBrowseForMediaFile";
        btnBrowseForMediaFile.Size = new Size(37, 29);
        btnBrowseForMediaFile.TabIndex = 1;
        btnBrowseForMediaFile.Text = "...";
        btnBrowseForMediaFile.UseVisualStyleBackColor = true;
        // 
        // grpInput
        // 
        grpInput.Controls.Add(lblLength);
        grpInput.Controls.Add(lblFadeOut);
        grpInput.Controls.Add(lblFadeIn);
        grpInput.Controls.Add(txtFadeOutLength);
        grpInput.Controls.Add(txtFadeInLength);
        grpInput.Controls.Add(lblInputEnd);
        grpInput.Controls.Add(lblInputStart);
        grpInput.Controls.Add(txtInputEnd);
        grpInput.Controls.Add(txtInputStart);
        grpInput.Controls.Add(chkTrimToRange);
        grpInput.Controls.Add(chkRemoveRange);
        grpInput.Controls.Add(txtMediaFile);
        grpInput.Controls.Add(btnBrowseForMediaFile);
        grpInput.Controls.Add(label1);
        grpInput.Font = new Font("Segoe UI", 12F);
        grpInput.Location = new Point(12, 27);
        grpInput.Name = "grpInput";
        grpInput.Size = new Size(1042, 168);
        grpInput.TabIndex = 5;
        grpInput.TabStop = false;
        grpInput.Text = "Input";
        // 
        // lblLength
        // 
        lblLength.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblLength.AutoSize = true;
        lblLength.Location = new Point(782, 53);
        lblLength.Name = "lblLength";
        lblLength.Size = new Size(0, 21);
        lblLength.TabIndex = 32;
        // 
        // lblFadeOut
        // 
        lblFadeOut.AutoSize = true;
        lblFadeOut.Location = new Point(845, 98);
        lblFadeOut.Name = "lblFadeOut";
        lblFadeOut.Size = new Size(90, 21);
        lblFadeOut.TabIndex = 31;
        lblFadeOut.Text = "Fade out (s)";
        lblFadeOut.Visible = false;
        // 
        // lblFadeIn
        // 
        lblFadeIn.AutoSize = true;
        lblFadeIn.Location = new Point(657, 98);
        lblFadeIn.Name = "lblFadeIn";
        lblFadeIn.Size = new Size(80, 21);
        lblFadeIn.TabIndex = 30;
        lblFadeIn.Text = "Fade in (s)";
        lblFadeIn.Visible = false;
        // 
        // txtFadeOutLength
        // 
        txtFadeOutLength.Location = new Point(941, 95);
        txtFadeOutLength.Name = "txtFadeOutLength";
        txtFadeOutLength.Size = new Size(82, 29);
        txtFadeOutLength.TabIndex = 7;
        txtFadeOutLength.Text = "0";
        txtFadeOutLength.Visible = false;
        // 
        // txtFadeInLength
        // 
        txtFadeInLength.Location = new Point(743, 95);
        txtFadeInLength.Name = "txtFadeInLength";
        txtFadeInLength.Size = new Size(82, 29);
        txtFadeInLength.TabIndex = 6;
        txtFadeInLength.Text = "0";
        txtFadeInLength.Visible = false;
        // 
        // lblInputEnd
        // 
        lblInputEnd.AutoSize = true;
        lblInputEnd.Location = new Point(461, 98);
        lblInputEnd.Name = "lblInputEnd";
        lblInputEnd.Size = new Size(53, 21);
        lblInputEnd.TabIndex = 27;
        lblInputEnd.Text = "End at";
        lblInputEnd.Visible = false;
        // 
        // lblInputStart
        // 
        lblInputStart.AutoSize = true;
        lblInputStart.Location = new Point(279, 98);
        lblInputStart.Name = "lblInputStart";
        lblInputStart.Size = new Size(59, 21);
        lblInputStart.TabIndex = 26;
        lblInputStart.Text = "Start at";
        lblInputStart.Visible = false;
        // 
        // txtInputEnd
        // 
        txtInputEnd.Location = new Point(520, 95);
        txtInputEnd.Name = "txtInputEnd";
        txtInputEnd.Size = new Size(82, 29);
        txtInputEnd.TabIndex = 5;
        txtInputEnd.Visible = false;
        // 
        // txtInputStart
        // 
        txtInputStart.Location = new Point(344, 95);
        txtInputStart.Name = "txtInputStart";
        txtInputStart.Size = new Size(82, 29);
        txtInputStart.TabIndex = 4;
        txtInputStart.Visible = false;
        // 
        // chkTrimToRange
        // 
        chkTrimToRange.AutoSize = true;
        chkTrimToRange.Location = new Point(20, 97);
        chkTrimToRange.Name = "chkTrimToRange";
        chkTrimToRange.Size = new Size(138, 25);
        chkTrimToRange.TabIndex = 2;
        chkTrimToRange.Text = "Trim to a Range";
        chkTrimToRange.UseVisualStyleBackColor = true;
        //
        // chkRemoveRange
        //
        chkRemoveRange.AutoSize = true;
        chkRemoveRange.Location = new Point(20, 130);
        chkRemoveRange.Name = "chkRemoveRange";
        chkRemoveRange.Size = new Size(152, 25);
        chkRemoveRange.TabIndex = 3;
        chkRemoveRange.Text = "Remove a Range";
        chkRemoveRange.UseVisualStyleBackColor = true;
        // 
        // groupBox2
        // 
        groupBox2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        groupBox2.Controls.Add(chkOverwriteExistingFile);
        groupBox2.Controls.Add(radSceneDetect);
        groupBox2.Controls.Add(radSplitAtTimestamps);
        groupBox2.Controls.Add(txtSplitTimestamps);
        groupBox2.Controls.Add(chkApproveTimestamps);
        groupBox2.Controls.Add(cboOutputFileType);
        groupBox2.Controls.Add(label4);
        groupBox2.Controls.Add(btnBrowseOutputFolder);
        groupBox2.Controls.Add(label2);
        groupBox2.Controls.Add(txtOutputFolder);
        groupBox2.Controls.Add(txtNoOfSegments);
        groupBox2.Controls.Add(optNumberOfSegments);
        groupBox2.Controls.Add(optSegmentLength);
        groupBox2.Controls.Add(txtSegmentLenght);
        groupBox2.Controls.Add(chkSplitIntoSegments);
        groupBox2.Controls.Add(txtOutputFile);
        groupBox2.Controls.Add(label3);
        groupBox2.Controls.Add(btnBrowseForOutputFile);
        groupBox2.Font = new Font("Segoe UI", 12F);
        groupBox2.Location = new Point(12, 215);
        groupBox2.Name = "groupBox2";
        groupBox2.Size = new Size(967, 350);
        groupBox2.TabIndex = 6;
        groupBox2.TabStop = false;
        groupBox2.Text = "Output";
        // 
        // chkOverwriteExistingFile
        // 
        chkOverwriteExistingFile.AutoSize = true;
        chkOverwriteExistingFile.Location = new Point(17, 164);
        chkOverwriteExistingFile.Name = "chkOverwriteExistingFile";
        chkOverwriteExistingFile.Size = new Size(183, 25);
        chkOverwriteExistingFile.TabIndex = 11;
        chkOverwriteExistingFile.Text = "Overwrite Existing File";
        chkOverwriteExistingFile.UseVisualStyleBackColor = true;
        // 
        // radSceneDetect
        // 
        radSceneDetect.AutoSize = true;
        radSceneDetect.Location = new Point(265, 159);
        radSceneDetect.Name = "radSceneDetect";
        radSceneDetect.Size = new Size(117, 25);
        radSceneDetect.TabIndex = 6;
        radSceneDetect.TabStop = true;
        radSceneDetect.Text = "Scene Detect";
        radSceneDetect.UseVisualStyleBackColor = true;
        //
        // radSplitAtTimestamps
        //
        radSplitAtTimestamps.AutoSize = true;
        radSplitAtTimestamps.Location = new Point(265, 118);
        radSplitAtTimestamps.Name = "radSplitAtTimestamps";
        radSplitAtTimestamps.Size = new Size(176, 25);
        radSplitAtTimestamps.TabIndex = 5;
        radSplitAtTimestamps.TabStop = true;
        radSplitAtTimestamps.Text = "Split at Timestamps";
        radSplitAtTimestamps.UseVisualStyleBackColor = true;
        //
        // txtSplitTimestamps
        //
        txtSplitTimestamps.Location = new Point(461, 114);
        txtSplitTimestamps.Name = "txtSplitTimestamps";
        txtSplitTimestamps.PlaceholderText = "e.g. 1:30; 4:00; 7:15";
        txtSplitTimestamps.Size = new Size(480, 29);
        txtSplitTimestamps.TabIndex = 10;
        txtSplitTimestamps.Visible = false;
        // 
        // chkApproveTimestamps
        // 
        chkApproveTimestamps.AutoSize = true;
        chkApproveTimestamps.Location = new Point(440, 159);
        chkApproveTimestamps.Name = "chkApproveTimestamps";
        chkApproveTimestamps.Size = new Size(287, 25);
        chkApproveTimestamps.TabIndex = 7;
        chkApproveTimestamps.Text = "Approve Timestamps Before Splitting";
        chkApproveTimestamps.UseVisualStyleBackColor = true;
        // 
        // cboOutputFileType
        // 
        cboOutputFileType.DropDownStyle = ComboBoxStyle.DropDownList;
        cboOutputFileType.FormattingEnabled = true;
        cboOutputFileType.Location = new Point(14, 303);
        cboOutputFileType.Name = "cboOutputFileType";
        cboOutputFileType.Size = new Size(300, 29);
        cboOutputFileType.TabIndex = 14;
        // 
        // label4
        // 
        label4.AutoSize = true;
        label4.Location = new Point(11, 278);
        label4.Name = "label4";
        label4.Size = new Size(123, 21);
        label4.TabIndex = 14;
        label4.Text = "Output File Type";
        // 
        // btnBrowseOutputFolder
        // 
        btnBrowseOutputFolder.Location = new Point(909, 225);
        btnBrowseOutputFolder.Name = "btnBrowseOutputFolder";
        btnBrowseOutputFolder.Size = new Size(37, 29);
        btnBrowseOutputFolder.TabIndex = 13;
        btnBrowseOutputFolder.Text = "...";
        btnBrowseOutputFolder.UseVisualStyleBackColor = true;
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Font = new Font("Segoe UI", 12F);
        label2.Location = new Point(8, 202);
        label2.Name = "label2";
        label2.Size = new Size(434, 21);
        label2.TabIndex = 12;
        label2.Text = "Output Folder (optional, Blank = same folder as the input file)";
        // 
        // txtOutputFolder
        // 
        txtOutputFolder.Location = new Point(12, 226);
        txtOutputFolder.Name = "txtOutputFolder";
        txtOutputFolder.Size = new Size(879, 29);
        txtOutputFolder.TabIndex = 12;
        // 
        // txtNoOfSegments
        // 
        txtNoOfSegments.Location = new Point(461, 73);
        txtNoOfSegments.Name = "txtNoOfSegments";
        txtNoOfSegments.Size = new Size(132, 29);
        txtNoOfSegments.TabIndex = 9;
        // 
        // optNumberOfSegments
        // 
        optNumberOfSegments.AutoSize = true;
        optNumberOfSegments.Location = new Point(265, 77);
        optNumberOfSegments.Name = "optNumberOfSegments";
        optNumberOfSegments.Size = new Size(177, 25);
        optNumberOfSegments.TabIndex = 4;
        optNumberOfSegments.TabStop = true;
        optNumberOfSegments.Text = "Number of Segments";
        optNumberOfSegments.UseVisualStyleBackColor = true;
        // 
        // optSegmentLength
        // 
        optSegmentLength.AutoSize = true;
        optSegmentLength.Checked = true;
        optSegmentLength.Location = new Point(265, 36);
        optSegmentLength.Name = "optSegmentLength";
        optSegmentLength.Size = new Size(147, 25);
        optSegmentLength.TabIndex = 3;
        optSegmentLength.TabStop = true;
        optSegmentLength.Text = "Length (h:mm:ss)";
        optSegmentLength.UseVisualStyleBackColor = true;
        // 
        // txtSegmentLenght
        // 
        txtSegmentLenght.Font = new Font("Segoe UI", 12F);
        txtSegmentLenght.Location = new Point(461, 32);
        txtSegmentLenght.Name = "txtSegmentLenght";
        txtSegmentLenght.Size = new Size(133, 29);
        txtSegmentLenght.TabIndex = 8;
        txtSegmentLenght.Visible = false;
        // 
        // chkSplitIntoSegments
        // 
        chkSplitIntoSegments.AutoSize = true;
        chkSplitIntoSegments.Font = new Font("Segoe UI", 12F);
        chkSplitIntoSegments.Location = new Point(17, 34);
        chkSplitIntoSegments.Name = "chkSplitIntoSegments";
        chkSplitIntoSegments.Size = new Size(164, 25);
        chkSplitIntoSegments.TabIndex = 2;
        chkSplitIntoSegments.Text = "Split into Segments";
        chkSplitIntoSegments.UseVisualStyleBackColor = true;
        // 
        // txtOutputFile
        // 
        txtOutputFile.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        txtOutputFile.Location = new Point(337, 302);
        txtOutputFile.Name = "txtOutputFile";
        txtOutputFile.Size = new Size(554, 29);
        txtOutputFile.TabIndex = 15;
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.Font = new Font("Segoe UI", 12F);
        label3.Location = new Point(337, 278);
        label3.Name = "label3";
        label3.Size = new Size(150, 21);
        label3.TabIndex = 1;
        label3.Text = "Output File Name(s)";
        // 
        // btnBrowseForOutputFile
        // 
        btnBrowseForOutputFile.Location = new Point(909, 301);
        btnBrowseForOutputFile.Name = "btnBrowseForOutputFile";
        btnBrowseForOutputFile.Size = new Size(37, 29);
        btnBrowseForOutputFile.TabIndex = 16;
        btnBrowseForOutputFile.Text = "...";
        btnBrowseForOutputFile.UseVisualStyleBackColor = true;
        // 
        // btnSplit
        // 
        btnSplit.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnSplit.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnSplit.Location = new Point(14, 579);
        btnSplit.Name = "btnSplit";
        btnSplit.Size = new Size(127, 37);
        btnSplit.TabIndex = 16;
        btnSplit.Text = "Start";
        btnSplit.UseVisualStyleBackColor = true;
        btnSplit.Click += btnSplit_Click;
        // 
        // lblStatus
        // 
        lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblStatus.AutoSize = true;
        lblStatus.Font = new Font("Segoe UI", 10F);
        lblStatus.Location = new Point(12, 626);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(47, 19);
        lblStatus.TabIndex = 13;
        lblStatus.Text = "Status";
        // 
        // txtStatus
        // 
        txtStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtStatus.BackColor = SystemColors.Window;
        txtStatus.BorderStyle = BorderStyle.FixedSingle;
        txtStatus.Location = new Point(65, 626);
        txtStatus.Name = "txtStatus";
        txtStatus.Padding = new Padding(5, 0, 0, 0);
        txtStatus.Size = new Size(989, 23);
        txtStatus.TabIndex = 14;
        txtStatus.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblEstimatedRemaining
        // 
        lblEstimatedRemaining.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblEstimatedRemaining.AutoSize = true;
        lblEstimatedRemaining.Font = new Font("Segoe UI", 10F);
        lblEstimatedRemaining.Location = new Point(12, 656);
        lblEstimatedRemaining.Name = "lblEstimatedRemaining";
        lblEstimatedRemaining.Size = new Size(186, 19);
        lblEstimatedRemaining.TabIndex = 15;
        lblEstimatedRemaining.Text = "Estimated remaining time: —";
        // 
        // progressBar
        // 
        progressBar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        progressBar.Location = new Point(12, 680);
        progressBar.Name = "progressBar";
        progressBar.Size = new Size(1042, 23);
        progressBar.TabIndex = 22;
        progressBar.TabStop = false;
        // 
        // btnCancel
        // 
        btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnCancel.Enabled = false;
        btnCancel.Font = new Font("Segoe UI", 12F);
        btnCancel.Location = new Point(162, 579);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(127, 37);
        btnCancel.TabIndex = 17;
        btnCancel.Text = "Cancel";
        btnCancel.UseVisualStyleBackColor = true;
        // 
        // menuStrip
        // 
        menuStrip.Items.AddRange(new ToolStripItem[] { menuTools, helpToolStripMenuItem, menuNewVersion });
        menuStrip.Location = new Point(0, 0);
        menuStrip.Name = "menuStrip";
        menuStrip.Size = new Size(1066, 24);
        menuStrip.TabIndex = 18;
        // 
        // menuTools
        // 
        menuTools.DropDownItems.AddRange(new ToolStripItem[] { menuCreateShortcut, menuSettings });
        menuTools.Name = "menuTools";
        menuTools.Size = new Size(47, 20);
        menuTools.Text = "Tools";
        // 
        // menuCreateShortcut
        // 
        menuCreateShortcut.Name = "menuCreateShortcut";
        menuCreateShortcut.Size = new Size(165, 22);
        menuCreateShortcut.Text = "Create Shortcut...";
        menuCreateShortcut.Click += menuCreateShortcut_Click;
        // 
        // menuSettings
        // 
        menuSettings.Name = "menuSettings";
        menuSettings.Size = new Size(165, 22);
        menuSettings.Text = "Settings";
        menuSettings.Click += menuSettings_Click;
        // 
        // helpToolStripMenuItem
        // 
        helpToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { menuViewHelp, menuViewHelpSeparator, aboutToolStripMenuItem });
        helpToolStripMenuItem.Name = "helpToolStripMenuItem";
        helpToolStripMenuItem.Size = new Size(44, 20);
        helpToolStripMenuItem.Text = "Help";
        // 
        // menuViewHelp
        //
        menuViewHelp.Name = "menuViewHelp";
        menuViewHelp.ShortcutKeys = Keys.F1;
        menuViewHelp.Size = new Size(205, 22);
        menuViewHelp.Text = "Split Media Files Help";
        menuViewHelp.Click += menuViewHelp_Click;
        //
        // menuViewHelpSeparator
        //
        menuViewHelpSeparator.Name = "menuViewHelpSeparator";
        menuViewHelpSeparator.Size = new Size(202, 6);
        //
        // aboutToolStripMenuItem
        //
        aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
        aboutToolStripMenuItem.Size = new Size(107, 22);
        aboutToolStripMenuItem.Text = "About";
        aboutToolStripMenuItem.Click += aboutToolStripMenuItem_Click;
        // 
        // menuNewVersion
        // 
        menuNewVersion.Alignment = ToolStripItemAlignment.Right;
        menuNewVersion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        menuNewVersion.ForeColor = Color.Green;
        menuNewVersion.Name = "menuNewVersion";
        menuNewVersion.Size = new Size(142, 20);
        menuNewVersion.Text = "New Version Available";
        menuNewVersion.Visible = false;
        menuNewVersion.Click += menuNewVersion_Click;
        // 
        // btnOpenLogFile
        // 
        btnOpenLogFile.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnOpenLogFile.Enabled = false;
        btnOpenLogFile.Font = new Font("Segoe UI", 12F);
        btnOpenLogFile.Location = new Point(363, 721);
        btnOpenLogFile.Name = "btnOpenLogFile";
        btnOpenLogFile.Size = new Size(153, 36);
        btnOpenLogFile.TabIndex = 21;
        btnOpenLogFile.Text = "Open Log File";
        btnOpenLogFile.UseVisualStyleBackColor = true;
        // 
        // btnOpenFolder
        // 
        btnOpenFolder.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnOpenFolder.Font = new Font("Segoe UI", 12F);
        btnOpenFolder.Location = new Point(187, 721);
        btnOpenFolder.Name = "btnOpenFolder";
        btnOpenFolder.Size = new Size(153, 36);
        btnOpenFolder.TabIndex = 20;
        btnOpenFolder.Text = "Open Folder";
        btnOpenFolder.UseVisualStyleBackColor = true;
        // 
        // btnOpenFile
        // 
        btnOpenFile.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnOpenFile.Enabled = false;
        btnOpenFile.Font = new Font("Segoe UI", 12F);
        btnOpenFile.Location = new Point(12, 721);
        btnOpenFile.Name = "btnOpenFile";
        btnOpenFile.Size = new Size(153, 36);
        btnOpenFile.TabIndex = 19;
        btnOpenFile.Text = "Open File";
        btnOpenFile.UseVisualStyleBackColor = true;
        // 
        // toolTip
        // 
        toolTip.AutoPopDelay = 15000;
        toolTip.InitialDelay = 400;
        toolTip.ReshowDelay = 100;
        // 
        // btnClear
        // 
        btnClear.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnClear.Font = new Font("Segoe UI", 12F);
        btnClear.Location = new Point(310, 579);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(127, 37);
        btnClear.TabIndex = 18;
        btnClear.Text = "Clear";
        btnClear.UseVisualStyleBackColor = true;
        // 
        // Form1
        // 
        AcceptButton = btnSplit;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1066, 771);
        Controls.Add(btnClear);
        Controls.Add(btnOpenLogFile);
        Controls.Add(btnOpenFolder);
        Controls.Add(btnOpenFile);
        Controls.Add(btnCancel);
        Controls.Add(progressBar);
        Controls.Add(lblEstimatedRemaining);
        Controls.Add(txtStatus);
        Controls.Add(lblStatus);
        Controls.Add(btnSplit);
        Controls.Add(groupBox2);
        Controls.Add(grpInput);
        Controls.Add(menuStrip);
        MainMenuStrip = menuStrip;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Split Media Files";
        grpInput.ResumeLayout(false);
        grpInput.PerformLayout();
        groupBox2.ResumeLayout(false);
        groupBox2.PerformLayout();
        menuStrip.ResumeLayout(false);
        menuStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TextBox txtMediaFile;
    private Label label1;
    private Button btnBrowseForMediaFile;
    private GroupBox grpInput;
    private GroupBox groupBox2;
    private TextBox txtOutputFile;
    private Label label3;
    private Button btnBrowseForOutputFile;
    private Button btnSplit;
    private Label lblStatus;
    private Label txtStatus;
    private Label lblEstimatedRemaining;
    private TextProgressBar progressBar;
    private Button btnCancel;
    private MenuStrip menuStrip;
    private ToolStripMenuItem menuTools;
    private ToolStripMenuItem menuCreateShortcut;
    private ToolStripMenuItem menuSettings;
    private ToolStripMenuItem helpToolStripMenuItem;
    private ToolStripMenuItem menuViewHelp;
    private ToolStripSeparator menuViewHelpSeparator;
    private ToolStripMenuItem aboutToolStripMenuItem;
    private ToolStripMenuItem menuNewVersion;
    private Button btnOpenLogFile;
    private Button btnOpenFolder;
    private Button btnOpenFile;
    private CheckBox chkTrimToRange;
    private CheckBox chkRemoveRange;
    private Label lblInputEnd;
    private Label lblInputStart;
    private TextBox txtInputEnd;
    private TextBox txtInputStart;
    private Label lblFadeOut;
    private Label lblFadeIn;
    private TextBox txtFadeOutLength;
    private TextBox txtFadeInLength;
    private CheckBox chkSplitIntoSegments;
    private TextBox txtSegmentLenght;
    private RadioButton optSegmentLength;
    private TextBox txtNoOfSegments;
    private RadioButton optNumberOfSegments;
    private ToolTip toolTip;
    private Label lblLength;
    private Label label2;
    private TextBox txtOutputFolder;
    private ComboBox cboOutputFileType;
    private Label label4;
    private Button btnBrowseOutputFolder;
    private RadioButton radSceneDetect;
    private RadioButton radSplitAtTimestamps;
    private TextBox txtSplitTimestamps;
    private Button btnClear;
    private CheckBox chkApproveTimestamps;
    private CheckBox chkOverwriteExistingFile;
}
