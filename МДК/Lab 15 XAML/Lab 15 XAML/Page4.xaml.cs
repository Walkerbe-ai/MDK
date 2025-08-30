using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Microsoft.Win32;
using Newtonsoft.Json;

namespace Lab_15_XAML
{
    /// <summary>
    /// Логика взаимодействия для Window3.xaml
    /// </summary>
    public partial class Page4 : Page
    {

       public class ClassRunners
        {
            public string Email { get; set; }
            public string Password { get; set; }
            public string Name { get; set; }
            public string Surname { get; set; }
            public string Photo { get; set; }
            public string Gender { get; set; }
            public string DateOfBirth { get; set; }
            public string TheCountry { get; set; }
            public int Birth_Date_Year { get; set; }
            public string Color { get; set; }

        }

        public Page4()
        {
            InitializeComponent();
            Thread.CurrentThread.CurrentCulture = (CultureInfo)Thread.CurrentThread.CurrentCulture.Clone();
            Thread.CurrentThread.CurrentCulture.DateTimeFormat.ShortDatePattern = "dd.MM.yyyy";
        }
        

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.NavigationService.Navigate(new Page2());
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            this.NavigationService.Navigate(new Page2());
        }
        string[] email_list = { "@mail.ru", "@yandex.ru", "@gmail.com", "@bk.ru", "@outlook.com" };
        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            string Color_temp = "#FF44EE12";
            if (DateOfBirth.Text.Length != 0)
            {
                int day = int.Parse(DateOfBirth.Text.Split('.')[0]);
                int month = int.Parse(DateOfBirth.Text.Split('.')[1]);
                int year = int.Parse(DateOfBirth.Text.Split('.')[2]);
                int age = DateTime.Now.Year - year;
                if (DateTime.Now.Month < month || DateTime.Now.Month == month && DateTime.Now.Day < day)
                {
                    age--;
                }
                if (age < 10 || age > 85) { return; }
                if (age >= 50)
                {
                    Color_temp = "#FFF3E916";
                }
                else if (age < 20)
                {
                    Color_temp = "#FF44EE12";
                }
                else if (age >= 20)
                {
                    Color_temp = "Transparent";
                }
            }
            int a = 0;
            int b = 0;
            int c = 0;
            for (int i = 0; i < Password.Text.Length; i++)
            {
                if (Char.IsDigit(Password.Text[i]))
                {
                    a++;
                }
                if (Char.IsUpper(Password.Text[i]))
                {
                    b++;
                }
                if (Char.IsSymbol(Password.Text[i]) || Char.IsPunctuation(Password.Text[i]))
                {
                    c++;
                }
            }
            if ( Email.Text.Length != 0 && Password.Text.Length != 0 && Password1.Text.Length != 0 && Name1.Text.Length != 0 && Surname.Text.Length != 0 && Country.Text.Length != 0 && DateOfBirth.Text.Length != 0 && Password.Text == Password1.Text && Photo.Source.ToString() != null && Email.Text.Contains('@') && email_list.Contains('@' + Email.Text.Split('@')[1]) && (a != 0 && b != 0 && c != 0))
            {
                
                string RunnersJ = File.ReadAllText(@"C:\Users\User\Desktop\Lab 15 XAML\Lab 15 XAML\runner.json");
                List<ClassRunners> runners = JsonConvert.DeserializeObject<List<ClassRunners>>(RunnersJ);
                runners.Add(new ClassRunners { Email = Email.Text, Password= Password.Text, Name= Name1.Text, Surname= Surname.Text, Gender= Gender.Text, TheCountry= Country.Text,  DateOfBirth = DateOfBirth.Text, Photo= Photo.Source.ToString(), Birth_Date_Year = int.Parse(DateOfBirth.Text.Split('.')[2]), Color = Color_temp });
                string Jfile = JsonConvert.SerializeObject(runners, Formatting.Indented);
                File.WriteAllText(@"C:\Users\User\Desktop\Lab 15 XAML\Lab 15 XAML\runner.json", Jfile);
                this.NavigationService.Navigate(new Page5());
                
            }
            else
            {
                Photo.Source = new BitmapImage(new Uri("pack://application:,,,/Lab 15 XAML;component/Font/фото.jpg", UriKind.RelativeOrAbsolute));
                return;
            }


            //List<ClassRunners> runners = new List<ClassRunners> { new ClassRunners(Email.Text, Password.Text, Name.Text, Surname.Text, Gender.Text, Country.Text, DateOfBirth.Text) };
            //ClassRunners classRunners = new ClassRunners(Email.Text, Password.Text, Name.Text, Surname.Text, Gender.Text, Country.Text, DateOfBirth.Text);
            //runners.Add(classRunners);
            //string Jfile = JsonConvert.SerializeObject(runners, Formatting.Indented);
            //File.WriteAllText("runner.json", Jfile);
        }
        OpenFileDialog dialog;
        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            dialog = new OpenFileDialog();
            dialog.Title = "Выбор логотипа";
            dialog.Filter = "Все форматы |*.jpg*;*.jpeg*;*.jpe*;*.png|PNG (*.png*)|*.png|JPEG (*.jpg*,*.jpeg*,*.jpe*)|*.jpg*;*.jpeg*;*.jpe";
            if (dialog.ShowDialog() == true)
            {
                Photo.Source = new BitmapImage(new Uri(dialog.FileName, UriKind.Absolute));
                Path_Photo.Text = System.IO.Path.GetFileName(dialog.FileName);
            }
        }

        private void Name1_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            char l = e.Text[0];
            if (l < 'А' || l > 'я' || l == '8' || l == '.')
                e.Handled = true;
        }

        private void Surname_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            char l = e.Text[0];
            if (l < 'А' || l > 'я' || l == '8' || l == '.')
                e.Handled = true;
        }
    }
}
