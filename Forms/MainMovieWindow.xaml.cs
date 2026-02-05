using MovieExplorer.Api;
using MovieExplorer.Models;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace MovieExplorer.Forms
{
    public partial class MainMovieWindow : Window
    {
        private OmdbApiClient _api;

        private int _page;
        private int _totalResults;

        public MainMovieWindow()
        {
            InitializeComponent();

            _api = new OmdbApiClient();
            _page = 1;
            _totalResults = 0;

            lPageText.Text = "Page: 1";
            lStatusText.Text = "Enter a title and click Search.";
        }

        private async void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            _page = 1;
            await DoSearch();
        }

        private async void btnNext_Click(object sender, RoutedEventArgs e)
        {
            // У OMDb по 10 результатов на страницу, поэтому считаем максимум страниц
            int maxPage = 1;
            if (_totalResults > 0)
            {
                maxPage = _totalResults / 10;
                if (_totalResults % 10 != 0) maxPage += 1;
            }

            if (_page >= maxPage)
                return;

            _page++;
            await DoSearch();
        }

        private async void btnPrev_Click(object sender, RoutedEventArgs e)
        {
            if (_page <= 1)
                return;

            _page--;
            await DoSearch();
        }

        private async void tbQueryBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                _page = 1;
                await DoSearch();
            }
        }

        private async System.Threading.Tasks.Task DoSearch()
        {
            string query = "";
            if (tbQueryBox.Text != null)
                query = tbQueryBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(query))
            {
                lStatusText.Text = "Please enter a search query.";
                lvResultsList.ItemsSource = null;
                lResultsCountText.Text = "Results: 0";
                _totalResults = 0;
                _page = 1;
                lPageText.Text = "Page: 1";
                return;
            }

            string type = "";
            if (cmbTypeCombo.SelectedItem is ComboBoxItem cbItem && cbItem.Tag != null)
            {
                type = cbItem.Tag.ToString();
            }

            int? year = ParseYear(tbYearBox.Text);

            SetLoading(true);
            lStatusText.Text = "";

            try
            {
                string? typeForApi = string.IsNullOrWhiteSpace(type) ? null : type;

                var resp = await _api.SearchAsync(query, type: typeForApi, year: year, page: _page);

                if (resp == null || resp.Response != "True" || resp.Search == null)
                {
                    lvResultsList.ItemsSource = null;
                    lResultsCountText.Text = "Results: 0";
                    _totalResults = 0;

                    if (resp != null && !string.IsNullOrWhiteSpace(resp.Error))
                        lStatusText.Text = resp.Error;
                    else
                        lStatusText.Text = "No results.";

                    lPageText.Text = "Page: " + _page;
                    return;
                }

                lvResultsList.ItemsSource = resp.Search;

                int total;
                if (!int.TryParse(resp.TotalResults, out total))
                    total = resp.Search.Count;

                _totalResults = total;

                lResultsCountText.Text = "Results (this page): " + resp.Search.Count + " | Total: " + _totalResults;
                lPageText.Text = "Page: " + _page;
                lStatusText.Text = "";
            }
            catch (Exception ex)
            {
                lvResultsList.ItemsSource = null;
                lResultsCountText.Text = "Results: 0";
                _totalResults = 0;
                lStatusText.Text = ex.Message;
                lPageText.Text = "Page: " + _page;
            }
            finally
            {
                SetLoading(false);
            }
        }

        private void btnOpenSelected_Click(object sender, RoutedEventArgs e)
        {
            OpenSelectedMovie();
        }

        private void lvResultsList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            OpenSelectedMovie();
        }

        private void OpenSelectedMovie()
        {
            var selected = lvResultsList.SelectedItem as OmdbSearchItem;
            if (selected == null || string.IsNullOrWhiteSpace(selected.ImdbId))
            {
                lStatusText.Text = "Select a movie/series first.";
                return;
            }

            var win = new MovieDetailsWindow(selected.ImdbId);
            win.Owner = this;
            win.ShowDialog();
        }

        private int? ParseYear(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return null;

            text = text.Trim();
            if (text.Length != 4)
                return null;

            int year;
            if (!int.TryParse(text, out year))
                return null;

            if (year < 1900 || year > DateTime.Now.Year + 1)
                return null;

            return year;
        }

        private void SetLoading(bool isLoading)
        {
            lLoadingText.Visibility = isLoading ? Visibility.Visible : Visibility.Collapsed;
        }
    }
}
