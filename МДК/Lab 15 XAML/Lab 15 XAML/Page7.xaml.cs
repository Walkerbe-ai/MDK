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
    /// Логика взаимодействия для Page7.xaml
    /// </summary>
    public partial class Page7 : Page
    {
        List<Page4.ClassRunners> list;
        string jsonRunner;
        public Page7()
        {
            InitializeComponent();
            jsonRunner = File.ReadAllText(@"C:\Users\User\Desktop\Lab 15 XAML\Lab 15 XAML\runner.json");
            list = JsonConvert.DeserializeObject<List<Page4.ClassRunners>>(jsonRunner);

            Count_User.Content = $"Всего пользователей: {list.Count}";
            listView.ItemsSource = list;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (Search.Text.Length != 0)
            {
                List<Page4.ClassRunners> list2 = JsonConvert.DeserializeObject<List<Page4.ClassRunners>>(jsonRunner);
                list2.Clear();
                foreach (var item in list)
                {
                    if (item.Name.ToLower().Contains(Search.Text.ToLower()) || item.Surname.ToLower().Contains(Search.Text.ToLower()) || item.Email.ToLower().Contains(Search.Text.ToLower()))
                    {
                        list2.Add(item);
                    }
                }
                Count_User.Content = $"Всего пользователей: {list2.Count} из {list.Count}";
                listView.ItemsSource = list2;
            }
            else if (Search.Text.Length == 0)
            {
                var jsonRunner = File.ReadAllText(@"C:\Users\User\Desktop\Lab 15 XAML\Lab 15 XAML\runner.json");
                List<Page4.ClassRunners> list = JsonConvert.DeserializeObject<List<Page4.ClassRunners>>(jsonRunner);
                Count_User.Content = $"Всего пользователей: {list.Count}";
                listView.ItemsSource = list;
                listView.UpdateLayout();
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            this.NavigationService.Navigate(new Page1());
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            this.NavigationService.Navigate(new Page3());
        }
    }
}
