using System;
using System.Collections.Generic;
using System.Windows;

namespace TravelCompany
{
    public partial class GroupTouristsWindow : Window
    {
        private readonly TourGroupInfo _group;

        public bool CanManageMembers
        {
            get { return _group.GroupStatus == "Набор"; }
        }

        public GroupTouristsWindow(TourGroupInfo group)
        {
            InitializeComponent();

            _group = group;

            GroupNameText.Text = _group.GroupName;
            GroupInfoText.Text = _group.TourName + " • " +
                                 _group.DepartureDate.ToString("dd.MM.yyyy") +
                                 " — " + _group.ArrivalDate.ToString("dd.MM.yyyy");
            GroupStatusText.Text = "Статус: " + _group.GroupStatus;

            if (!CanManageMembers)
            {
                AddTouristButton.IsEnabled = false;
                AddTouristButton.Content = "Набор закрыт";
                GroupStatusText.Foreground = System.Windows.Media.Brushes.Gray;
            }

            UpdateMembers();
        }

        private void UpdateMembers()
        {
            try
            {
                List<GroupTouristInfo> tourists =
                    GroupRepository.GetGroupTourists(_group.GroupId);

                TouristsGrid.ItemsSource = tourists;
                _group.TouristsCount = tourists.Count;

                CountText.Text = "Участников: " + tourists.Count +
                                 " / " + _group.PlannedTouristsCount +
                                 "    Свободно: " + _group.FreePlaces;

                if (CanManageMembers && _group.FreePlaces <= 0)
                {
                    AddTouristButton.IsEnabled = false;
                    AddTouristButton.Content = "Группа заполнена";
                }
                else if (CanManageMembers)
                {
                    AddTouristButton.IsEnabled = true;
                    AddTouristButton.Content = "Добавить туриста";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить участников группы.\n\n" + ex.Message,
                    "Ошибка загрузки",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void AddTouristButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CanManageMembers)
                return;

            if (_group.FreePlaces <= 0)
            {
                MessageBox.Show(
                    "В группе нет свободных мест.",
                    "Группа заполнена",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            var window = new AddTouristWindow();
            window.Owner = this;

            if (window.ShowDialog() != true || window.Tourist == null)
                return;

            try
            {
                GroupRepository.AddTouristToGroup(
                    _group.GroupId,
                    _group.PlannedTouristsCount,
                    _group.TourPrice,
                    window.Tourist);

                UpdateMembers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось добавить туриста в группу.\n\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void RemoveTouristButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CanManageMembers)
                return;

            GroupTouristInfo tourist =
                (sender as System.Windows.Controls.Button)?.Tag as GroupTouristInfo;

            if (tourist == null)
                return;

            if (MessageBox.Show(
                "Убрать туриста «" + tourist.FullName + "» из этой группы?\n\n" +
                "Запись туриста в общей базе данных останется без изменений.",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                GroupRepository.RemoveTouristFromGroup(
                    _group.GroupId,
                    tourist.GroupMemberId);

                UpdateMembers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось убрать туриста из группы.\n\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
