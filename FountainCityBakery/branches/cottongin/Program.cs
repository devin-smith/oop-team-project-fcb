using FountainCityBakery.Forms;
using FountainCityBakery.Services;

namespace FountainCityBakery;

internal static class Program
{
    /// <summary>
    /// Application entry point. Loads settings and data and creates the services once, then opens
    /// the Welcome form; every other form is reached from there (see NavigationDiagram.png).
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        AppServices.Initialize();
        Application.Run(new WelcomeForm());
    }
}
