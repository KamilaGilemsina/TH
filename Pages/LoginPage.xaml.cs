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
using TH.DB;

namespace TH.Pages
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
        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text;
            string password = txtPassword.Password;

            var user = DBClass.db.Prepodavateli
                .FirstOrDefault(u => u.Login == login && u.Password == password);

            if (user != null)
            {
                UserSession.CurrentPrepodavatel = user;
                MainWindow.Instance.UpdateUserInfo(user.FIO, user.Role);
                MainWindow.Instance.NavigateWithClear(new DashboardPage());
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    public static class UserSession
    {
        public static Prepodavateli CurrentPrepodavatel { get; set; }
    }
}