using System;
using System.Collections.Generic;
using System.Windows;

namespace TravelCompany
{
    public partial class GroupRegistrationWindow : Window
    {
        private readonly Tour _tour;
        private int _groupId;
        private int _plannedTouristsCount;

        public GroupRegistrationWindow(Tour tour)
        {
            InitializeComponent();

            _tour = tour;

            TourInfoText.Text =
                _tour.TourName + " • " + _tour.Country + " • " +
                _tour.TourPrice.ToString("N0") + " ₽ за человека";

            DateTime departureDate = DateTime.Today.AddDays(1);
            DateDeparture.SelectedDate = departureDate;
            DateArrival.SelectedDate = departureDate.AddDays(_tour.DurationDays);

            TBoxGroupName.Text = "Группа — " + _tour.TourName;
            UpdateMembers();
        }

        private void CreateGroupButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            int capacity;

            if (string.IsNullOrWhiteSpace(TBoxGroupName.Text) ||
                !DateDeparture.SelectedDate.HasValue ||
                !DateArrival.SelectedDate.HasValue ||
                !int.TryParse(TBoxCapacity.Text, out capacity) ||
                capacity <= 0)
            {
                MessageBox.Show(
                    "Проверьте название группы, даты и количество мест.",
                    "Проверка данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            DateTime departure = DateDeparture.SelectedDate.Value.Date;
            DateTime arrival = DateArrival.SelectedDate.Value.Date;

            if (departure < DateTime.Today || arrival <= departure)
            {
                MessageBox.Show(
                    "Дата отправления не может быть в прошлом, а дата возвращения должна быть позже даты отправления.",
                    "Проверка дат",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            try
            {
                _plannedTouristsCount = capacity;
                _groupId = GroupRepository.CreateGroup(
                    _tour.TourId,
                    TBoxGroupName.Text,
                    departure,
                    arrival,
                    _plannedTouristsCount);

                TBoxGroupName.IsEnabled = false;
                DateDeparture.IsEnabled = false;
                DateArrival.IsEnabled = false;
                TBoxCapacity.IsEnabled = false;
                CreateGroupButton.IsEnabled = false;
                CreateGroupButton.Content = "Группа создана";
                AddTouristButton.IsEnabled = true;

                GroupStatusText.Text = "Группа создана. Теперь можно добавлять туристов.";
                GroupStatusText.Foreground = System.Windows.Media.Brushes.ForestGreen;

                UpdateMembers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось создать группу." + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void AddTouristButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            var window = new AddTouristWindow();
            window.Owner = this;

            if (window.ShowDialog() != true || window.Tourist == null)
                return;

            try
            {
                GroupRepository.AddTouristToGroup(
                    _groupId,
                    _plannedTouristsCount,
                    _tour.TourPrice,
                    window.Tourist);

                UpdateMembers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось добавить туриста в группу." + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void UpdateMembers()
        {
            List<GroupTouristInfo> tourists = _groupId == 0
                ? new List<GroupTouristInfo>()
                : GroupRepository.GetGroupTourists(_groupId);

            TouristsGrid.ItemsSource = tourists;

            MembersCountText.Text = _groupId == 0
                ? "Участники группы: 0 / " + (TBoxCapacity.Text.Trim().Length == 0 ? "30" : TBoxCapacity.Text)
                : "Участники группы: " + tourists.Count + " / " + _plannedTouristsCount;

            if (_groupId != 0 && tourists.Count >= _plannedTouristsCount)
            {
                AddTouristButton.IsEnabled = false;
                GroupStatusText.Text = "Группа заполнена.";
            }
        }

        private void CloseButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            Close();
        }
    }
}
