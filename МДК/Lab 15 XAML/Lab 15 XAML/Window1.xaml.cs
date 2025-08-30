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
using System.Windows.Shapes;

namespace Lab_15_XAML
{
    /// <summary>
    /// Логика взаимодействия для Window1.xaml
    /// </summary>
    public partial class Window1 : Window
    {
        DateTime timer = new DateTime(2022, 6, 1, 0, 0, 0);
        public Window1()
        {
            InitializeComponent();
            System.Windows.Threading.DispatcherTimer timer = new System.Windows.Threading.DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer;
            timer.Start();
            window1.WindowStartupLocation = WindowStartupLocation.CenterScreen;
        }
        void Timer(object sender, EventArgs e)
        {

            TimeSpan Time = timer - DateTime.Now;
            timer123.Text = Time.Days + " дней " + Time.Hours + " часов " + Time.Minutes + " минут " + " до старта марафона!";
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow();
            main.Show();
            this.Close();
        }
    }
}
