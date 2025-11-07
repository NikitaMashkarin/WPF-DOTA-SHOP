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

namespace Bocharov.MyPages
{
    /// <summary>
    /// Логика взаимодействия для AuthUserPage.xaml
    /// </summary>
    public partial class AuthUserPage : Page
    {
        public AuthUserPage()
        {
            InitializeComponent();
            try
            {
                LW.ItemsSource = FootGalleryDBEntities.GetContext().Products.ToList();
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
    }
}
