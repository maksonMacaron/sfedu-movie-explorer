using MovieExplorer.Api;
using MovieExplorer.Models;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;

namespace MovieExplorer.Forms
{
    public partial class MovieDetailsWindow : Window, INotifyPropertyChanged
    {
        private OmdbApiClient _api;
        private string _imdbId;

        private bool _isLoading;
        private string _errorMessage;
        private OmdbDetailsResponse _details;

        public event PropertyChangedEventHandler PropertyChanged;

        public MovieDetailsWindow(string imdbId)
        {
            InitializeComponent();

            _api = new OmdbApiClient();
            _imdbId = imdbId;

            DataContext = this;

            this.Loaded += MovieDetailsWindow_Loaded;
        }

        private async void MovieDetailsWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadDetails();
        }

        public bool IsLoading
        {
            get { return _isLoading; }
            private set
            {
                _isLoading = value;
                OnPropertyChanged();
                OnPropertyChanged("LoadingVisibility");
            }
        }

        public Visibility LoadingVisibility
        {
            get { return IsLoading ? Visibility.Visible : Visibility.Collapsed; }
        }

        public string ErrorMessage
        {
            get { return _errorMessage; }
            private set
            {
                _errorMessage = value;
                OnPropertyChanged();
            }
        }

        public string TitleText
        {
            get { return _details != null ? _details.Title : ""; }
        }

        public string MetaText
        {
            get
            {
                if (_details == null) return "";

                return _details.Year + " • " + _details.Type + " • " + _details.Runtime
                       + "\n" + _details.Genre
                       + "\nIMDb: " + _details.ImdbRating + " (" + _details.ImdbVotes + ")";
            }
        }

        public string PeopleText
        {
            get
            {
                if (_details == null) return "";

                return "Director: " + _details.Director
                       + "\nActors: " + _details.Actors
                       + "\nCountry: " + _details.Country + " • Language: " + _details.Language;
            }
        }

        public string PlotText
        {
            get { return _details != null ? _details.Plot : ""; }
        }

        public string PosterUrl
        {
            get { return _details != null ? _details.Poster : ""; }
        }

        private async Task LoadDetails()
        {
            ErrorMessage = "";
            IsLoading = true;

            try
            {
                var resp = await _api.GetDetailsAsync(_imdbId);

                if (resp == null || resp.Response != "True")
                {
                    _details = null;

                    if (resp != null && !string.IsNullOrWhiteSpace(resp.Error))
                        ErrorMessage = resp.Error;
                    else
                        ErrorMessage = "Failed to load details.";

                    UpdateUi();
                    return;
                }

                _details = resp;

                if (!string.IsNullOrWhiteSpace(resp.Title))
                    this.Title = resp.Title;
                else
                    this.Title = "Movie details";

                UpdateUi();
            }
            catch (Exception ex)
            {
                _details = null;
                ErrorMessage = ex.Message;
                UpdateUi();
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void UpdateUi()
        {
            OnPropertyChanged("TitleText");
            OnPropertyChanged("MetaText");
            OnPropertyChanged("PeopleText");
            OnPropertyChanged("PlotText");
            OnPropertyChanged("PosterUrl");
        }

        private void OnPropertyChanged([CallerMemberName] string name = null)
        {
            var handler = PropertyChanged;
            if (handler != null)
                handler(this, new PropertyChangedEventArgs(name));
        }
    }
}
