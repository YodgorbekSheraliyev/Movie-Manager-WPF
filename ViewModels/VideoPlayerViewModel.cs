using MovieManager.Helpers;
using MovieManager.Models;
using MovieManager.ViewModels.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace MovieManager.ViewModels
{
    public class VideoPlayerViewModel : ViewModelBase
    {
        private Movie _movie;
        public Movie Movie
        {
            get => _movie;
            set
            {
                _movie = value;
                OnPropertyChanged(nameof(Movie));
                OnPropertyChanged(nameof(VideoUri));
            }
        }
        private bool _isPlaying;
        public bool IsPlaying
        {
            get => _isPlaying;
            set
            {
                _isPlaying = value;
                OnPropertyChanged(nameof(IsPlaying));
            }
        }
        public Uri VideoUri => new Uri(Movie.VideoSource, UriKind.RelativeOrAbsolute);
        public ICommand PlayCommand { get; }
        public ICommand PauseCommand { get; }
        public ICommand StopCommand { get; }
        public ICommand ForwardCommand { get; }
        public ICommand BackwardCommand { get; }

        public VideoPlayerViewModel(Movie movie)
        {
            Movie = movie;

            PlayCommand = new RelayCommand(param => Play());
            PauseCommand = new RelayCommand(param => Pause());
            StopCommand = new RelayCommand(param => Stop());
            ForwardCommand = new RelayCommand(param => Seek(5));
            BackwardCommand = new RelayCommand(param => Seek(-5));
        }

        public event Action? PlayRequested;
        public event Action? PauseRequested;
        public event Action? StopRequested;
        public event Action<int>? SeekRequested;

        private void Play()
        {
            IsPlaying = true;
            PlayRequested?.Invoke();
            // Implemented via service or event to MediaElement in the View
        }

        private void Pause()
        {
            IsPlaying = false;
            PauseRequested?.Invoke();
        }
        private void Stop()
        {
            IsPlaying = false;
            StopRequested?.Invoke();
        }

        private void Seek(int duration)
        {
            IsPlaying = true;
            SeekRequested?.Invoke(duration);
        }
    }
}
