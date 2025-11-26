using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Windows;
using System.Xml.Linq;

namespace pract8_trpo
{
    public class Pacient
    {
        public string IdP { get; set; }
        public string NameP { get; set; }
        public string LastNameP { get; set; }
        public string MiddleNameP { get; set; }
        public string BirthdayP { get; set; }
        public string PhoneNumberP { get; set; }
        public List<AppointmentStories> AppointmentStories { get; set; }
        public List<int> listId = new List<int>();
        public int Age
        {
            get
            {
                if (DateTime.TryParse(BirthdayP, out DateTime birthDate))
                {
                    int age = DateTime.Now.Year - birthDate.Year;
                    if (DateTime.Now.DayOfYear < birthDate.DayOfYear)
                        age = age - 1;
                    return age;
                }
                return 0;
            }
        }

        public bool Adult
        {
            get
            {
                return Age >= 18;
            }
        }

        public string AgeDisplay
        {
            get
            {
                if (Adult)
                    return Age + " лет (совершеннолетний)";
                else
                    return Age + " лет (несовершеннолетний)";
            }
        }
        public string Days
        {
            get
            {
                if (AppointmentStories == null || AppointmentStories.Count == 0)
                {
                    return "Первый прием в клинике";
                }

                DateTime lastDate = DateTime.MinValue;

                foreach (var appointment in AppointmentStories)
                {
                    if (DateTime.TryParse(appointment.Date, out DateTime currentDate))
                    {
                        if (currentDate > lastDate)
                        {
                            lastDate = currentDate;
                        }
                    }
                }

                if (lastDate == DateTime.MinValue)
                {
                    return "Первый прием в клинике";
                }

                int days = (DateTime.Now - lastDate).Days;
                return days + " дней с последнего приема";
            }
        }
        

        public void Search(Pacient pacient, ObservableCollection<Pacient> PacientList)
        {
            string directoryPath = @"C:\Users\User\Desktop\отчеты\pract8_trpo-main\pract8_trpo\bin\Debug\net8.0-windows";
            string[] allFiles = Directory.GetFiles(directoryPath, "*.txt");

            foreach (string filePath in allFiles)
            {
                string fileName = Path.GetFileNameWithoutExtension(filePath).ToLower();
                if (fileName.Contains("P_"))
                {
                    string jsonText = File.ReadAllText(filePath);
                    Pacient newPacient = JsonSerializer.Deserialize<Pacient>(jsonText);
                    PacientList.Add(newPacient);
                }
            }
        }
        public void Save(Pacient pacient)
        {
            var json = JsonSerializer.Serialize(pacient);
            File.WriteAllText($"P_{pacient.IdP}.txt", json);
        }
        public void GenerateId(Pacient pacient)
        {
            listId.Clear();
            Random rand = new Random();
            string[] all = Directory.GetFiles(@"C:\Users\User\Desktop\отчеты\pract8_trpo-main\pract8_trpo\bin\Debug\net8.0-windows", "*.txt", SearchOption.TopDirectoryOnly);
            pacient.IdP = "";
            for (int i = 0; i < 5; i++)
            {
                pacient.IdP += rand.Next(0, 9);
            }
            for (int i = 0; i < all.Length; i++)
            {
                if (!(all.Contains(pacient.IdP)))
                {
                    Save(pacient);
                    MessageBox.Show("Пациент сохранен!");
                    break;
                }
            }
        }
        public void SaveChanges(Pacient pacient)
        {
            var jsonString = JsonSerializer.Serialize(pacient);
            var path = Path.Combine($"P_{pacient.IdP}.txt");
            File.WriteAllText(path, jsonString, Encoding.UTF8);
        }
    }
}
