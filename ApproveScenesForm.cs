namespace SplitMediaFiles;

/// <summary>
/// Shown before splitting when "Approve Timestamps Before Splitting" is checked alongside Scene
/// Detect - lets the user review, edit, add, or delete the detected scene start/end times before
/// any output file is actually written. <see cref="Scenes"/> is only meaningful after this dialog
/// returns <see cref="DialogResult.OK"/>, and is already validated (Start &lt; End on every row)
/// and sorted chronologically by Start.
/// </summary>
public partial class ApproveScenesForm : Form
{
    public List<(TimeSpan Start, TimeSpan End)> Scenes { get; private set; } = [];

    public ApproveScenesForm(List<(TimeSpan Start, TimeSpan End)> scenes)
    {
        InitializeComponent();

        // Same icon as the main window, rather than the generic default - same load pattern as Form1's own.
        try
        {
            string iconPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "SplitMediaFiles.ico");
            if (File.Exists(iconPath))
                Icon = new Icon(iconPath);
        }
        catch { }

        foreach (var s in scenes)
            dgv.Rows.Add(Form1.FormatSceneDetectTimecode(s.Start), Form1.FormatSceneDetectTimecode(s.End));
    }

    /// <summary>New row appended right after the current last one, so it slots in at the end
    /// already roughly in order - the user can still retype either time afterward.</summary>
    private void BtnAddRow_Click(object sender, EventArgs e)
    {
        TimeSpan start = TimeSpan.Zero;
        if (dgv.Rows.Count > 0 && Form1.TryParseDuration(dgv.Rows[^1].Cells[1].Value?.ToString(), out var lastEnd))
            start = lastEnd;

        int newIndex = dgv.Rows.Add(Form1.FormatSceneDetectTimecode(start), Form1.FormatSceneDetectTimecode(start + TimeSpan.FromSeconds(5)));
        dgv.CurrentCell = dgv.Rows[newIndex].Cells[0];
    }

    private void BtnDeleteRow_Click(object sender, EventArgs e)
    {
        foreach (DataGridViewRow row in dgv.SelectedRows)
            dgv.Rows.Remove(row);
    }

    /// <summary>
    /// Merges the selected row(s) into the row just above the selection: that previous row's End
    /// time becomes the End time of the last selected row, and every selected row (plus any
    /// unselected ones in between, if the selection isn't contiguous) is removed. Selecting just
    /// one row merges it alone into its predecessor; selecting several merges the whole run into
    /// one scene spanning from the previous row's own Start to the last selected row's End.
    /// </summary>
    private void BtnMergeWithPrevious_Click(object sender, EventArgs e)
    {
        if (dgv.SelectedRows.Count == 0) return;

        int minIndex = dgv.SelectedRows.Cast<DataGridViewRow>().Min(r => r.Index);
        int maxIndex = dgv.SelectedRows.Cast<DataGridViewRow>().Max(r => r.Index);

        if (minIndex == 0)
        {
            MessageBox.Show("The first row has no previous row to merge into.", "Split Media Files", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var previousRow = dgv.Rows[minIndex - 1];
        previousRow.Cells[1].Value = dgv.Rows[maxIndex].Cells[1].Value;

        for (int i = maxIndex; i >= minIndex; i--)
            dgv.Rows.RemoveAt(i);

        dgv.CurrentCell = previousRow.Cells[0];
    }

    private void BtnOK_Click(object sender, EventArgs e)
    {
        var result = new List<(TimeSpan Start, TimeSpan End)>();
        foreach (DataGridViewRow row in dgv.Rows)
        {
            if (!Form1.TryParseDuration(row.Cells[0].Value?.ToString(), out var start))
            {
                MessageBox.Show($"Row {row.Index + 1}: the Start time isn't valid.", "Split Media Files", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dgv.CurrentCell = row.Cells[0];
                return;
            }
            if (!Form1.TryParseDuration(row.Cells[1].Value?.ToString(), out var end))
            {
                MessageBox.Show($"Row {row.Index + 1}: the End time isn't valid.", "Split Media Files", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dgv.CurrentCell = row.Cells[1];
                return;
            }
            if (end <= start)
            {
                MessageBox.Show($"Row {row.Index + 1}: the End time must be after the Start time.", "Split Media Files", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dgv.CurrentCell = row.Cells[1];
                return;
            }
            result.Add((start, end));
        }

        if (result.Count == 0)
        {
            MessageBox.Show("At least one scene is required.", "Split Media Files", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Rows don't have to be re-typed in order - they're re-sorted here rather than rejected.
        result.Sort((a, b) => a.Start.CompareTo(b.Start));
        Scenes = result;
        DialogResult = DialogResult.OK;
        Close();
    }

    private void BtnCancel_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.Escape) { Close(); return true; }
        return base.ProcessCmdKey(ref msg, keyData);
    }
}
