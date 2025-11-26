using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Text.Json;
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

namespace pract8_trpo
{
    public partial class MainPage : Page
    {
        private Pacient pacient;
        public Pacient? SelectedPacient { get; set; }
        public ObservableCollection<Pacient> Pacients { get; set; } = new ObservableCollection<Pacient>();
        Doctor curDoctor;

        public MainPage(Doctor doctor)
        {
            curDoctor = doctor;
            InitializeComponent();
            list.DataContext = this;
            doctors.DataContext = curDoctor;
            LoadPacient();
        }
        public void LoadPacient()
        {
            string directory = @"C:\Users\User\Desktop\отчеты\pract8_trpo-main\pract8_trpo\bin\Debug\net8.0-windows";
            string[] allFiles = Directory.GetFiles(directory, "*.txt");
            foreach (string filePath in allFiles)
            {
                if (filePath.Contains("P_"))
                {
                    string jsonText = File.ReadAllText(filePath);
                    Pacient newPacient = JsonSerializer.Deserialize<Pacient>(jsonText);
                    Pacients.Add(newPacient);
                }
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddPacientPage());
        }

        private void PriemButton_Click_1(object sender, RoutedEventArgs e)
        {
            if (SelectedPacient == null)
            {
                MessageBox.Show("Пациент не выбран");
                return;
            }
            NavigationService.Navigate(new PriemPage(Pacients, SelectedPacient, curDoctor));
        }

        private void EditButton_Click_1(object sender, RoutedEventArgs e)
        {
            if (SelectedPacient == null)
            {
                MessageBox.Show("Пациент не выбран");
                return;
            }
            NavigationService.Navigate(new EditPacient(Pacients, SelectedPacient));
        }
    }
}
