using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace pract8_trpo
{
    /// <summary>
    /// Логика взаимодействия для EditPacient.xaml
    /// </summary>
    public partial class EditPacient : Page
    {
        public Pacient curPacient;
        public Pacient editPacient;
        public Pacient? SelectedPacient { get; set; }
        public ObservableCollection<Pacient> Pacients { get; set; } = new ObservableCollection<Pacient>();

        public EditPacient(ObservableCollection<Pacient> PacientList, Pacient pacient)
        {
            curPacient = pacient;
            Pacients = PacientList;
            editPacient = new Pacient
            {
                IdP = pacient.IdP,
                NameP = pacient.NameP,
                LastNameP = pacient.LastNameP,
                MiddleNameP = pacient.MiddleNameP,
                BirthdayP = pacient.BirthdayP,
                PhoneNumberP = pacient.PhoneNumberP,
            };
            InitializeComponent();
            DataContext = editPacient;
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
                curPacient.NameP = editPacient.NameP;
                curPacient.LastNameP = editPacient.LastNameP;
                curPacient.MiddleNameP = editPacient.MiddleNameP;
                curPacient.BirthdayP = editPacient.BirthdayP;
                curPacient.PhoneNumberP = editPacient.PhoneNumberP;

                curPacient.SaveChanges(curPacient);

                MessageBox.Show("Изменения сохранены", "Успешно");
                NavigationService.GoBack();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
