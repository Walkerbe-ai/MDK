using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.IO;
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
using Newtonsoft.Json;

namespace Lab_15_XAML
{
    /// <summary>
    /// Логика взаимодействия для Page1.xaml
    /// </summary>
    public partial class Page1 : Page
    {
        DateTime timer = new DateTime(2022, 6, 1, 0, 0, 0);
        public Page1()
        {
            InitializeComponent();
            System.Windows.Threading.DispatcherTimer timer = new System.Windows.Threading.DispatcherTimer();
            timer.Tick += Timer;
            timer.Start();
            


        }
        void Timer(object sender, EventArgs e)
        {


            var culture = CultureInfo.CreateSpecificCulture("ru-RU");
            Text_for_timer_start.Text = DateTime.Now.ToString("dddd d MMMM yyyy");

            TimeSpan Time = timer - DateTime.Now;
            string days = "";
            string hours = "";
            string minutes = "";
            int i = Time.Days;
            int j = Time.Hours;
            int z = Time.Minutes;
            if (i == 0 || i >= 5 && i < 20 || i >= 25 && i < 31)
            {
                days = " дней ";
            }
            else if (i == 1 || i == 21 || i == 31)
            {
                days = " день ";
            }
            else
            {
                days = " дня ";
            }

            if (j == 1 || j == 21)
            {
                hours = " час ";
            }
            else if (j >= 2 && j <= 4 || j >= 22 && j <= 24)
            {
                hours = " часа ";
            }
            else
            {
                hours = " часов ";
            }

            if (z == 1 || z == 21 || z == 31 || z == 41 || z == 51)
            {
                minutes = " минута ";
            }
            else if (z >= 2 && z <= 4 || z >= 22 && z <= 24 || z >= 32 && z <= 34 || z >= 42 && z <= 44 || z >= 52 && z <= 54)
            {
                minutes = " минуты ";
            }
            else
            {
                minutes = " минут ";
            }
            //timer123.Text = Time.Days + days + Time.Hours + hours + Time.Minutes + minutes + " до старта марафона!";
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {

            this.NavigationService.Navigate(new Page3());
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.NavigationService.Navigate(new Page2());

        }

    }
}
