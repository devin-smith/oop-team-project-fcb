namespace FountainCityBakery.Branches.Cottongin.Services;

/// <summary>
/// Small helpers so lists look right on any screen scaling (100%, 125%, 150%...).
/// WinForms scales controls automatically but not list row heights or column widths, which made
/// text overlap and column titles get cut off.
/// </summary>
public static class UiScale
{
    /// <summary>
    /// True while Visual Studio's Designer is loading a form. Startup code that needs the running app's data
    /// (accounts, menu, orders) must be skipped then, or the Designer cannot open the form.
    /// </summary>
    public static bool IsDesigning =>
        System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime
        || System.Diagnostics.Process.GetCurrentProcess().ProcessName.Contains("DesignToolsServer", StringComparison.OrdinalIgnoreCase)
        || System.Diagnostics.Process.GetCurrentProcess().ProcessName.Equals("devenv", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// When the test clock is on, adds the pretend date and time to the window title so it is always visible
    /// (for example "Olive Branch Bakes - Place an Order   [TEST CLOCK: Tue Oct 27 10:00 AM]").
    /// </summary>
    public static void ShowTestClock(Form form)
    {
        const string marker = "   [TEST CLOCK";
        int at = form.Text.IndexOf(marker, StringComparison.Ordinal);
        string baseTitle = at >= 0 ? form.Text[..at] : form.Text;

        form.Text = AppServices.IsTestClock
            ? $"{baseTitle}{marker}: {AppServices.Clock.Now:ddd MMM d h:mm tt}]"
            : baseTitle;
    }

    /// <summary>Converts a design size (at 100% scaling) to real pixels for this control's screen.</summary>
    public static int Px(Control control, int designPixels) =>
        (int)Math.Round(designPixels * control.DeviceDpi / 96.0);

    /// <summary>Makes every row of an owner-drawn list box tall enough to read and tap.</summary>
    public static void SetRowHeight(ListBox list, int designPixels = 40) =>
        list.ItemHeight = Px(list, designPixels);

    /// <summary>
    /// Sizes a list's columns as shares of its width (for example 5, 1, 2 gives the first column half the space)
    /// now and again whenever the list is resized.
    /// </summary>
    public static void FitColumns(ListView list, params int[] shares)
    {
        void Apply()
        {
            int total = shares.Sum();
            int usable = list.ClientSize.Width - SystemInformation.VerticalScrollBarWidth;
            if (usable <= 0 || list.Columns.Count != shares.Length) return;

            for (int i = 0; i < shares.Length; i++)
                list.Columns[i].Width = usable * shares[i] / total;
        }

        list.Resize += (_, _) => Apply();
        list.HandleCreated += (_, _) => Apply();
        Apply();
    }
}
