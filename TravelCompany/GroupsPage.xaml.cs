using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace TravelCompany
{
    public partial class GroupsPage : Page
    {
        private List<TourGroupInfo> _allGroups = new List<TourGroupInfo>();

        public GroupsPage()
        {
            InitializeComponent();
            Loaded += GroupsPage_Loaded;
        }

        private void GroupsPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadGroups();
        }

        private void LoadGroups()
        {
            try
            {
                _allGroups = GroupRepository.GetGroups();
                UpdateGroups();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить туристические группы.\n\n" + ex.Message,
                    "Ошибка загрузки",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                _allGroups = new List<TourGroupInfo>();
                UpdateGroups();
            }
        }

        private void UpdateGroups()
        {
            IEnumerable<TourGroupInfo> groups = _allGroups;
            string search = TBoxSearch.Text.Trim();

            if (!string.IsNullOrWhiteSpace(search))
            {
                groups = groups.Where(g =>
                    ContainsText(g.GroupName, search) ||
                    ContainsText(g.TourName, search) ||
                    ContainsText(g.Country, search));
            }

            if (ComboStatus.SelectedIndex > 0)
            {
                string status = (ComboStatus.SelectedItem as ComboBoxItem)?.Content?.ToString();
                groups = groups.Where(g => g.GroupStatus == status);
            }

            List<TourGroupInfo> result = groups.ToList();
            GroupsGrid.ItemsSource = result;
            TBCount.Text = "Найдено групп: " + result.Count + " из " + _allGroups.Count;
        }

        private bool ContainsText(string source, string value)
        {
            return !string.IsNullOrEmpty(source) &&
                   source.IndexOf(value, StringComparison.CurrentCultureIgnoreCase) >= 0;
        }

        private void TBoxSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateGroups();
        }

        private void ComboStatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded)
                UpdateGroups();
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadGroups();
        }

        private void MembersButton_Click(object sender, RoutedEventArgs e)
        {
            TourGroupInfo selectedGroup = (sender as Button)?.Tag as TourGroupInfo;
            if (selectedGroup == null)
                return;

            var window = new GroupTouristsWindow(selectedGroup);
            window.Owner = Window.GetWindow(this);
            window.ShowDialog();
        }

        private void EditGroupButton_Click(object sender, RoutedEventArgs e)
        {
            TourGroupInfo selectedGroup = (sender as Button)?.Tag as TourGroupInfo;
            if (selectedGroup == null)
                return;

            var window = new EditGroupWindow(selectedGroup);
            window.Owner = Window.GetWindow(this);

            if (window.ShowDialog() == true)
                LoadGroups();
        }

        private void BackToToursButton_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new ToursPage());
        }
    }
}
