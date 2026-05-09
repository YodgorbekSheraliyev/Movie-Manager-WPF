using MovieManager.ViewModels;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace MovieManager.Views
{
    public partial class VideoPlayerView : UserControl
    {
        private VideoPlayerViewModel VM => (VideoPlayerViewModel)DataContext;

        private DispatcherTimer _timer;
        private bool _isDraggingSlider;

        public VideoPlayerView()
        {
            InitializeComponent();

            Loaded += VideoPlayerView_Loaded;
            KeyDown += UserControl_KeyDown;
        }

        private void VideoPlayerView_Loaded(object sender, RoutedEventArgs e)
        {
            if (VM == null) return;

            // ===== MVVM EVENT BRIDGE =====
            VM.PlayRequested += () => MediaPlayer.Play();
            VM.PauseRequested += () => MediaPlayer.Pause();
            VM.StopRequested += () => MediaPlayer.Stop();
            MediaPlayer.Focus();
            VM.SeekRequested += seconds =>
            {
                MediaPlayer.Position += TimeSpan.FromSeconds(seconds);
            };

            // ===== MEDIA OPENED =====
            MediaPlayer.MediaOpened += (_, __) =>
            {
                if (MediaPlayer.NaturalDuration.HasTimeSpan)
                {
                    ProgressSlider.Maximum =
                        MediaPlayer.NaturalDuration.TimeSpan.TotalSeconds;
                }
            };

            // ===== TIMER FOR SEEK BAR =====
            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(1)
            };

            _timer.Tick += (_, __) =>
            {
                if (!_isDraggingSlider &&
                    MediaPlayer.NaturalDuration.HasTimeSpan)
                {
                    ProgressSlider.Value =
                        MediaPlayer.Position.TotalSeconds;
                }
            };

            _timer.Start();
        }

        // ===============================
        // KEYBOARD CONTROLS
        // ===============================
        private void UserControl_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
            {
                if (VM.IsPlaying)
                    VM.PauseCommand.Execute(null);
                else
                    VM.PlayCommand.Execute(null);
            }
        }

        // ===============================
        // SEEK BAR CONTROL
        // ===============================
        private void ProgressSlider_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            _isDraggingSlider = true;
        }

        private void ProgressSlider_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            _isDraggingSlider = false;

            MediaPlayer.Position =
                TimeSpan.FromSeconds(ProgressSlider.Value);
        }

        // ===============================
        // FULLSCREEN
        // ===============================
        private bool _isFullscreen;

        private void Fullscreen_Click(object sender, RoutedEventArgs e)
        {
            Window window = Window.GetWindow(this);
            if (window == null) return;

            if (!_isFullscreen)
            {
                window.WindowStyle = WindowStyle.None;
                window.WindowState = WindowState.Maximized;
            }
            else
            {
                window.WindowStyle = WindowStyle.SingleBorderWindow;
                window.WindowState = WindowState.Normal;
            }

            _isFullscreen = !_isFullscreen;
        }
    }
}