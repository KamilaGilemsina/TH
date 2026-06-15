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
using TH.DB.HelpClass;

namespace TH.Pages
{
    /// <summary>
    /// Логика взаимодействия для SummaryReportPage.xaml
    /// </summary>
    public partial class SummaryReportPage : Page
    {
        public SummaryReportPage()
        {
            InitializeComponent();
            LoadYears();
        }

        private void LoadYears()
        {
            cmbGod.ItemsSource = DBClass.db.UchebnyeGody.OrderByDescending(g => g.DataNachala).ToList();
            if (cmbGod.Items.Count > 0)
                cmbGod.SelectedIndex = 0;
        }

        private void GenerateReport_Click(object sender, RoutedEventArgs e)
        {
            if (cmbGod.SelectedValue == null) return;
            int godId = (int)cmbGod.SelectedValue;

            var grouped = DBClass.db.Chasy
                .Where(c => c.UchebnyiGodID == godId)
                .GroupBy(c => c.PrepodaratelID)
                .Select(g => new
                {
                    PrepodID = g.Key,
                    TotalPlan = g.Sum(x => x.Zaplanirovano),
                    TotalFact = g.Sum(x => x.Fakticheski),
                    SubjectsCount = g.Select(x => x.PredmetID).Distinct().Count()
                })
                .ToList();

            var data = grouped
                .Join(DBClass.db.Prepodavateli, g => g.PrepodID, p => p.ID, (g, p) => new
                {
                    p.FIO,
                    g.TotalPlan,
                    g.TotalFact,
                    g.SubjectsCount
                })
                .Select(x => new
                {
                    x.FIO,
                    x.TotalPlan,
                    x.TotalFact,
                    Percent = x.TotalPlan == 0 ? 0 : Math.Round((x.TotalFact / x.TotalPlan) * 100, 2),
                    x.SubjectsCount
                })
                .OrderBy(x => x.FIO)
                .ToList();

            dgSummary.ItemsSource = data;
        }

        private void ExportToExcel_Click(object sender, RoutedEventArgs e)
        {
            if (dgSummary.ItemsSource == null)
            {
                MessageBox.Show("Сначала сформируйте отчёт", "Экспорт");
                return;
            }
            ExcelExporter.ExportDataGridToExcel(dgSummary, "SummaryReport");
        }
    }
}
