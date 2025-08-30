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

namespace lab_10
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        
        bool man1 = false;
        bool girl1 = false;
        
        public MainWindow()
        {
            InitializeComponent();
            
            
        }
        private void man(object sender, MouseButtonEventArgs e)
        {
            try
            {
                man1 = true;
                calculate.IsEnabled = false;
                girl1 = false;
                BitmapImage myBitmapImage1 = new BitmapImage();
                myBitmapImage1.BeginInit();
                myBitmapImage1.UriSource = new Uri(@"C:\Users\79991\OneDrive\Рабочий стол\для 10 лабы\полмужской.png", UriKind.Absolute);
                myBitmapImage1.EndInit();
                im3.Source = myBitmapImage1;
                gender.Text = "Пол: Мужской";
            }
            catch
            { }

        }

        private void girl(object sender, MouseButtonEventArgs e)
        {
            try
            {
                girl1 = true;
                man1 = false;
                BitmapImage myBitmapImage1 = new BitmapImage();
                myBitmapImage1.BeginInit();
                myBitmapImage1.UriSource = new Uri(@"C:\Users\79991\OneDrive\Рабочий стол\для 10 лабы\полженский.png", UriKind.Absolute);
                myBitmapImage1.EndInit();
                im3.Source = myBitmapImage1;
                gender.Text = "Пол: Женский";
            }
            catch
            { }
        }

        private void calculate_Click(object sender, RoutedEventArgs e)
        {
            BitmapImage myBitmapImage1 = new BitmapImage();
            myBitmapImage1.BeginInit();
            growth.IsEnabled = true;
            the_weight.IsEnabled = true;
            double the_weight1 = Convert.ToDouble(the_weight.Text);
            double growth1 = Convert.ToDouble(growth.Text);
            try
            {
                bmi.Text = Math.Round((the_weight1 / Math.Pow(growth1, 2)*10000),2).ToString();
                if (Convert.ToDouble(bmi.Text) < 18.5)
                {
                    Health.Text = "Недостаток массы тела";
                    if (girl1 == true)
                        myBitmapImage1.UriSource = new Uri(@"C:\Users\79991\OneDrive\Рабочий стол\для 10 лабы\худая.jpg", UriKind.Absolute);
                    else
                        myBitmapImage1.UriSource = new Uri(@"C:\Users\79991\OneDrive\Рабочий стол\для 10 лабы\худой.jpg", UriKind.Absolute);
                }
                else if (Convert.ToDouble(bmi.Text) < 25)
                {
                    Health.Text = "Вес в норме";
                    if (girl1 == true)
                        myBitmapImage1.UriSource = new Uri(@"C:\Users\79991\OneDrive\Рабочий стол\для 10 лабы\здоровая.png", UriKind.Absolute);
                    else
                        myBitmapImage1.UriSource = new Uri(@"C:\Users\79991\OneDrive\Рабочий стол\для 10 лабы\здоровый.png", UriKind.Absolute);
                }
                else if (Convert.ToDouble(bmi.Text) < 30)
                {
                    Health.Text = "Избыток массы тела";
                    if (girl1 == true)
                        myBitmapImage1.UriSource = new Uri(@"C:\Users\79991\OneDrive\Рабочий стол\для 10 лабы\overweightgirl.png", UriKind.Absolute);
                    else
                        myBitmapImage1.UriSource = new Uri(@"C:\Users\79991\OneDrive\Рабочий стол\для 10 лабы\overweightman.png", UriKind.Absolute);
                }
                else
                {
                    Health.Text = "Ожирение";
                    if (girl1 == true)
                        myBitmapImage1.UriSource = new Uri(@"C:\Users\79991\OneDrive\Рабочий стол\для 10 лабы\obesegirl.png", UriKind.Absolute);
                    else
                        myBitmapImage1.UriSource = new Uri(@"C:\Users\79991\OneDrive\Рабочий стол\для 10 лабы\obeseman.png", UriKind.Absolute);
                }
                myBitmapImage1.EndInit();
                im3.Source = myBitmapImage1;
                value.Value = Convert.ToDouble(bmi.Text);
            }
            catch
            { }
        }

        private void cancel_Click(object sender, RoutedEventArgs e)
        {
            girl1 = false;
            man1 = false;
            growth.Text = "";
            the_weight.Text = "";
            BitmapImage myBitmapImage1 = new BitmapImage();
            myBitmapImage1.BeginInit();
            myBitmapImage1.UriSource = new Uri(@"C:\Users\79991\OneDrive\Рабочий стол\для 10 лабы\вопрос.png", UriKind.Absolute);
            myBitmapImage1.EndInit();
            im3.Source = myBitmapImage1;
            bmi.Text = "";
            gender.Text = "Пол: ";
            value.Value = 1;
            Health.Text = "";

        }

        private void growth_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (growth.Text.Length < 3)
            {
                e.Handled = "0123456789".IndexOf(e.Text) < 0; 
            }
            else growth.IsEnabled = false;
        }

        private void the_weight_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (the_weight.Text.Length < 3)
            {
                e.Handled = "0123456789".IndexOf(e.Text) < 0;
            }
            else the_weight.IsEnabled = false;
        }

        private void Window_MouseMove(object sender, MouseEventArgs e)
        {
            if (growth.Text.Length != 0 && the_weight.Text.Length != 0 && man1 == true || girl1 == true && growth.Text.Length != 0 && the_weight.Text.Length != 0)
            {
                calculate.IsEnabled = true;
            }
            else if (bmi.Text == "не число")
            {
                man1 = false;
                girl1 = false;
            }
            else
                calculate.IsEnabled = false;
            
        }
    }
}
