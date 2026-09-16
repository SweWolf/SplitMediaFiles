namespace SplitMediaFiles;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();

        try
        {
            string iconPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "SplitMediaFiles.ico");
            if (File.Exists(iconPath))
                Icon = new Icon(iconPath);
        }
        catch { }
    }

    private void menuCreateShortcut_Click(object? sender, EventArgs e)
    {
        using var form = new CreateShortcutForm(Application.ExecutablePath);
        form.ShowDialog(this);
    }

    private void aboutToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        using var form = new AboutForm();
        form.ShowDialog(this);
    }
}
