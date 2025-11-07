using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows;
using System.Windows.Data;

namespace Bocharov.Manager
{
    public class MyConverter : IValueConverter
    {
        private List<ArticulConverterClass> articulConverterClasses = new List<ArticulConverterClass>();

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return "/Resources/picture.png";

            string param = parameter as string;

            switch (param)
            {
                case "Source":
                    string picPath = value as string;
                    return string.IsNullOrEmpty(picPath) ? "/Resources/picture.png" : picPath;

                case "Content": // Категория: мужская/женская обувь
                    return (bool)value ? "Мужская обувь" : "Женская обувь";

                case "Background": // Цвет фона в списке товаров
                    var product = value as Products;
                    if (product?.Count == 0)
                        return Brushes.LightBlue; // Товара нет — светло-голубой
                    if (product?.Discount > 15)
                        return (Brush)new BrushConverter().ConvertFrom("#2E8B57"); // Тёмно-зелёный при скидке >15%
                    return null; // По умолчанию — как задано в XAML

                case "NewPrice": // Новая цена после скидки
                    var pr = value as Products;
                    if (pr?.Discount > 0)
                        return $"{pr.Price * (100 - pr.Discount) / 100:F2}";
                    return null;

                case "PriceColor": // Цвет старой цены — красный
                    if ((int)value > 0) return Brushes.Red;
                    return null;

                case "PriceStrike": // Зачёркнутая старая цена
                    if ((int)value > 0) return TextDecorations.Strikethrough;
                    return null;

                case "Status": // Статус заказа
                    return (bool)value ? "Завершён" : "Новый";

                case "Articul": // Артикулы в заказе (для OrdersPage)
                    var order = value as Orders;
                    if (order == null) return string.Empty;

                    var db = FootGalleryDBEntities.GetContext();
                    var items = db.ProductsInOrder
                        .Where(p => p.IdOrder == order.Id)
                        .ToList();

                    var result = "";
                    foreach (var item in items)
                    {
                        var prod = db.Products.FirstOrDefault(p => p.Id == item.IdProduct);
                        if (prod != null)
                            result += $"{prod.Articul}, {item.Count}, ";
                    }

                    return string.IsNullOrEmpty(result) ? "" : result.TrimEnd(',', ' ');
            }

            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (parameter as string == "Content")
                return (value as string) == "Мужская обувь";

            if (parameter as string == "Status")
                return (value as string) == "Завершён";

            throw new NotImplementedException();
        }
    }
}
