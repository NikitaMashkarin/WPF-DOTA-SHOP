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
using System.Windows.Shapes;
using Bocharov.MyPages;
using Bocharov.Manager;

namespace Bocharov.MyWindows
{
    /// <summary>
    /// Логика взаимодействия для OrderWindow.xaml
    /// </summary>
    public partial class OrderWindow : Window
    {
        private Orders order = new Orders();
        private OrdersPageAdmin _page;

        public OrderWindow(Orders currentOrder, OrdersPageAdmin ordersPageAdmin)
        {
            InitializeComponent();
            _page = ordersPageAdmin;

            if (currentOrder != null)
            {
                order = currentOrder;
                DataContext = order;
            }

            CBPoint.ItemsSource = FootGalleryDBEntities.GetContext().Points.ToList();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();
            DateTime date = DateTime.Now;

            if (string.IsNullOrEmpty(TBArticul.Text))
                errors.AppendLine("Укажите артикул");
            else if (TBArticul.Text.Length < 9)
                errors.AppendLine("Укажите корректный артикул");

            if (string.IsNullOrEmpty(TBDateDeliv.Text))
                errors.AppendLine("Укажите дату доставки");
            else
            {
                try
                {
                    date = Convert.ToDateTime(TBDateDeliv.Text);
                }
                catch
                {
                    errors.AppendLine("Укажите корректную дату доставки");
                }
            }

            if (string.IsNullOrEmpty(TBDateOrder.Text))
                errors.AppendLine("Укажите дату заказа");
            else
            {
                try
                {
                    date = Convert.ToDateTime(TBDateOrder.Text);
                }
                catch
                {
                    errors.AppendLine("Укажите корректную дату заказа");
                }
            }

            if (string.IsNullOrEmpty(CBStatus.Text))
                errors.AppendLine("Укажите статус");

            if (string.IsNullOrEmpty(CBPoint.Text))
                errors.AppendLine("Укажите адрес пункта выдачи");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (order.Id == 0)
            {
                try
                {
                    var lastOrder = FootGalleryDBEntities.GetContext().Orders.OrderBy(p => p.Id).ToList().LastOrDefault();
                    order.Code = lastOrder?.Code + 1 ?? 1;
                    order.UserId = Manager.UserIdClass.Id;

                    FootGalleryDBEntities.GetContext().Orders.Add(order);
                    FootGalleryDBEntities.GetContext().SaveChanges();

                    string articul = TBArticul.Text;
                    string articulPr = "";
                    int countPr = 0;

                    while (!string.IsNullOrEmpty(articul))
                    {
                        articulPr = articul.Substring(0, 6);
                        try
                        {
                            countPr = Convert.ToInt32(articul.Substring(8, articul.Substring(8).IndexOf(',')));
                        }
                        catch
                        {
                            countPr = Convert.ToInt32(articul.Substring(8));
                        }

                        if (countPr < 1)
                        {
                            MessageBox.Show("Количество товаров должно быть больше 1", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        articul = articul.Remove(0, 8 + countPr.ToString().Length + 2);

                        if (FootGalleryDBEntities.GetContext().Products.FirstOrDefault(p => p.Articul == articulPr) == null)
                        {
                            MessageBox.Show("Укажите корректный артикул товара", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        var prInOr = new ProductsInOrder
                        {
                            IdOrder = FootGalleryDBEntities.GetContext().Orders.OrderBy(p => p.Id).ToList().LastOrDefault().Id,
                            IdProduct = FootGalleryDBEntities.GetContext().Products.FirstOrDefault(p => p.Articul == articulPr).Id,
                            Count = countPr
                        };

                        FootGalleryDBEntities.GetContext().ProductsInOrder.Add(prInOr);
                        FootGalleryDBEntities.GetContext().SaveChanges();
                    }

                    MessageBox.Show("Данные успешно сохранены", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                    _page.LoadLW();
                    this.Close();
                }
                catch (Exception er)
                {
                    MessageBox.Show(er.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                try
                {
                    FootGalleryDBEntities.GetContext().SaveChanges();

                    string articul = TBArticul.Text;
                    string articulPr = "";
                    int countPr = 0;

                    while (!string.IsNullOrEmpty(articul))
                    {
                        articulPr = articul.Substring(0, 6);
                        try
                        {
                            countPr = Convert.ToInt32(articul.Substring(8, articul.Substring(8).IndexOf(',')));
                        }
                        catch
                        {
                            countPr = Convert.ToInt32(articul.Substring(8));
                        }

                        if (countPr < 1)
                        {
                            MessageBox.Show("Количество товаров должно быть больше 1", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        articul = articul.Remove(0, 8 + countPr.ToString().Length + 2);

                        if (FootGalleryDBEntities.GetContext().Products.FirstOrDefault(p => p.Articul == articulPr) == null)
                        {
                            MessageBox.Show("Укажите корректный артикул товара", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        var ProverProduct = FootGalleryDBEntities.GetContext().Products.FirstOrDefault(p => p.Articul == articulPr);
                        var prInOr = FootGalleryDBEntities.GetContext().ProductsInOrder.FirstOrDefault(p => p.IdOrder == order.Id && p.IdProduct == ProverProduct.Id);

                        if (prInOr == null)
                        {
                            var prInOrNew = new ProductsInOrder
                            {
                                IdOrder = order.Id,
                                IdProduct = ProverProduct.Id,
                                Count = countPr
                            };
                            FootGalleryDBEntities.GetContext().ProductsInOrder.Add(prInOrNew);
                        }
                        else
                        {
                            prInOr.IdProduct = ProverProduct.Id;
                            prInOr.Count = countPr;
                        }
                    }

                    FootGalleryDBEntities.GetContext().SaveChanges();
                    MessageBox.Show("Данные успешно сохранены", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                    _page.LoadLW();
                    this.Close();
                }
                catch (Exception er)
                {
                    MessageBox.Show(er.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void TBArticul_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}
