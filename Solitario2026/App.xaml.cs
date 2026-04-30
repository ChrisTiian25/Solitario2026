using System.Windows;

namespace Solitario2026
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            var splash = new SplashScreen();
            splash.Show();
        }
    }
}