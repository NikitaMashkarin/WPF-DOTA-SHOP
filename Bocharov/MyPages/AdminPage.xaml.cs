using System;
using System.Collections.Generic;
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
using Bocharov.MyWindows;
using Bocharov.Manager;

namespace Bocharov.MyPages
{
    /// <summary>
    /// Логика взаимодействия для AdminPage.xaml
    /// </summary>
    public partial class AdminPage : Page
    {
        private bool sort = false;
        private bool filter = false;

        public AdminPage()
        {
            InitializeComponent();
            try
            {
                LW.ItemsSource = FootGalleryDBEntities.GetContext().Products.ToList();
                var suppliers = FootGalleryDBEntities.GetContext().Suppliers.ToList();
                suppliers.Insert(0, new Suppliers { Id = 0, Name = "Все поставщики" });
                CBSupp.ItemsSource = suppliers;
                CBSupp.SelectedIndex = 0;
                filter = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnLogOut_Click(object sender, RoutedEventArgs e)
        {
            Manager.MyFrame.MainFrame.Navigate(new LoginPage());
            var win = (MainWindow)Application.Current.MainWindow;
            win.TBFullName.Text = "";
            Manager.UserIdClass.Id = 0;
        }

        private void BtnSort_Click(object sender, RoutedEventArgs e)
        {
            sort = !sort;
            LoadLW();
        }

        private void TBSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadLW();
        }

        private void CBSupp_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!filter) return;
            LoadLW();
        }

        private void BtnShowOrders_Click(object sender, RoutedEventArgs e)
        {
            Manager.MyFrame.MainFrame.Navigate(new OrdersPageAdmin());
        }

        private void BtnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            var win = new ProductWindow(null, this);
            win.ShowDialog();
        }

        private void BtnDelProduct_Click(object sender, RoutedEventArgs e)
        {
            var product = LW.SelectedItem as Products;
            if (product == null)
            {
                MessageBox.Show("Выберите товар для удаления", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var productInOrder = FootGalleryDBEntities.GetContext().ProductsInOrder.FirstOrDefault(p => p.IdProduct == product.Id);
            if (productInOrder != null)
            {
                MessageBox.Show("Нельзя удалять товар, находящийся в заказе", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show("Вы уверены, что хотите удалить товар?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    FootGalleryDBEntities.GetContext().Products.Remove(product);
                    FootGalleryDBEntities.GetContext().SaveChanges();
                    MessageBox.Show("Товар успешно удалён", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadLW();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void LW_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var product = LW.SelectedItem as Products;
            if (product != null)
            {
                var win = new ProductWindow(product, this);
                win.ShowDialog();
            }
        }

        public void LoadLW()
        {
            try
            {
                var supp = CBSupp.SelectedItem as Suppliers;
                var searchText = TBSearch.Text.ToLower();

                var products = FootGalleryDBEntities.GetContext().Products
                    .Where(p =>
                        p.Name.ToLower().Contains(searchText) ||
                        p.Articul.ToLower().Contains(searchText) ||
                        p.Description.ToLower().Contains(searchText) ||
                        p.Unit.ToLower().Contains(searchText));

                if (supp?.Id != 0)
                {
                    products = products.Where(p => p.SupplyId == supp.Id);
                }

                LW.ItemsSource = sort
                    ? products.OrderByDescending(p => p.Count).ToList()
                    : products.OrderBy(p => p.Count).ToList();

                BtnSort.Content = sort ? "↓" : "↑";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке списка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
