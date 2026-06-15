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
using TH.DB;
using TH.DB.HelpClass;

namespace TH.Windows
{
    /// <summary>
    /// Логика взаимодействия для TeacherEditWindow.xaml
    /// </summary>
    public partial class TeacherEditWindow : Window
    {
        public TeacherEditWindow()
        {
            InitializeComponent();
            Owner = Application.Current.MainWindow;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFIO.Text))
            {
                MessageBox.Show("Введите ФИО", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtLogin.Text))
            {
                MessageBox.Show("Введите логин", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (txtPassword.Password.Length == 0)
            {
                MessageBox.Show("Введите пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (DBClass.db.Prepodavateli.Any(p => p.Login == txtLogin.Text))
            {
                MessageBox.Show("Преподаватель с таким логином уже существует!",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var newTeacher = new Prepodavateli
            {
                FIO = txtFIO.Text,
                Login = txtLogin.Text,
                Password = txtPassword.Password,
                Role = (cmbRole.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Преподаватель",
                Email = txtEmail.Text,
                Phone = txtPhone.Text
            };

            DBClass.db.Prepodavateli.Add(newTeacher);
            DBClass.db.SaveChanges();

            LogHelper.Log("ADD", "Prepodavateli", newTeacher.ID, null,
                          $"{newTeacher.FIO} ({newTeacher.Login})");

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
