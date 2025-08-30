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
using Microsoft.Win32;
using System.Windows.Threading;
namespace prakt14commands
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        bool flag = false;
        bool flag1 = true;
        bool flag2 = false;
        bool flag3 = false;
        public MainWindow()
        {
            InitializeComponent();
            WindowState = WindowState.Maximized;
            DispatcherTimer timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += timer_Tick;
            timer.Start();
           
        }
        void timer_Tick(object sender, EventArgs e)
        {
            if (Mplay.Source != null)
            {
                if (Mplay.NaturalDuration.HasTimeSpan) // если идет видос
                {
                    Slider.Maximum = Mplay.NaturalDuration.TimeSpan.TotalSeconds; // реальное время слайдера
                    Slider.Value = Mplay.Position.TotalSeconds; // позиция слайдера
                }
            }
            if (Slider.Value == Slider.Maximum) // как закончился видос, перейти вначало 
            {
                flag1 = true;
                Slider.Value = Slider.Minimum;
            }
        }
        private void OpenFile_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            string FilePath = "";
            OpenFileDialog openFileDialog = new OpenFileDialog();
            if (openFileDialog.ShowDialog() == true)
            {
                FilePath = openFileDialog.FileName;
                Mplay.Source = new Uri(FilePath, UriKind.RelativeOrAbsolute);
                flag = true;
            }
        }
        private void Drag(object sender, MouseEventArgs e)
        {
            TimeSpan time = new TimeSpan(0, 0, Convert.ToInt32(Math.Round(Slider.Value)));
            Mplay.Position = time;
        }
        private void Info_Click(object sender, RoutedEventArgs e)
        {
            Window1 w = new Window1();
            w.Show();
        }
        private void CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            if (flag == true && flag3 == true)
                e.CanExecute = Mplay.Source != null;
        }
        private void CanExecutePlay(object sender, CanExecuteRoutedEventArgs e)
        {
            if (flag == true)
                e.CanExecute = (flag1 == true);
        }
        private void Play_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            Mplay.Play();
            flag1 = false;
            flag2 = true;
            flag3 = true;
        }
        private void CanExecutePause(object sender, CanExecuteRoutedEventArgs e)
        {
            if (flag == true)
                e.CanExecute = (flag2 == true);
        }
        private void Pause_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            Mplay.Pause();
            flag1 = true;
            flag2 = false;
        }
        private void Stop_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            Mplay.Stop();
            flag1 = true;
        }
        private void CanExecute1(object sender, CanExecuteRoutedEventArgs e)
        {
            if (flag == true && flag3 == true)
                e.CanExecute = (Mplay.Source != null) && (Mplay.Volume >= 0 && Mplay.Volume <= 0.9);
        }
        private void Increase_Executed(object sender, ExecutedRoutedEventArgs e)
        {
                Mplay.Volume += 0.1;
        }
        private void CanExecute2(object sender, CanExecuteRoutedEventArgs e)
        {
            if (flag == true && flag3 == true)
                e.CanExecute = (Mplay.Source != null) && ((Mplay.Volume >= 0.1 && Mplay.Volume <= 1));
        }
        private void Decrease_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            Mplay.Volume -= 0.1;
        }

        private void Slider_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            Slider.Width = 1920;
        }
    }
}
