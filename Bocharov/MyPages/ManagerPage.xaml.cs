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
using Bocharov.Manager;

namespace Bocharov.MyPages
{
    /// <summary>
    /// Логика взаимодействия для ManagerPage.xaml
    /// </summary>
    public partial class ManagerPage : Page
    {
        private bool sort = false;
        private bool filter = false;

        public ManagerPage()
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
            Manager.MyFrame.MainFrame.Navigate(new OrdersPageManager());
        }

        public void LoadLW()
        {
            try
            {
                var supp = CBSupp.SelectedItem as Suppliers;
                var searchText = TBSearch.Text;

                var products = FootGalleryDBEntities.GetContext().Products
                    .Where(p =>
                        p.Name.Contains(searchText) ||
                        p.Articul.Contains(searchText) ||
                        p.Description.Contains(searchText) ||
                        p.Unit.Contains(searchText));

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
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
