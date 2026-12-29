namespace GarageBook.App.Helpers;

public static class Theme
{
    public static readonly Color Accent = Color.FromArgb(14, 124, 134);
    public static readonly Color Navigation = Color.FromArgb(31, 42, 51);
    public static readonly Color Text = Color.FromArgb(31, 42, 51);
    public static readonly Color MutedText = Color.FromArgb(91, 104, 115);
    public static readonly Color Line = Color.FromArgb(214, 221, 226);
    public static readonly Color Warning = Color.FromArgb(184, 50, 39);

    /// <summary>Turns a colored button gray while it is disabled, so its text stays readable.</summary>
    public static void SetUpPrimaryButton(Button button)
    {
        button.EnabledChanged += (_, _) => button.BackColor = button.Enabled ? Accent : Line;
    }
}
