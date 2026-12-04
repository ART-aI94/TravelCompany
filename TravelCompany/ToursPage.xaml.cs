
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace TravelCompany
{
    public partial class ToursPage : Page
    {
        private const int PageSize = 10;

        private List<Tour> _allTours = new List<Tour>();
        private List<Tour> _filteredTours = new List<Tour>();

        private int _currentPage = 0;

        public ToursPage()
        {
            InitializeComponent();

            Loaded += ToursPage_Loaded;
        }


        private void ToursPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadTours();
            LoadCountries();

            _currentPage = 0;

            UpdateTours();
        }


        private void LoadTours()
        {
            try
            {
                _allTours = TourRepository.GetTours();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить туры.\n\n" + ex.Message,
                    "Ошибка загрузки",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                _allTours = new List<Tour>();
            }
        }


        private void LoadCountries()
        {
            ComboCountry.SelectionChanged -=
                ComboCountry_SelectionChanged;

            ComboCountry.Items.Clear();
            ComboCountry.Items.Add("Все страны");

            try
            {
                foreach (string country in TourRepository.GetCountries())
                {
                    ComboCountry.Items.Add(country);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить страны.\n\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }

            ComboCountry.SelectedIndex = 0;

            ComboCountry.SelectionChanged +=
                ComboCountry_SelectionChanged;
        }


        private void UpdateTours()
        {
            if (TourListView == null)
                return;

            IEnumerable<Tour> currentTours = _allTours;


            string search = TBoxSearch.Text.Trim();

            if (!string.IsNullOrWhiteSpace(search))
            {
                currentTours = currentTours.Where(t =>
                    ContainsText(t.TourName, search) ||
                    ContainsText(t.Country, search) ||
                    ContainsText(t.TourDescription, search));
            }


            if (ComboCountry.SelectedIndex > 0)
            {
                string country = ComboCountry.SelectedItem.ToString();

                currentTours = currentTours.Where(t =>
                    t.Country == country);
            }


            if (RButtonUp.IsChecked == true)
            {
                currentTours = currentTours
                    .OrderBy(t => t.TourPrice);
            }
            else if (RButtonDown.IsChecked == true)
            {
                currentTours = currentTours
                    .OrderByDescending(t => t.TourPrice);
            }
            else
            {
                currentTours = currentTours
                    .OrderBy(t => t.TourId);
            }

            _filteredTours = currentTours.ToList();

            int countRecords = _filteredTours.Count;

            int countPages = Math.Max(
                1,
                (int)Math.Ceiling(countRecords / (double)PageSize));

            if (_currentPage >= countPages)
                _currentPage = countPages - 1;

            if (_currentPage < 0)
                _currentPage = 0;


            TourListView.ItemsSource = _filteredTours
                .Skip(_currentPage * PageSize)
                .Take(PageSize)
                .ToList();


            TBCount.Text =
                "Найдено туров: " + countRecords +
                " из " + _allTours.Count;


            PageInfoText.Text =
                "Страница " + (_currentPage + 1) +
                " из " + countPages;
        }


        private bool ContainsText(string source, string value)
        {
            return !string.IsNullOrEmpty(source) &&
                   source.IndexOf(
                       value,
                       StringComparison.CurrentCultureIgnoreCase) >= 0;
        }

        private void TBoxSearch_TextChanged(
            object sender,
            TextChangedEventArgs e)
        {
            _currentPage = 0;
            UpdateTours();
        }


        private void ComboCountry_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            _currentPage = 0;
            UpdateTours();
        }


        private void Sort_Checked(
            object sender,
            RoutedEventArgs e)
        {
            UpdateTours();
        }


        private void RefreshButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            LoadTours();
            LoadCountries();

            _currentPage = 0;

            UpdateTours();
        }


        private void AddButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(
                new AddEditTourPage(null));
        }


        private void GroupsButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(
                new GroupsPage());
        }


        private void AnalyticsButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(
                new AnalyticsPage());
        }




        private void RegisterGroupButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            Tour selectedTour =
                (sender as Button)?.Tag as Tour;

            if (selectedTour == null)
                return;

            var window = new GroupRegistrationWindow(selectedTour);
            window.Owner = Window.GetWindow(this);
            window.ShowDialog();
        }

        private void EditButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            Tour selectedTour =
                (sender as Button)?.Tag as Tour;

            if (selectedTour == null)
                return;

            Manager.MainFrame.Navigate(
                new AddEditTourPage(selectedTour));
        }


        private void DeleteButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            Tour selectedTour =
                (sender as Button)?.Tag as Tour;

            if (selectedTour == null)
                return;

            string reason;

            if (!TourRepository.CanDelete(
                selectedTour.TourId,
                out reason))
            {
                MessageBox.Show(
                    reason,
                    "Удаление невозможно",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            if (MessageBox.Show(
                "Удалить тур «" + selectedTour.TourName + "»?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                TourRepository.Delete(selectedTour.TourId);

                LoadTours();
                LoadCountries();

                _currentPage = 0;

                UpdateTours();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось удалить тур.\n\n" + ex.Message,
                    "Ошибка удаления",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }


        private void PreviousPage_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (_currentPage > 0)
            {
                _currentPage--;
                UpdateTours();
            }
        }


        private void NextPage_Click(
            object sender,
            RoutedEventArgs e)
        {
            int countPages = Math.Max(
                1,
                (int)Math.Ceiling(
                    _filteredTours.Count / (double)PageSize));

            if (_currentPage < countPages - 1)
            {
                _currentPage++;
                UpdateTours();
            }
        }
    }
}
