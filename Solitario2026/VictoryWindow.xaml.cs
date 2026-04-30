using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using Solitario2026.ViewModels;

namespace Solitario2026
{
    public partial class VictoryWindow : Window
    {
        private readonly MainViewModel _viewModel;
        private readonly Random _random = new Random();
        private System.Windows.Threading.DispatcherTimer? _confettiTimer;

        private static readonly Color[] ConfettiColors =
        {
            Color.FromRgb(0xE8, 0x19, 0x2C),
            Color.FromRgb(0xFF, 0xD7, 0x00),
            Color.FromRgb(0xFF, 0xFF, 0xFF),
            Color.FromRgb(0x00, 0xAA, 0xFF),
            Color.FromRgb(0xFF, 0x88, 0x00),
            Color.FromRgb(0xCC, 0x00, 0xFF),
        };

        public VictoryWindow(MainViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            NewGameButton.Click += NewGameButton_Click;
            Loaded += VictoryWindow_Loaded;
            TimeLabel.Text = FormatVictoryTime(viewModel.ElapsedTime);
        }

        private void VictoryWindow_Loaded(object sender, RoutedEventArgs e)
        {
            var fadeIn = (Storyboard)FindResource("FadeInStoryboard");
            fadeIn.Begin();

            for (int i = 0; i < 60; i++)
                SpawnConfetto(startImmediately: true);

            _confettiTimer = new System.Windows.Threading.DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(120)
            };
            _confettiTimer.Tick += (s, args) =>
            {
                for (int i = 0; i < 4; i++)
                    SpawnConfetto(startImmediately: false);
            };
            _confettiTimer.Start();

            var stopTimer = new System.Windows.Threading.DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(7500)
            };
            stopTimer.Tick += (s, args) =>
            {
                stopTimer.Stop();
                _confettiTimer?.Stop();
            };
            stopTimer.Start();
        }

        private void SpawnConfetto(bool startImmediately)
        {
            double canvasW = ConfettiCanvas.Width;
            double canvasH = ConfettiCanvas.Height;

            FrameworkElement confetto;
            if (_random.NextDouble() > 0.4)
            {
                confetto = new Rectangle
                {
                    Width = _random.Next(6, 14),
                    Height = _random.Next(4, 9),
                    Fill = new SolidColorBrush(ConfettiColors[_random.Next(ConfettiColors.Length)]),
                    RenderTransformOrigin = new Point(0.5, 0.5),
                    RenderTransform = new RotateTransform(_random.NextDouble() * 360)
                };
            }
            else
            {
                double size = _random.Next(6, 12);
                confetto = new Ellipse
                {
                    Width = size,
                    Height = size,
                    Fill = new SolidColorBrush(ConfettiColors[_random.Next(ConfettiColors.Length)])
                };
            }

            double startX = _random.NextDouble() * canvasW;
            double startY = startImmediately ? _random.NextDouble() * canvasH : -15;

            Canvas.SetLeft(confetto, startX);
            Canvas.SetTop(confetto, startY);
            ConfettiCanvas.Children.Add(confetto);

            double duration = 2.5 + _random.NextDouble() * 2.5;

            var fallAnim = new DoubleAnimation
            {
                From = startY,
                To = canvasH + 20,
                Duration = TimeSpan.FromSeconds(duration),
                EasingFunction = new SineEase { EasingMode = EasingMode.EaseIn }
            };
            fallAnim.Completed += (s, e) => ConfettiCanvas.Children.Remove(confetto);

            var swayAnim = new DoubleAnimation
            {
                From = startX,
                To = startX + (_random.NextDouble() - 0.5) * 120,
                Duration = TimeSpan.FromSeconds(duration),
                EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut }
            };

            var rotAnim = new DoubleAnimation
            {
                From = _random.NextDouble() * 360,
                To = _random.NextDouble() * 360 + 360,
                Duration = TimeSpan.FromSeconds(duration)
            };

            confetto.BeginAnimation(Canvas.TopProperty, fallAnim);
            confetto.BeginAnimation(Canvas.LeftProperty, swayAnim);
            if (confetto.RenderTransform is RotateTransform rt)
                rt.BeginAnimation(RotateTransform.AngleProperty, rotAnim);
        }

        private void NewGameButton_Click(object sender, RoutedEventArgs e)
        {
            _confettiTimer?.Stop();
            _viewModel.StartNewGame();
            this.Close();
        }
        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown(); // Chiude completamente l'applicazione
        }

        private static string FormatVictoryTime(string elapsed)
        {
            // elapsed è in formato "MM:SS"
            var parts = elapsed.Split(':');
            if (parts.Length != 2) return "";
            int minutes = int.Parse(parts[0]);
            int seconds = int.Parse(parts[1]);

            if (minutes == 0)
                return $"in {seconds} second{(seconds == 1 ? "o" : "i")}";
            if (seconds == 0)
                return $"in {minutes} minut{(minutes == 1 ? "o" : "i")}";
            return $"in {minutes} minut{(minutes == 1 ? "o" : "i")} e {seconds} second{(seconds == 1 ? "o" : "i")}";
        }
    }
}
