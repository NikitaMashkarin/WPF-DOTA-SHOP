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
using Microsoft.Win32;
using System.Diagnostics;
using System.IO;
using System.Drawing;

namespace Bocharov.MyWindows
{
    /// <summary>
    /// Логика взаимодействия для ProductWindow.xaml
    /// </summary>
    public partial class ProductWindow : Window
    {
        private Products product = new Products();
        private AdminPage _adminPage;
        private decimal price;

        public ProductWindow(Products currentProduct, AdminPage adminPage)
        {
            InitializeComponent();
            _adminPage = adminPage;

            if (currentProduct != null)
            {
                product = currentProduct;
                DataContext = product;
            }

            CBMaker.ItemsSource = FootGalleryDBEntities.GetContext().Makers.ToList();
            CBSupp.ItemsSource = FootGalleryDBEntities.GetContext().Suppliers.ToList();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == true)
            {
                try
                {
                    string ext = System.IO.Path.GetExtension(ofd.FileName).ToLower();
                    if (ext != ".jpg" && ext != ".jpeg" && ext != ".png" && ext != ".bmp")
                    {
                        MessageBox.Show("Файл не является изображением", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    using (var img = new System.Drawing.Bitmap(ofd.FileName))
                    {
                        if (img.Width > 300 || img.Height > 200)
                        {
                            MessageBox.Show("Изображение слишком большое. Максимум 300x200", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }
                    }

                    string imagesFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
                    if (!Directory.Exists(imagesFolder))
                        Directory.CreateDirectory(imagesFolder);

                    string fileName = System.IO.Path.GetFileName(ofd.FileName);
                    string destinationPath = System.IO.Path.Combine(imagesFolder, fileName);
                    File.Copy(ofd.FileName, destinationPath, true);

                    string imagesFolderRelative = System.IO.Path.Combine("Images", fileName);

                    product.Picture = imagesFolderRelative;

                    BitmapImage bitmapImage = new BitmapImage();
                    bitmapImage.BeginInit();
                    bitmapImage.UriSource = new Uri(destinationPath); 
                    bitmapImage.EndInit();
                    picture.Source = bitmapImage;
                }
                catch (System.Data.Entity.Validation.DbEntityValidationException dbEx)
                {
                    var errorMessages = dbEx.EntityValidationErrors
                        .SelectMany(x => x.ValidationErrors)
                        .Select(x => x.ErrorMessage);

                    var fullErrorMessage = string.Join("; ", errorMessages);

                    var exceptionMessage = $"Ошибка валидации при сохранении: {fullErrorMessage}";

                    MessageBox.Show(exceptionMessage, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();

            
            if (string.IsNullOrEmpty(TBName.Text))
                errors.AppendLine("Укажите наименование");
           
            product.Name = TBName.Text; 

            if (string.IsNullOrEmpty(TBArticul.Text))
                errors.AppendLine("Укажите артикул");
            else if (TBArticul.Text.Length != 6)
                errors.AppendLine("Укажите корректный артикул (6 символов)");
            product.Articul = TBArticul.Text; 

            if (string.IsNullOrEmpty(CBCategory.Text))
                errors.AppendLine("Укажите категорию");
            

            if (string.IsNullOrEmpty(TBDescription.Text))
                errors.AppendLine("Укажите описание");
            product.Description = TBDescription.Text; 

            if (string.IsNullOrEmpty(CBMaker.Text)) 
                errors.AppendLine("Укажите производителя");
            
            if (string.IsNullOrEmpty(CBSupp.Text)) 
                errors.AppendLine("Укажите поставщика");
        

            if (string.IsNullOrEmpty(TBPrice.Text))
                errors.AppendLine("Укажите цену");
            else
            {
                try
                {
                    price = Convert.ToDecimal(TBPrice.Text.Replace('.', ','));
                    if (price < 0)
                        errors.AppendLine("Цена товара не может быть меньше 0");
                    product.Price = price; 
                }
                catch
                {
                    errors.AppendLine("Некорректный ввод цены, пример: 111,11");
                }
            }

            if (string.IsNullOrEmpty(TBUnit.Text)) 
                errors.AppendLine("Укажите единицу измерения");
            product.Unit = TBUnit.Text; 

            if (string.IsNullOrEmpty(TBCount.Text))
                errors.AppendLine("Укажите количество на складе");
            else
            {
                try
                {
                    int count = Convert.ToInt32(TBCount.Text);
                    if (count < 0)
                        errors.AppendLine("Количество товара не может быть меньше 0");
                    product.Count = count; 
                }
                catch
                {
                    errors.AppendLine("Количество на складе — целое число");
                }
            }

            if (string.IsNullOrEmpty(TBDiscount.Text))
            {
               
                product.Discount = 0; 
            }
            else
            {
                try
                {
                    int discount = Convert.ToInt32(TBDiscount.Text);
                    if (discount < 0)
                        errors.AppendLine("Скидка на товар не может быть меньше 0");
                    product.Discount = discount; 
                }
                catch
                {
                    errors.AppendLine("Скидка на товар — целое число");
                }
            }

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            

            if (product.Id == 0)
            {
                FootGalleryDBEntities.GetContext().Products.Add(product);
            }

            try
            {
                FootGalleryDBEntities.GetContext().SaveChanges();
                MessageBox.Show("Данные успешно сохранены", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                _adminPage.LoadLW();
                this.Close();
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException dbEx)
            {
                var errorMessages = dbEx.EntityValidationErrors
                    .SelectMany(x => x.ValidationErrors)
                    .Select(x => x.ErrorMessage);

                var fullErrorMessage = string.Join("; ", errorMessages);

                var exceptionMessage = $"Ошибка валидации при сохранении: {fullErrorMessage}";

                MessageBox.Show(exceptionMessage, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
