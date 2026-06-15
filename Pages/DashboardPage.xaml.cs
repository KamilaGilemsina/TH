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

namespace TH.Pages
{
    /// <summary>
    /// Логика взаимодействия для DashboardPage.xaml
    /// </summary>
    public partial class DashboardPage : Page
    {
        public DashboardPage()
        {
            InitializeComponent();
            Loaded += DashboardPage_Loaded;
        }
        private void DashboardPage_Loaded(object sender, RoutedEventArgs e)
        {
            var role = UserSession.CurrentPrepodavatel.Role;

            btnManageHours.Visibility = Visibility.Visible;
            btnReports.Visibility = Visibility.Visible;
            btnChart.Visibility = Visibility.Visible;
            btnProfile.Visibility = Visibility.Visible;
            btnPlanning.Visibility = Visibility.Visible;

            if (role == "ЗавКафедрой")
            {
                btnApproval.Visibility = Visibility.Visible;
                btnSummary.Visibility = Visibility.Visible;
            }
            if (role == "Администратор")
            {
                btnAdmin.Visibility = Visibility.Visible;
                btnApproval.Visibility = Visibility.Visible;
                btnSummary.Visibility = Visibility.Visible;
                btnLog.Visibility = Visibility.Visible;
            }
        }

        private void BtnManageHours_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.Instance.Navigate(new ManageHoursPage());
        }
        private void BtnReports_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.Instance.Navigate(new ReportsPage());
        }
        private void BtnAuditLog_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.Instance.Navigate(new AuditLogPage());
        }
        private void BtnChart_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.Instance.Navigate(new ChartPage());
        }
        private void BtnProfile_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.Instance.Navigate(new ProfilePage());
        }
        private void BtnApproval_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.Instance.Navigate(new ApprovalPage());
        }
        private void BtnAdmin_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.Instance.Navigate(new AdministrationPage());
        }
        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            UserSession.CurrentPrepodavatel = null;
            MainWindow.Instance.Navigate(new LoginPage());
        }

        private void BtnSummary_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.Instance.Navigate(new SummaryReportPage());
        }
        private void BtnPlanning_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.Instance.Navigate(new LoadPlanningPage());
        }
        private void BtnLog_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.Instance.Navigate(new ActionLogPage());
        }
    }
}
