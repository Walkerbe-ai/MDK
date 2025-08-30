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
using System.IO;
using Microsoft.Win32;
namespace prakt13
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        int i = 1;
        int num;
        public MainWindow()
        {
            InitializeComponent();
        }
        private void btnLoad_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFD = new OpenFileDialog();
            if (openFD.ShowDialog() == true)
            {
                num = Resources.Count - 1;
                this.Resources.Add(num, openFD.FileName);
                File.Move(openFD.FileName, $"C:\\Users\\79991\\OneDrive\\Рабочий стол\\МДК\\lab 13\\prakt13\\Resources\\{num}.jpg");
            }
        }
        private void btnLoad_Click_1(object sender, RoutedEventArgs e)
        {
            if (i >= 2)
            {
                i -= 1;
                imgPicture.Source = new BitmapImage(new Uri($"Resources/{i}.jpg", UriKind.RelativeOrAbsolute));
                if (i >= 5)
                {
                    imgPicture.Source = new BitmapImage(new Uri($"C:\\Users\\79991\\OneDrive\\Рабочий стол\\МДК\\lab 13\\prakt13\\Resources\\{i}.jpg", UriKind.Absolute));
                }
            }
           
        }
        private void btnLoad_Click_2(object sender, RoutedEventArgs e)
        {
            if (i < Resources.Count - 2)
            {
                i += 1;
                imgPicture.Source = new BitmapImage(new Uri($"Resources/{i}.jpg", UriKind.RelativeOrAbsolute));
            }
            if (i <= Resources.Count - 2)
            {
                imgPicture.Source = new BitmapImage(new Uri($"C:\\Users\\79991\\OneDrive\\Рабочий стол\\МДК\\lab 13\\prakt13\\Resources\\{i}.jpg", UriKind.Absolute));
            }
        }
    }
}
