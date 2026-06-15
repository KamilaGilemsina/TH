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
    /// Логика взаимодействия для ActionLogPage.xaml
    /// </summary>
    public partial class ActionLogPage : Page
    {
        public ActionLogPage()
        {
            InitializeComponent();
            LoadLog();
        }

        private void LoadLog(DateTime? from = null, DateTime? to = null)
        {
            var query = from h in DBClass.db.HistoryChasy
                        join ch in DBClass.db.Chasy on h.ChasyID equals ch.ID
                        join prepOwner in DBClass.db.Prepodavateli on ch.PrepodaratelID equals prepOwner.ID
                        join prepEditor in DBClass.db.Prepodavateli on h.PrepodaratelID equals prepEditor.ID
                        join pred in DBClass.db.Predmety on ch.PredmetID equals pred.ID
                        join gr in DBClass.db.Gruppy on ch.GruppaID equals gr.ID
                        select new
                        {
                            h.DataIzmeneniya,
                            TeacherFIO = prepOwner.FIO,
                            ChangedByFIO = prepEditor.FIO,
                            PredmetNazvanie = pred.Nazvaniye,
                            GruppaNazvanie = gr.Nazvaniye,
                            h.Pole,
                            h.StaroeZnachenie,
                            h.NovoeZnachenie
                        };

            if (from.HasValue)
                query = query.Where(x => x.DataIzmeneniya >= from.Value);
            if (to.HasValue)
                query = query.Where(x => x.DataIzmeneniya <= to.Value.AddDays(1));

            dgLog.ItemsSource = query.OrderByDescending(x => x.DataIzmeneniya).ToList();
        }

        private void ApplyFilter_Click(object sender, RoutedEventArgs e)
        {
            DateTime? from = dpDateFrom.SelectedDate;
            DateTime? to = dpDateTo.SelectedDate;
            LoadLog(from, to);
        }

        private void ResetFilter_Click(object sender, RoutedEventArgs e)
        {
            dpDateFrom.SelectedDate = null;
            dpDateTo.SelectedDate = null;
            LoadLog();
        }
    }
}
