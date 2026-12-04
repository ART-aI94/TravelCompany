using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace TravelCompany
{
    public partial class EditGroupWindow : Window
    {
        private readonly TourGroupInfo _group;

        public EditGroupWindow(TourGroupInfo group)
        {
            InitializeComponent();
            _group = group;

            TourInfoText.Text = group.TourName + " • " + group.Country;
            TBoxGroupName.Text = group.GroupName;
            DateDeparture.SelectedDate = group.DepartureDate;
            DateArrival.SelectedDate = group.ArrivalDate;
            TBoxCapacity.Text = group.PlannedTouristsCount.ToString();

            ComboStatus.SelectedItem = ComboStatus.Items
                .Cast<ComboBoxItem>()
                .FirstOrDefault(item => item.Content.ToString() == group.GroupStatus);

            MembersInfoText.Text =
                "Участников в группе: " + group.TouristsCount +
                ". Свободных мест: " + group.FreePlaces + ".";
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            int capacity;
            if (string.IsNullOrWhiteSpace(TBoxGroupName.Text) ||
                !DateDeparture.SelectedDate.HasValue ||
                !DateArrival.SelectedDate.HasValue ||
                !int.TryParse(TBoxCapacity.Text, out capacity) ||
                capacity <= 0 || ComboStatus.SelectedItem == null)
            {
                MessageBox.Show(
                    "Проверьте название группы, даты, количество мест и статус.",
                    "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DateTime departure = DateDeparture.SelectedDate.Value.Date;
            DateTime arrival = DateArrival.SelectedDate.Value.Date;

            if (arrival <= departure)
            {
                MessageBox.Show(
                    "Дата возвращения должна быть позже даты отправления.",
                    "Проверка дат", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (capacity < _group.TouristsCount)
            {
                MessageBox.Show(
                    "Нельзя установить вместимость меньше количества уже записанных туристов (" +
                    _group.TouristsCount + ").",
                    "Недостаточно мест", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                string status = (ComboStatus.SelectedItem as ComboBoxItem).Content.ToString();
                GroupRepository.UpdateGroup(
                    _group.GroupId, TBoxGroupName.Text, departure, arrival, capacity, status);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось сохранить изменения.\n\n" + ex.Message,
                    "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
