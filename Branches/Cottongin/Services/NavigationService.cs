using FountainCityBakery.Branches.Cottongin.Forms;

namespace FountainCityBakery.Branches.Cottongin.Services;

/// <summary>
/// Moves between forms. The current form is hidden while the next one is open, and is shown again
/// automatically when the next form closes, so "Back" always works.
/// </summary>
public static class NavigationService
{
    public static void Open(Form current, Form next)
    {
        next.StartPosition = FormStartPosition.CenterScreen;
        next.FormClosed += (_, _) =>
        {
            // The earlier form may already be closed (see ReturnToWelcome), so only show it if it still exists.
            if (!current.IsDisposed)
                current.Show();
        };
        next.Show();
        current.Hide();
        next.Activate();
        next.BringToFront();
    }

    /// <summary>Closes every open form except the Welcome form, then shows the Welcome form.</summary>
    public static void ReturnToWelcome()
    {
        var open = Application.OpenForms.Cast<Form>().ToList();

        // Close the most recently opened forms first.
        foreach (var form in open.Where(f => f is not WelcomeForm).Reverse())
            form.Close();

        open.OfType<WelcomeForm>().FirstOrDefault()?.Show();
    }
}
