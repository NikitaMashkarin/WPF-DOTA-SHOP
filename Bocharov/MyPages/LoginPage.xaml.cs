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
    /// Логика взаимодействия для LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }
           

        private void BtnLog_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();

            if (string.IsNullOrEmpty(TBLogin.Text))
                errors.AppendLine("Введите логин");

            if (string.IsNullOrEmpty(TBPwd.Password))
                errors.AppendLine("Введите пароль");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var user = FootGalleryDBEntities.GetContext().Users.FirstOrDefault(p => p.Login == TBLogin.Text && p.Password == TBPwd.Password);
            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка входа", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            switch (user.RoleId)
            {
                case 1: // Admin
                    Manager.MyFrame.MainFrame.Navigate(new AdminPage());
                    break;
                case 2: // Manager
                    Manager.MyFrame.MainFrame.Navigate(new ManagerPage());
                    break;
                case 3: // Authenticated User
                    Manager.MyFrame.MainFrame.Navigate(new AuthUserPage());
                    break;
            }

            var win = (MainWindow)Application.Current.MainWindow;
            win.TBFullName.Text = $"{user.FirstName} {user.LastName} {user.MiddleName}";
            Manager.UserIdClass.Id = user.Id;
        }

        private void BtnGuest_Click(object sender, RoutedEventArgs e)
        {
            Manager.MyFrame.MainFrame.Navigate(new GuestPage());
        }
    }
}

