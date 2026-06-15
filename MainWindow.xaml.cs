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

namespace TH
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static MainWindow Instance;
        public MainWindow()
        {
            InitializeComponent();
            Instance = this;
            MainFrame.Navigate(new Pages.LoginPage());
        }

        public void Navigate(Page page)
        {
            MainFrame.Navigate(page);
            btnBack.Visibility = MainFrame.CanGoBack ? Visibility.Visible : Visibility.Collapsed;
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoBack)
                MainFrame.GoBack();
            btnBack.Visibility = MainFrame.CanGoBack ? Visibility.Visible : Visibility.Collapsed;
        }

        public void UpdateUserInfo(string fio, string role)
        {
            txtUserInfo.Text = $"{fio} ({role})";
        }
        public void NavigateWithClear(Page page)
        {
            while (MainFrame.CanGoBack)
                MainFrame.RemoveBackEntry();

            MainFrame.Navigate(page);
            btnBack.Visibility = Visibility.Collapsed;
        }
    }
}
