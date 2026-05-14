using Microsoft.Win32;
using MovieManager.Helpers;
using MovieManager.ViewModels.Base;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace MovieManager.ViewModels
{
    public class UploadMovieViewModel : ViewModelBase
    {
        private string _movieTitle;
        public string MovieTitle
        {
            get => _movieTitle;
            set
            {
                _movieTitle = value;
                OnPropertyChanged(nameof(MovieTitle));
            }
        }

        private string _year = DateTime.Now.Year.ToString();
        public string Year
        {
            get => _year;
            set
            {
                _year = value;
                OnPropertyChanged(nameof(Year));
            }
        }

        private string _genre;
        public string Genre
        {
            get => _genre;
            set
            {
                _genre = value;
                OnPropertyChanged(nameof(Genre));
            }
        }

        private string _rating;
        public string Rating
        {
            get => _rating;
            set
            {
                _rating = value;
                OnPropertyChanged(nameof(Rating));
            }
        }

        private string _description;
        public string Description
        {
            get => _description;
            set
            {
                _description = value;
                OnPropertyChanged(nameof(Description));
            }
        }

        private string _trailerUrl;
        public string TrailerUrl
        {
            get => _trailerUrl;
            set
            {
                _trailerUrl = value;
                OnPropertyChanged(nameof(TrailerUrl));
            }
        }

        private string _selectedFilePath;
        public string SelectedFilePath
        {
            get => _selectedFilePath;
            set
            {
                _selectedFilePath = value;
                OnPropertyChanged(nameof(SelectedFilePath));
            }
        }

        private string _subtitleFilePath;
        public string SubtitleFilePath
        {
            get => _subtitleFilePath;
            set
            {
                _subtitleFilePath = value;
                OnPropertyChanged(nameof(SubtitleFilePath));
            }
        }

        
        private BitmapImage _posterImage;
        public BitmapImage PosterImage
        {
            get => _posterImage;
            set
            {
                _posterImage = value;
                OnPropertyChanged(nameof(PosterImage));
            }
        }

        private string _posterPath;
        public string PosterPath
        {
            get => _posterPath;
            set
            {
                _posterPath = value;
                OnPropertyChanged(nameof(PosterPath));
            }
        }


        private double _uploadProgress;
        public double UploadProgress
        {
            get => _uploadProgress;
            set
            {
                _uploadProgress = value;
                OnPropertyChanged(nameof(UploadProgress));
            }
        }

        private bool _isUploading;
        public bool IsUploading
        {
            get => _isUploading;
            set
            {
                _isUploading = value;
                OnPropertyChanged(nameof(IsUploading));
            }
        }

        public ICommand BrowseMovieCommand { get; }
        public ICommand BrowseSubtitleCommand { get; }
        public ICommand UploadPosterCommand { get; }
        public ICommand PublishMovieCommand { get; }
        public ICommand SaveDraftCommand { get; }

        public UploadMovieViewModel()
        {
            BrowseMovieCommand = new RelayCommand(BrowseMovie);
            BrowseSubtitleCommand = new RelayCommand(BrowseSubtitle);
            UploadPosterCommand = new RelayCommand(UploadPoster);
            PublishMovieCommand = new RelayCommand(async (param) => await PublishMovieAsync());
            SaveDraftCommand = new RelayCommand(SaveDraft);
        }

        private void BrowseMovie(object param)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Select Movie",
                Filter = "Video Files|*.mp4;*.mkv;*.avi;*.mov;*.wmv",
                Multiselect = false
            };

            bool? result = dialog.ShowDialog();

            if (result == true)
            {
                if (!IsValidVideoFile(dialog.FileName))
                {
                    MessageBox.Show("Invalid video file.");
                    return;
                }

                SelectedFilePath = dialog.FileName;

                if (string.IsNullOrWhiteSpace(MovieTitle))
                {
                    MovieTitle = Path.GetFileNameWithoutExtension(dialog.FileName);
                }
            }
        }

        private void BrowseSubtitle(object param)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Select Subtitle",
                Filter = "Subtitle Files|*.srt;*.vtt;*.sub"
            };

            bool? result = dialog.ShowDialog();

            if (result == true)
            {
                SubtitleFilePath = dialog.FileName;
            }
        }

        private void UploadPoster(object param)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Select Poster",
                Filter = "Image Files|*.png;*.jpg;*.jpeg"
            };

            bool? result = dialog.ShowDialog();

            if (result == true)
            {
                PosterPath = dialog.FileName;

                PosterImage = new BitmapImage(new Uri(dialog.FileName));
            }
        }

        private async Task PublishMovieAsync()
        {
            if (!ValidateMovie())
            {
                return;
            }

            IsUploading = true;
            UploadProgress = 0;

            // Fake upload simulation
            for (int i = 0; i <= 100; i++)
            {
                UploadProgress = i;
                await Task.Delay(30);
            }

            IsUploading = false;

            MessageBox.Show("Movie uploaded successfully!");
        }

        private void SaveDraft(object param)
        {
            MessageBox.Show("Draft saved.");
        }

        private bool ValidateMovie()
        {
            if (string.IsNullOrWhiteSpace(MovieTitle))
            {
                MessageBox.Show("Movie title is required.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(SelectedFilePath))
            {
                MessageBox.Show("Please select a movie file.");
                return false;
            }

            return true;
        }

        private bool IsValidVideoFile(string path)
        {
            string[] allowedExtensions =
            {
                ".mp4",
                ".mkv",
                ".avi",
                ".mov",
                ".wmv"
            };

            string extension = Path.GetExtension(path).ToLower();

            return allowedExtensions.Contains(extension);
        }

        internal void OnMovieDropped(string v)
        {
            throw new NotImplementedException();
        }
    }
}