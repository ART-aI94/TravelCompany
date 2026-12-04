using System;
using System.Windows;
using System.Windows.Controls;

namespace TravelCompany
{
    public partial class AddTouristWindow : Window
    {
        public TouristRegistrationData Tourist { get; private set; }

        public AddTouristWindow()
        {
            InitializeComponent();
            DateBirth.SelectedDate = new DateTime(1990, 1, 1);
        }

        private void SaveButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TBoxLastName.Text) ||
                string.IsNullOrWhiteSpace(TBoxFirstName.Text) ||
                string.IsNullOrWhiteSpace(TBoxPassport.Text) ||
                string.IsNullOrWhiteSpace(TBoxPhone.Text) ||
                !DateBirth.SelectedDate.HasValue)
            {
                MessageBox.Show(
                    "Заполните фамилию, имя, паспортные данные, телефон и дату рождения.",
                    "Проверка данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (DateBirth.SelectedDate.Value.Date >= DateTime.Today)
            {
                MessageBox.Show(
                    "Дата рождения должна быть раньше сегодняшней даты.",
                    "Проверка данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            var genderItem = ComboGender.SelectedItem as ComboBoxItem;

            Tourist = new TouristRegistrationData
            {
                LastName = TBoxLastName.Text.Trim(),
                FirstName = TBoxFirstName.Text.Trim(),
                MiddleName = TBoxMiddleName.Text.Trim(),
                PassportData = TBoxPassport.Text.Trim(),
                Gender = genderItem == null ? "М" : genderItem.Tag.ToString(),
                BirthDate = DateBirth.SelectedDate.Value,
                Phone = TBoxPhone.Text.Trim(),
                Email = TBoxEmail.Text.Trim()
            };

            DialogResult = true;
        }

        private void CancelButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
