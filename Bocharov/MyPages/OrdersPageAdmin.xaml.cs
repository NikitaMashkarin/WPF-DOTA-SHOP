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
using Bocharov.MyWindows;

namespace Bocharov.MyPages
{
    /// <summary>
    /// Логика взаимодействия для OrdersPageAdmin.xaml
    /// </summary>
    public partial class OrdersPageAdmin : Page
    {
        public OrdersPageAdmin()
        {
            InitializeComponent();
            LoadLW();
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            Manager.MyFrame.MainFrame.GoBack();
        }

        private void BtnAddOrder_Click(object sender, RoutedEventArgs e)
        {
            var win = new OrderWindow(null, this);
            win.ShowDialog();
        }

        private void BtnDelOrder_Click(object sender, RoutedEventArgs e)
        {
            var order = LW.SelectedItem as Orders;
            if (order == null)
            {
                MessageBox.Show("Выберите заказ для удаления", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show("Вы уверены, что хотите удалить заказ?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    // Удаляем связанные записи из ProductsInOrder
                    var relatedProducts = FootGalleryDBEntities.GetContext()
                        .ProductsInOrder
                        .Where(p => p.IdOrder == order.Id)
                        .ToList();

                    foreach (var item in relatedProducts)
                    {
                        FootGalleryDBEntities.GetContext().ProductsInOrder.Remove(item);
                    }

                    // Удаляем сам заказ
                    FootGalleryDBEntities.GetContext().Orders.Remove(order);
                    FootGalleryDBEntities.GetContext().SaveChanges();

                    MessageBox.Show("Заказ успешно удалён", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadLW();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении заказа: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void LW_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var order = LW.SelectedItem as Orders;
            if (order != null)
            {
                var win = new OrderWindow(order, this);
                win.ShowDialog();
            }
        }

        public void LoadLW()
        {
            try
            {
                LW.ItemsSource = FootGalleryDBEntities.GetContext().Orders.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
