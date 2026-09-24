namespace SplitMediaFiles;

partial class ApproveScenesForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblHint = new Label();
        dgv = new DataGridView();
        colStart = new DataGridViewTextBoxColumn();
        colEnd = new DataGridViewTextBoxColumn();
        btnAddRow = new Button();
        btnDeleteRow = new Button();
        btnMergeWithPrevious = new Button();
        btnOK = new Button();
        btnCancel = new Button();
        ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
        SuspendLayout();

        // lblHint
        lblHint.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblHint.Location = new Point(12, 9);
        lblHint.Name = "lblHint";
        lblHint.Size = new Size(596, 40);
        lblHint.TabIndex = 0;
        lblHint.Text = "Review the detected scene timestamps below. You can edit, add, or delete rows, then click OK to continue.";

        // dgv
        dgv.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgv.AllowUserToAddRows = false;
        dgv.AllowUserToDeleteRows = false;
        dgv.AllowUserToResizeRows = false;
        dgv.RowHeadersWidth = 40;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.MultiSelect = true;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.Columns.AddRange(new DataGridViewColumn[] { colStart, colEnd });
        dgv.Location = new Point(12, 54);
        dgv.Name = "dgv";
        dgv.Size = new Size(596, 290);
        dgv.TabIndex = 1;

        // colStart
        colStart.HeaderText = "Start";
        colStart.Name = "colStart";

        // colEnd
        colEnd.HeaderText = "End";
        colEnd.Name = "colEnd";

        // btnAddRow
        btnAddRow.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnAddRow.Location = new Point(12, 354);
        btnAddRow.Name = "btnAddRow";
        btnAddRow.Size = new Size(90, 29);
        btnAddRow.TabIndex = 2;
        btnAddRow.Text = "Add Row";
        btnAddRow.UseVisualStyleBackColor = true;
        btnAddRow.Click += BtnAddRow_Click;

        // btnDeleteRow
        btnDeleteRow.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnDeleteRow.Location = new Point(108, 354);
        btnDeleteRow.Name = "btnDeleteRow";
        btnDeleteRow.Size = new Size(100, 29);
        btnDeleteRow.TabIndex = 3;
        btnDeleteRow.Text = "Delete Row";
        btnDeleteRow.UseVisualStyleBackColor = true;
        btnDeleteRow.Click += BtnDeleteRow_Click;

        // btnMergeWithPrevious
        btnMergeWithPrevious.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnMergeWithPrevious.Location = new Point(214, 354);
        btnMergeWithPrevious.Name = "btnMergeWithPrevious";
        btnMergeWithPrevious.Size = new Size(170, 29);
        btnMergeWithPrevious.TabIndex = 4;
        btnMergeWithPrevious.Text = "Merge with Previous Row";
        btnMergeWithPrevious.UseVisualStyleBackColor = true;
        btnMergeWithPrevious.Click += BtnMergeWithPrevious_Click;

        // btnOK
        btnOK.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnOK.Location = new Point(442, 354);
        btnOK.Name = "btnOK";
        btnOK.Size = new Size(80, 29);
        btnOK.TabIndex = 5;
        btnOK.Text = "OK";
        btnOK.UseVisualStyleBackColor = true;
        btnOK.Click += BtnOK_Click;

        // btnCancel
        btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnCancel.Location = new Point(528, 354);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(80, 29);
        btnCancel.TabIndex = 6;
        btnCancel.Text = "Cancel";
        btnCancel.UseVisualStyleBackColor = true;
        btnCancel.Click += BtnCancel_Click;

        // ApproveScenesForm
        AcceptButton = btnOK;
        CancelButton = btnCancel;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(620, 420);
        MinimumSize = new Size(560, 300);
        Controls.Add(lblHint);
        Controls.Add(dgv);
        Controls.Add(btnAddRow);
        Controls.Add(btnDeleteRow);
        Controls.Add(btnMergeWithPrevious);
        Controls.Add(btnOK);
        Controls.Add(btnCancel);
        Name = "ApproveScenesForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Approve Scene Timestamps";
        ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
        ResumeLayout(false);
    }

    private Label lblHint;
    private DataGridView dgv;
    private DataGridViewTextBoxColumn colStart;
    private DataGridViewTextBoxColumn colEnd;
    private Button btnAddRow;
    private Button btnDeleteRow;
    private Button btnMergeWithPrevious;
    private Button btnOK;
    private Button btnCancel;
}
