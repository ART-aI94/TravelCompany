using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace TravelCompany
{
    public partial class AnalyticsPage : Page
    {
        private AnalyticsSummary _summary = new AnalyticsSummary();
        private List<TopTourInfo> _topTours = new List<TopTourInfo>();

        public AnalyticsPage()
        {
            InitializeComponent();

            DateTime startDate = new DateTime(
                DateTime.Today.Year,
                DateTime.Today.Month,
                1);

            DateTime endDate = startDate.AddMonths(1).AddDays(-1);

            StartDatePicker.SelectedDate = startDate;
            EndDatePicker.SelectedDate = endDate;

            Loaded += AnalyticsPage_Loaded;
        }

        private void AnalyticsPage_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateAnalytics();
        }

        private void DatePicker_SelectedDateChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (IsLoaded)
                UpdateAnalytics();
        }

        private void RefreshButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            UpdateAnalytics();
        }

        private void UpdateAnalytics()
        {
            if (!StartDatePicker.SelectedDate.HasValue ||
                !EndDatePicker.SelectedDate.HasValue)
            {
                return;
            }

            DateTime start = StartDatePicker.SelectedDate.Value.Date;
            DateTime end = EndDatePicker.SelectedDate.Value.Date;

            if (start > end)
            {
                MessageBox.Show(
                    "Дата начала периода не может быть позже даты окончания.",
                    "Проверка периода",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            try
            {
                _summary = AnalyticsRepository.GetSummary(start, end);
                _topTours = AnalyticsRepository.GetTopTours(start, end);

                TotalTouristsTB.Text = _summary.TouristsCount.ToString();
                TotalRevenueTB.Text = _summary.TotalRevenue.ToString("N2") + " ₽";
                TotalGroupsTB.Text = _summary.GroupsCount.ToString();

                TopToursListView.ItemsSource = _topTours;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить аналитику.\n\n" + ex.Message,
                    "Ошибка загрузки",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void ExportButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (!StartDatePicker.SelectedDate.HasValue ||
                !EndDatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show(
                    "Сначала выберите период отчёта.",
                    "Экспорт",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            SaveFileDialog dialog = new SaveFileDialog
            {
                Filter = "CSV файлы (*.csv)|*.csv",
                FileName = "Аналитика_туристической_фирмы.csv"
            };

            if (dialog.ShowDialog() != true)
                return;

            try
            {
                DateTime start = StartDatePicker.SelectedDate.Value.Date;
                DateTime end = EndDatePicker.SelectedDate.Value.Date;

                var lines = new List<string>
                {
                    "Аналитика туристической фирмы",
                    "Период;" + start.ToString("dd.MM.yyyy") + " - " + end.ToString("dd.MM.yyyy"),
                    "Записано туристов;" + _summary.TouristsCount,
                    "Сумма путёвок;" + _summary.TotalRevenue.ToString("N2"),
                    "Туристических групп;" + _summary.GroupsCount,
                    "",
                    "Название тура;Страна;Туристов;Сумма"
                };

                foreach (TopTourInfo tour in _topTours)
                {
                    lines.Add(
                        CsvValue(tour.TourName) + ";" +
                        CsvValue(tour.Country) + ";" +
                        tour.TouristsCount + ";" +
                        tour.Revenue.ToString("N2"));
                }

                File.WriteAllText(
                    dialog.FileName,
                    string.Join(Environment.NewLine, lines),
                    new UTF8Encoding(true));

                MessageBox.Show(
                    "Отчёт успешно сохранён.",
                    "Экспорт",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось сохранить отчёт.\n\n" + ex.Message,
                    "Ошибка экспорта",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private string CsvValue(string value)
        {
            if (value == null)
                return "";

            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
    }
}
