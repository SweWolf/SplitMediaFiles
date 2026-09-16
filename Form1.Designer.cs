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
        txtMediaFile = new TextBox();
        label1 = new Label();
        btnBrowseForMediaFile = new Button();
        grpInput = new GroupBox();
        lblFadeOut = new Label();
        lblFadeIn = new Label();
        txtFadeOutLength = new TextBox();
        txtFadeInLength = new TextBox();
        lblInputEnd = new Label();
        lblInputStart = new Label();
        txtInputEnd = new TextBox();
        txtInputStart = new TextBox();
        chkUseTheCompleteFile = new CheckBox();
        groupBox2 = new GroupBox();
        txtOutputFile = new TextBox();
        label3 = new Label();
        btnBrowseForOutputFile = new Button();
        btnSplit = new Button();
        lblEstimatedRemaining = new Label();
        progressBar = new TextProgressBar();
        btnCancel = new Button();
        menuStrip = new MenuStrip();
        menuSetup = new ToolStripMenuItem();
        menuCreateShortcut = new ToolStripMenuItem();
        helpToolStripMenuItem = new ToolStripMenuItem();
        aboutToolStripMenuItem = new ToolStripMenuItem();
        btnOpenLogFile = new Button();
        btnOpenFolder = new Button();
        btnOpenFile = new Button();
        grpInput.SuspendLayout();
        groupBox2.SuspendLayout();
        menuStrip.SuspendLayout();
        SuspendLayout();
        //
        // txtMediaFile
        //
        txtMediaFile.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        txtMediaFile.Location = new Point(20, 46);
        txtMediaFile.Name = "txtMediaFile";
        txtMediaFile.Size = new Size(645, 29);
        txtMediaFile.TabIndex = 0;
        //
        // label1
        //
        label1.AutoSize = true;
        label1.Font = new Font("Segoe UI", 12F);
        label1.Location = new Point(20, 22);
        label1.Name = "label1";
        label1.Size = new Size(97, 21);
        label1.TabIndex = 1;
        label1.Text = "Media File";
        //
        // btnBrowseForMediaFile
        //
        btnBrowseForMediaFile.Location = new Point(696, 46);
        btnBrowseForMediaFile.Name = "btnBrowseForMediaFile";
        btnBrowseForMediaFile.Size = new Size(37, 29);
        btnBrowseForMediaFile.TabIndex = 1;
        btnBrowseForMediaFile.Text = "...";
        btnBrowseForMediaFile.UseVisualStyleBackColor = true;
        //
        // grpInput
        //
        grpInput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        grpInput.Controls.Add(lblFadeOut);
        grpInput.Controls.Add(lblFadeIn);
        grpInput.Controls.Add(txtFadeOutLength);
        grpInput.Controls.Add(txtFadeInLength);
        grpInput.Controls.Add(lblInputEnd);
        grpInput.Controls.Add(lblInputStart);
        grpInput.Controls.Add(txtInputEnd);
        grpInput.Controls.Add(txtInputStart);
        grpInput.Controls.Add(chkUseTheCompleteFile);
        grpInput.Controls.Add(txtMediaFile);
        grpInput.Controls.Add(btnBrowseForMediaFile);
        grpInput.Controls.Add(label1);
        grpInput.Font = new Font("Segoe UI", 12F);
        grpInput.Location = new Point(12, 27);
        grpInput.Name = "grpInput";
        grpInput.Size = new Size(1042, 466);
        grpInput.TabIndex = 5;
        grpInput.TabStop = false;
        grpInput.Text = "Input";
        //
        // lblFadeOut
        //
        lblFadeOut.AutoSize = true;
        lblFadeOut.Location = new Point(845, 82);
        lblFadeOut.Name = "lblFadeOut";
        lblFadeOut.Size = new Size(90, 21);
        lblFadeOut.TabIndex = 31;
        lblFadeOut.Text = "Fade out (s)";
        lblFadeOut.Visible = false;
        //
        // lblFadeIn
        //
        lblFadeIn.AutoSize = true;
        lblFadeIn.Location = new Point(657, 82);
        lblFadeIn.Name = "lblFadeIn";
        lblFadeIn.Size = new Size(80, 21);
        lblFadeIn.TabIndex = 30;
        lblFadeIn.Text = "Fade in (s)";
        lblFadeIn.Visible = false;
        //
        // txtFadeOutLength
        //
        txtFadeOutLength.Location = new Point(941, 79);
        txtFadeOutLength.Name = "txtFadeOutLength";
        txtFadeOutLength.Size = new Size(82, 29);
        txtFadeOutLength.TabIndex = 6;
        txtFadeOutLength.Text = "0";
        txtFadeOutLength.Visible = false;
        //
        // txtFadeInLength
        //
        txtFadeInLength.Location = new Point(743, 79);
        txtFadeInLength.Name = "txtFadeInLength";
        txtFadeInLength.Size = new Size(82, 29);
        txtFadeInLength.TabIndex = 5;
        txtFadeInLength.Text = "0";
        txtFadeInLength.Visible = false;
        //
        // lblInputEnd
        //
        lblInputEnd.AutoSize = true;
        lblInputEnd.Location = new Point(461, 82);
        lblInputEnd.Name = "lblInputEnd";
        lblInputEnd.Size = new Size(53, 21);
        lblInputEnd.TabIndex = 27;
        lblInputEnd.Text = "End at";
        lblInputEnd.Visible = false;
        //
        // lblInputStart
        //
        lblInputStart.AutoSize = true;
        lblInputStart.Location = new Point(279, 82);
        lblInputStart.Name = "lblInputStart";
        lblInputStart.Size = new Size(59, 21);
        lblInputStart.TabIndex = 26;
        lblInputStart.Text = "Start at";
        lblInputStart.Visible = false;
        //
        // txtInputEnd
        //
        txtInputEnd.Location = new Point(520, 79);
        txtInputEnd.Name = "txtInputEnd";
        txtInputEnd.Size = new Size(82, 29);
        txtInputEnd.TabIndex = 4;
        txtInputEnd.Visible = false;
        //
        // txtInputStart
        //
        txtInputStart.Location = new Point(344, 79);
        txtInputStart.Name = "txtInputStart";
        txtInputStart.Size = new Size(82, 29);
        txtInputStart.TabIndex = 3;
        txtInputStart.Visible = false;
        //
        // chkUseTheCompleteFile
        //
        chkUseTheCompleteFile.AutoSize = true;
        chkUseTheCompleteFile.Checked = true;
        chkUseTheCompleteFile.CheckState = CheckState.Checked;
        chkUseTheCompleteFile.Location = new Point(20, 81);
        chkUseTheCompleteFile.Name = "chkUseTheCompleteFile";
        chkUseTheCompleteFile.Size = new Size(180, 25);
        chkUseTheCompleteFile.TabIndex = 2;
        chkUseTheCompleteFile.Text = "Use the Complete File";
        chkUseTheCompleteFile.UseVisualStyleBackColor = true;
        //
        // groupBox2
        //
        groupBox2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        groupBox2.Controls.Add(txtOutputFile);
        groupBox2.Controls.Add(label3);
        groupBox2.Controls.Add(btnBrowseForOutputFile);
        groupBox2.Location = new Point(12, 509);
        groupBox2.Name = "groupBox2";
        groupBox2.Size = new Size(767, 103);
        groupBox2.TabIndex = 6;
        groupBox2.TabStop = false;
        groupBox2.Text = "Output";
        //
        // txtOutputFile
        //
        txtOutputFile.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        txtOutputFile.Location = new Point(22, 52);
        txtOutputFile.Name = "txtOutputFile";
        txtOutputFile.Size = new Size(645, 29);
        txtOutputFile.TabIndex = 0;
        //
        // label3
        //
        label3.AutoSize = true;
        label3.Font = new Font("Segoe UI", 12F);
        label3.Location = new Point(22, 28);
        label3.Name = "label3";
        label3.Size = new Size(97, 21);
        label3.TabIndex = 1;
        label3.Text = "Output File";
        //
        // btnBrowseForOutputFile
        //
        btnBrowseForOutputFile.Location = new Point(698, 52);
        btnBrowseForOutputFile.Name = "btnBrowseForOutputFile";
        btnBrowseForOutputFile.Size = new Size(37, 29);
        btnBrowseForOutputFile.TabIndex = 1;
        btnBrowseForOutputFile.Text = "...";
        btnBrowseForOutputFile.UseVisualStyleBackColor = true;
        //
        // btnSplit
        //
        btnSplit.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnSplit.Font = new Font("Segoe UI", 12F);
        btnSplit.Location = new Point(14, 635);
        btnSplit.Name = "btnSplit";
        btnSplit.Size = new Size(127, 37);
        btnSplit.TabIndex = 2;
        btnSplit.Text = "Split";
        btnSplit.UseVisualStyleBackColor = true;
        //
        // lblEstimatedRemaining
        //
        lblEstimatedRemaining.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblEstimatedRemaining.AutoSize = true;
        lblEstimatedRemaining.Font = new Font("Segoe UI", 10F);
        lblEstimatedRemaining.Location = new Point(12, 696);
        lblEstimatedRemaining.Name = "lblEstimatedRemaining";
        lblEstimatedRemaining.Size = new Size(186, 19);
        lblEstimatedRemaining.TabIndex = 15;
        lblEstimatedRemaining.Text = "Estimated remaining time: —";
        //
        // progressBar
        //
        progressBar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        progressBar.Location = new Point(12, 720);
        progressBar.Name = "progressBar";
        progressBar.Size = new Size(1042, 23);
        progressBar.TabIndex = 16;
        //
        // btnCancel
        //
        btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnCancel.Enabled = false;
        btnCancel.Font = new Font("Segoe UI", 12F);
        btnCancel.Location = new Point(160, 635);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(127, 37);
        btnCancel.TabIndex = 17;
        btnCancel.Text = "Cancel";
        btnCancel.UseVisualStyleBackColor = true;
        //
        // menuStrip
        //
        menuStrip.Items.AddRange(new ToolStripItem[] { menuSetup, helpToolStripMenuItem });
        menuStrip.Location = new Point(0, 0);
        menuStrip.Name = "menuStrip";
        menuStrip.Size = new Size(1066, 24);
        menuStrip.TabIndex = 18;
        //
        // menuSetup
        //
        menuSetup.DropDownItems.AddRange(new ToolStripItem[] { menuCreateShortcut });
        menuSetup.Name = "menuSetup";
        menuSetup.Size = new Size(49, 20);
        menuSetup.Text = "Setup";
        //
        // menuCreateShortcut
        //
        menuCreateShortcut.Name = "menuCreateShortcut";
        menuCreateShortcut.Size = new Size(165, 22);
        menuCreateShortcut.Text = "Create Shortcut...";
        menuCreateShortcut.Click += menuCreateShortcut_Click;
        //
        // helpToolStripMenuItem
        //
        helpToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { aboutToolStripMenuItem });
        helpToolStripMenuItem.Name = "helpToolStripMenuItem";
        helpToolStripMenuItem.Size = new Size(44, 20);
        helpToolStripMenuItem.Text = "Help";
        //
        // aboutToolStripMenuItem
        //
        aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
        aboutToolStripMenuItem.Size = new Size(116, 22);
        aboutToolStripMenuItem.Text = "About...";
        aboutToolStripMenuItem.Click += aboutToolStripMenuItem_Click;
        //
        // btnOpenLogFile
        //
        btnOpenLogFile.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnOpenLogFile.Enabled = false;
        btnOpenLogFile.Font = new Font("Segoe UI", 12F);
        btnOpenLogFile.Location = new Point(363, 761);
        btnOpenLogFile.Name = "btnOpenLogFile";
        btnOpenLogFile.Size = new Size(153, 36);
        btnOpenLogFile.TabIndex = 21;
        btnOpenLogFile.Text = "Open Log File";
        btnOpenLogFile.UseVisualStyleBackColor = true;
        //
        // btnOpenFolder
        //
        btnOpenFolder.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnOpenFolder.Enabled = false;
        btnOpenFolder.Font = new Font("Segoe UI", 12F);
        btnOpenFolder.Location = new Point(187, 761);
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
        btnOpenFile.Location = new Point(12, 761);
        btnOpenFile.Name = "btnOpenFile";
        btnOpenFile.Size = new Size(153, 36);
        btnOpenFile.TabIndex = 19;
        btnOpenFile.Text = "Open File";
        btnOpenFile.UseVisualStyleBackColor = true;
        //
        // Form1
        //
        AcceptButton = btnSplit;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1066, 809);
        Controls.Add(btnOpenLogFile);
        Controls.Add(btnOpenFolder);
        Controls.Add(btnOpenFile);
        Controls.Add(btnCancel);
        Controls.Add(progressBar);
        Controls.Add(lblEstimatedRemaining);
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
    private Label lblEstimatedRemaining;
    private TextProgressBar progressBar;
    private Button btnCancel;
    private MenuStrip menuStrip;
    private ToolStripMenuItem menuSetup;
    private ToolStripMenuItem menuCreateShortcut;
    private ToolStripMenuItem helpToolStripMenuItem;
    private ToolStripMenuItem aboutToolStripMenuItem;
    private Button btnOpenLogFile;
    private Button btnOpenFolder;
    private Button btnOpenFile;
    private CheckBox chkUseTheCompleteFile;
    private Label lblInputEnd;
    private Label lblInputStart;
    private TextBox txtInputEnd;
    private TextBox txtInputStart;
    private Label lblFadeOut;
    private Label lblFadeIn;
    private TextBox txtFadeOutLength;
    private TextBox txtFadeInLength;
}
