using System;
using System.Windows;
using System.Windows.Media.Animation;

namespace Solitario2026
{
    public partial class SplashScreen : Window
    {
        private const int DisplayDurationMs = 3000;

        private System.Windows.Threading.DispatcherTimer? _timer;

        public SplashScreen()
        {
            InitializeComponent();
            Loaded += SplashScreen_Loaded;
        }

        private void SplashScreen_Loaded(object sender, RoutedEventArgs e)
        {
            var fadeIn = (Storyboard)FindResource("FadeInStoryboard");
            fadeIn.Begin();

            _timer = new System.Windows.Threading.DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(DisplayDurationMs)
            };
            _timer.Tick += (s, args) =>
            {
                _timer.Stop();
                var fadeOut = (Storyboard)FindResource("FadeOutStoryboard");
                fadeOut.Begin();
            };
            _timer.Start();
        }

        private void FadeOut_Completed(object sender, EventArgs e)
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}
