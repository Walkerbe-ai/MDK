using Microsoft.Win32;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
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

namespace Lab_15_XAML
{
    /// <summary>
    /// Логика взаимодействия для Page8.xaml
    /// </summary>
    public partial class Page8 : Page
    {
        public Page8(string email, string password, string name, string surname, string gender, string dateofbirth, string thecountry, string photo)
        {
            InitializeComponent();
            Email.Text = email;
            Password.Text = password;
            Password1.Text = password;
            Name1.Text = name;
            Surname.Text = surname;
            Gender.Text = gender;
            DateOfBirth.Text = dateofbirth;
            Country.Text = thecountry;
            Photo.Source = new BitmapImage(new Uri(photo, UriKind.RelativeOrAbsolute));
            Path_Photo.Text = System.IO.Path.GetFileName(photo);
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
        string[] email_list = { "@mail.ru", "@yandex.ru", "@gmail.com", "@bk.ru", "@outlook.com" };
        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            var jsonRunner = File.ReadAllText(@"C:\Users\User\Desktop\Lab 15 XAML\Lab 15 XAML\runner.json");
            List<Page4.ClassRunners> list = JsonConvert.DeserializeObject<List<Page4.ClassRunners>>(jsonRunner);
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
            foreach (var item in list)
            {
                if (item.Email.Contains(Email.Text) && Email.Text.Length != 0 && Password.Text.Length != 0 && Password1.Text.Length != 0 && Name1.Text.Length != 0 && Surname.Text.Length != 0 && Country.Text.Length != 0 && DateOfBirth.Text.Length != 0 && Password.Text == Password1.Text && Photo.Source.ToString() != null && Email.Text.Contains('@') && email_list.Contains('@' + Email.Text.Split('@')[1]) && (a != 0 && b != 0 && c != 0))
                {
                    item.Email = Email.Text;
                    item.Password = Password.Text;
                    item.Name = Name1.Text;
                    item.Surname = Surname.Text;
                    item.Gender = Gender.Text;
                    item.DateOfBirth = DateOfBirth.Text;
                    item.TheCountry = Country.Text;
                    item.Photo = Photo.Source.ToString();
                }
                    
                
            }
            this.NavigationService.Navigate(new Page6());
            var convertedJson = JsonConvert.SerializeObject(list, Formatting.Indented);
            File.WriteAllText(@"C:\Users\User\Desktop\Lab 15 XAML\Lab 15 XAML\runner.json", convertedJson);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.NavigationService.Navigate(new Page6());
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
