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
    /// Логика взаимодействия для ManageHoursPage.xaml
    /// </summary>
    public partial class ManageHoursPage : Page
    {
        private int? editingId = null;

        public ManageHoursPage()
        {
            InitializeComponent();
            LoadCombos();
            LoadData();
        }

        private void LoadCombos()
        {
            cmbPredmet.ItemsSource = DBClass.db.Predmety.ToList();
            cmbGruppa.ItemsSource = DBClass.db.Gruppy.ToList();
            cmbGod.ItemsSource = DBClass.db.UchebnyeGody.ToList();
        }

        private void LoadData()
        {
            var currentTeacherId = UserSession.CurrentPrepodavatel.ID;
            var data = DBClass.db.Chasy
                .Include("Predmety")
                .Include("Gruppy")
                .Include("UchebnyeGody")
                .Where(c => c.PrepodaratelID == currentTeacherId)
                .ToList();  
            dgChasy.ItemsSource = data;
        }

        private void DgChasy_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgChasy.SelectedItem == null) return;
            dynamic selected = dgChasy.SelectedItem;
            editingId = selected.ID;

            var chas = DBClass.db.Chasy.First(c => c.ID == editingId);
            cmbPredmet.SelectedValue = chas.PredmetID;
            cmbGruppa.SelectedValue = chas.GruppaID;
            cmbGod.SelectedValue = chas.UchebnyiGodID;
            txtZaplanirovano.Text = chas.Zaplanirovano.ToString();
            txtFakticheski.Text = chas.Fakticheski.ToString();
            chkEkzamen.IsChecked = chas.Ekzamen;
            chkProverka.IsChecked = chas.ProverkaRabot;
            chkKursovaya.IsChecked = chas.KursovayaRabota;
            chkPraktika.IsChecked = chas.ProizvodstvennayaPraktika;
            chkVKR.IsChecked = chas.VKR;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (!Validate()) return;
            var newChas = new Chasy
            {
                PrepodaratelID = UserSession.CurrentPrepodavatel.ID,
                PredmetID = (int)cmbPredmet.SelectedValue,
                GruppaID = (int)cmbGruppa.SelectedValue,
                UchebnyiGodID = (int)cmbGod.SelectedValue,
                Zaplanirovano = decimal.Parse(txtZaplanirovano.Text),
                Fakticheski = decimal.Parse(txtFakticheski.Text),
                Ekzamen = chkEkzamen.IsChecked ?? false,
                ProverkaRabot = chkProverka.IsChecked ?? false,
                KursovayaRabota = chkKursovaya.IsChecked ?? false,
                ProizvodstvennayaPraktika = chkPraktika.IsChecked ?? false,
                VKR = chkVKR.IsChecked ?? false,
                Status = "На согласовании",
                DataSozdaniya = DateTime.Now  
            };
            DBClass.db.Chasy.Add(newChas);
            DBClass.db.SaveChanges();
            LogHelper.Log("ADD", "Chasy", newChas.ID, null,
                $"Предмет={newChas.PredmetID}, Группа={newChas.GruppaID}, Запл={newChas.Zaplanirovano}, Факт={newChas.Fakticheski}");
            LoadData();
            Clear_Click(null, null);
        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            if (!editingId.HasValue) { MessageBox.Show("Выберите запись"); return; }
            if (!Validate()) return;
            var chas = DBClass.db.Chasy.Find(editingId.Value);
            if (chas == null) return;
            chas.PredmetID = (int)cmbPredmet.SelectedValue;
            chas.GruppaID = (int)cmbGruppa.SelectedValue;
            chas.UchebnyiGodID = (int)cmbGod.SelectedValue;
            chas.Zaplanirovano = decimal.Parse(txtZaplanirovano.Text);
            chas.Fakticheski = decimal.Parse(txtFakticheski.Text);
            chas.Ekzamen = chkEkzamen.IsChecked ?? false;
            chas.ProverkaRabot = chkProverka.IsChecked ?? false;
            chas.KursovayaRabota = chkKursovaya.IsChecked ?? false;
            chas.ProizvodstvennayaPraktika = chkPraktika.IsChecked ?? false;
            chas.VKR = chkVKR.IsChecked ?? false;
            var old = DBClass.db.Chasy.AsNoTracking().FirstOrDefault(c => c.ID == editingId.Value);
            DBClass.db.SaveChanges();
            LogHelper.Log("UPDATE", "Chasy", chas.ID,
                $"Запл={old.Zaplanirovano}, Факт={old.Fakticheski}",
                $"Запл={chas.Zaplanirovano}, Факт={chas.Fakticheski}");
            LoadData();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            var chas = DBClass.db.Chasy.Find(id);
            if (chas != null && MessageBox.Show("Удалить запись?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                var historyEntries = DBClass.db.HistoryChasy.Where(h => h.ChasyID == id).ToList();
                foreach (var entry in historyEntries)
                {
                    DBClass.db.HistoryChasy.Remove(entry);
                }
                LogHelper.Log("DELETE", "Chasy", id, $"Запись с ID={id}", null);
                DBClass.db.Chasy.Remove(chas);
                DBClass.db.SaveChanges();
                LoadData();
                Clear_Click(null, null);
            }
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            editingId = null;
            cmbPredmet.SelectedIndex = -1;
            cmbGruppa.SelectedIndex = -1;
            cmbGod.SelectedIndex = -1;
            txtZaplanirovano.Text = "";
            txtFakticheski.Text = "";
            chkEkzamen.IsChecked = false;
            chkProverka.IsChecked = false;
            chkKursovaya.IsChecked = false;
            chkPraktika.IsChecked = false;
            chkVKR.IsChecked = false;
            dgChasy.SelectedItem = null;
        }

        private bool Validate()
        {
            if (cmbPredmet.SelectedValue == null || cmbGruppa.SelectedValue == null || cmbGod.SelectedValue == null)
            { MessageBox.Show("Заполните все поля"); return false; }
            if (!decimal.TryParse(txtZaplanirovano.Text, out _) || !decimal.TryParse(txtFakticheski.Text, out _))
            { MessageBox.Show("Часы должны быть числом"); return false; }
            return true;
        }

        private void ExportToExcel_Click(object sender, RoutedEventArgs e)
        {
            if (dgChasy.ItemsSource == null)
            {
                MessageBox.Show("Нет данных для экспорта.", "Экспорт в Excel");
                return;
            }
            ExcelExporter.ExportDataGridToExcel(dgChasy, "MyHours");
        }
    }
}
