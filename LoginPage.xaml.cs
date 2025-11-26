using System;
using System.Collections.Generic;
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
    /// <summary>
    /// Логика взаимодействия для LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        public Doctor doctor = new();
        public LoginPage()
        {
            InitializeComponent();
            doctor = new Doctor();
            DataContext = doctor;
        }

        private void EnterButton_Click(object sender, RoutedEventArgs e)
        {
            if (!(id.Text == "" || passwordV.Text == ""))
            {
                string[] all = Directory.GetFiles(@"C:\Users\User\Desktop\отчеты\pract8_trpo-main\pract8_trpo\bin\Debug\net8.0-windows", "*.txt", SearchOption.TopDirectoryOnly);
                for (int i = 0; i < all.Length; i++)
                {
                    string temp = System.IO.Path.GetFileName(all[i]);
                    if (temp.Contains(doctor.Id))
                    {
                        var userJson = File.ReadAllText($"{doctor.Id}.txt");
                        doctor = JsonSerializer.Deserialize<Doctor>(userJson);
                        int input = int.Parse(passwordV.Text);
                        if (input == doctor.Password)
                        {

                            MessageBox.Show("Вы вошли!" + doctor.Id);
                            DataContext = doctor;
                            NavigationService.Navigate(new MainPage(doctor));
                            break;
                        }
                        else
                        {
                            MessageBox.Show("Неверный пароль");
                            break;
                        }
                    }
                    if (!(temp.Contains(doctor.Id)) && i == all.Length - 1)
                    {
                        MessageBox.Show("Неверный id");
                        break;
                    }
                }
            }
            else
            {
                MessageBox.Show("Заполните все поля");
            }
        }
    }
}
