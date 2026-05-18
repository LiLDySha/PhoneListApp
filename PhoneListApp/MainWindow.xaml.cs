using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PhoneListApp
{

    public partial class MainWindow : Window
    {
        List<Phone> phones;

        public MainWindow()
        {
            InitializeComponent();

            phones = new List<Phone>
            {
                new Phone { Company = "Apple", Title = "Iphone 10", Price = 58000},
                new Phone{ Company = "Samsung", Title = "Galaxy S24 Ultra", Price = 114990 },
                new Phone{ Company = "Xiaomi", Title = "Xiaomi 14 Pro", Price = 69990 },
                new Phone{ Company = "Honor", Title = "Honor Magic 6 Pro", Price = 79990 }
            };

            mainListBox.ItemsSource = phones;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите название телефона!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCompany.Text))
            {
                MessageBox.Show("Введите компанию!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                MessageBox.Show("Введите цену!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            decimal price;
            if (!decimal.TryParse(txtPrice.Text, out price))
            {
                MessageBox.Show("Цена должна быть числом!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Phone newPhone = new Phone
            {
                Title = txtTitle.Text,
                Company = txtCompany.Text,
                Price = price
            };

            phones.Add(newPhone);

            mainListBox.ItemsSource = null;
            mainListBox.ItemsSource = phones;

            txtTitle.Clear();
            txtCompany.Clear();
            txtPrice.Clear();
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedPhone = mainListBox.SelectedItem as Phone;

            if (selectedPhone == null)
            {
                MessageBox.Show("Выберите телефон для удаления!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить телефон \"{selectedPhone.Title}\"?", "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                phones.Remove(selectedPhone);

                mainListBox.ItemsSource = null;
                mainListBox.ItemsSource = phones;

                MessageBox.Show("Телефон успешно удалён!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}