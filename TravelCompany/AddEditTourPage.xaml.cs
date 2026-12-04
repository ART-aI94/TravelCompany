using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace TravelCompany
{
    /// <summary>
    /// Логика взаимодействия для AddEditTourPage.xaml
    /// </summary>
    public partial class AddEditTourPage : Page
    {
        private readonly Tour _currentTour;

        public AddEditTourPage(Tour selectedTour)
        {
            InitializeComponent();

            _currentTour = selectedTour == null
                ? new Tour()
                : new Tour
                {
                    TourId = selectedTour.TourId,
                    TourName = selectedTour.TourName,
                    Country = selectedTour.Country,
                    TransportType = selectedTour.TransportType,
                    MealType = selectedTour.MealType,
                    TourPrice = selectedTour.TourPrice,
                    AccommodationType = selectedTour.AccommodationType,
                    DurationDays = selectedTour.DurationDays,
                    TourDescription = selectedTour.TourDescription,
                    Photo = selectedTour.Photo
                };

            TitleText.Text = _currentTour.TourId == 0
                ? "Добавление тура"
                : "Редактирование тура";

            FillFields();
        }

        private void FillFields()
        {
            NameBox.Text = _currentTour.TourName ?? "";
            CountryBox.Text = _currentTour.Country ?? "";
            SetComboBoxValue(TransportBox, _currentTour.TransportType);
            SetComboBoxValue(MealBox, _currentTour.MealType);
            SetComboBoxValue(AccommodationBox, _currentTour.AccommodationType);

            PriceBox.Text = _currentTour.TourId == 0
                ? ""
                : _currentTour.TourPrice.ToString(
                    CultureInfo.CurrentCulture);

            DurationBox.Text = _currentTour.TourId == 0
                ? ""
                : _currentTour.DurationDays.ToString();

            DescriptionBox.Text =
                _currentTour.TourDescription ?? "";

            PhotoBox.Text = _currentTour.Photo ?? "";
        }


        private void SetComboBoxValue(ComboBox comboBox, string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return;

            foreach (ComboBoxItem item in comboBox.Items)
            {
                if (item.Content.ToString() == value)
                {
                    comboBox.SelectedItem = item;
                    return;
                }
            }

            ComboBoxItem newItem = new ComboBoxItem();
            newItem.Content = value;

            comboBox.Items.Add(newItem);
            comboBox.SelectedItem = newItem;
        }

        private void SaveButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            // Проверка обязательных полей

            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                MessageBox.Show("Укажите название тура.");
                NameBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(CountryBox.Text))
            {
                MessageBox.Show("Укажите страну.");
                CountryBox.Focus();
                return;
            }

            if (TransportBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип передвижения.");
                TransportBox.Focus();
                return;
            }

            if (MealBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип питания.");
                MealBox.Focus();
                return;
            }

            if (AccommodationBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип проживания.");
                AccommodationBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(AccommodationBox.Text))
            {
                MessageBox.Show("Укажите тип проживания.");
                AccommodationBox.Focus();
                return;
            }

            // Проверка длины строк по структуре SQL

            if (NameBox.Text.Trim().Length > 100 ||
                CountryBox.Text.Trim().Length > 50 ||
                TransportBox.Text.Trim().Length > 50 ||
                MealBox.Text.Trim().Length > 30 ||
                AccommodationBox.Text.Trim().Length > 50 ||
                DescriptionBox.Text.Trim().Length > 255 ||
                PhotoBox.Text.Trim().Length > 255)
            {
                MessageBox.Show(
                    "Некоторые поля превышают допустимую длину.");
                return;
            }

            // Проверка стоимости

            decimal price;

            bool validPrice =
                decimal.TryParse(
                    PriceBox.Text.Trim(),
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out price)
                ||
                decimal.TryParse(
                    PriceBox.Text.Trim(),
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out price);

            if (!validPrice)
            {
                MessageBox.Show(
                    "Введите корректную стоимость тура.");
                PriceBox.Focus();
                return;
            }

            if (price <= 0 || price > 99999999.99m)
            {
                MessageBox.Show(
                    "Стоимость должна быть больше нуля " +
                    "и соответствовать формату decimal(10,2).");
                PriceBox.Focus();
                return;
            }

            // Проверка длительности

            int duration;

            if (!int.TryParse(
                DurationBox.Text.Trim(),
                out duration) || duration <= 0)
            {
                MessageBox.Show(
                    "Длительность должна быть целым числом больше нуля.");
                DurationBox.Focus();
                return;
            }

            // Заполнение модели

            _currentTour.TourName =
                NameBox.Text.Trim();

            _currentTour.Country =
                CountryBox.Text.Trim();

            _currentTour.TransportType =
    ((ComboBoxItem)TransportBox.SelectedItem).Content.ToString();

            _currentTour.MealType =
                ((ComboBoxItem)MealBox.SelectedItem).Content.ToString();

            _currentTour.AccommodationType =
                ((ComboBoxItem)AccommodationBox.SelectedItem).Content.ToString();

            _currentTour.TourPrice = price;

            _currentTour.DurationDays = duration;

            _currentTour.TourDescription =
                DescriptionBox.Text.Trim();

            _currentTour.Photo =
                string.IsNullOrWhiteSpace(PhotoBox.Text)
                    ? null
                    : PhotoBox.Text.Trim();

            // Сохранение в БД

            try
            {
                TourRepository.Save(_currentTour);

                MessageBox.Show(
                    "Информация сохранена.",
                    "Готово",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                Manager.MainFrame.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось сохранить тур.\n\n" + ex.Message,
                    "Ошибка сохранения",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            Manager.MainFrame.GoBack();
        }
    }
}
