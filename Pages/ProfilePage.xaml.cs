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
    /// Логика взаимодействия для ProfilePage.xaml
    /// </summary>
    public partial class ProfilePage : Page
    {
        public ProfilePage()
        {
            InitializeComponent();
            LoadUserData();
        }

        private void LoadUserData()
        {
            var user = UserSession.CurrentPrepodavatel;
            txtFIO.Text = user.FIO;
            txtLogin.Text = user.Login;
            txtRole.Text = user.Role;
        }

        private void ChangePassword_Click(object sender, RoutedEventArgs e)
        {
            var user = UserSession.CurrentPrepodavatel;
            if (user.Password != txtOldPassword.Password)
            {
                MessageBox.Show("Неверный старый пароль");
                return;
            }
            if (txtNewPassword.Password != txtConfirmPassword.Password)
            {
                MessageBox.Show("Пароли не совпадают");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtNewPassword.Password))
            {
                MessageBox.Show("Новый пароль не может быть пустым");
                return;
            }
            user.Password = txtNewPassword.Password;
            DBClass.db.SaveChanges();
            MessageBox.Show("Пароль изменён");
            txtOldPassword.Clear();
            txtNewPassword.Clear();
            txtConfirmPassword.Clear();
        }
    }
}
