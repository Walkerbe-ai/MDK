using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Lab_15_XAML
{
    /// <summary>
    /// Логика взаимодействия для Window2.xaml
    /// </summary>
    public partial class Page3 : Page
    {
        List<Page4.ClassRunners> list;
        DispatcherTimer timer1;
        public Page3()
        {
            InitializeComponent();
            var runners = File.ReadAllText(@"C:\Users\User\Desktop\Lab 15 XAML\Lab 15 XAML\runner.json");
            list = JsonConvert.DeserializeObject<List<Page4.ClassRunners>>(runners);
            Captcha.Visibility = Visibility.Collapsed;
            cAPTCHA.Visibility = Visibility.Collapsed;

            timer1 = new DispatcherTimer();
            timer1.Interval = TimeSpan.FromSeconds(10);
            timer1.Tick += TimerTickText;
        }

        private void TimerTickText(object sender, EventArgs e)
        {
            Login.IsEnabled = true;
            timer1.Stop();
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {

            this.NavigationService.Navigate(new Page2());
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            this.NavigationService.Navigate(new Page2());
        }
        string st;
        bool check = false;
        int attempt;
        private void Login_Click(object sender, RoutedEventArgs e)
        {
            if (Email.Text == "Akimichi" && Password.Text == "123")
            {
                this.NavigationService.Navigate(new Page6());
            }
            if (attempt == 1)
            {
                Login.IsEnabled = false;
                timer1.Start();
            }
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].Email == Email.Text && list[i].Password == Password.Text)
                {
                    if (cAPTCHA.Text != st && Captcha.Visibility == Visibility.Visible)
                    {
                        break;
                    }
                    attempt = 0;
                    Login.IsEnabled = true;
                    this.NavigationService.Navigate(new Page7());
                    check = false;
                }
                else
                {
                    check = true;
                    attempt = 1;
                }
            }
            st = TextCapth();
            DrawCapth(st);
            if (check && Captcha.Visibility != Visibility.Visible && cAPTCHA.Visibility != Visibility.Visible)
            {
                Captcha.Visibility = Visibility.Visible;
                cAPTCHA.Visibility = Visibility.Visible;
            }
            else if (!check && Captcha.Visibility != Visibility.Collapsed && cAPTCHA.Visibility != Visibility.Collapsed)
            {
                Captcha.Visibility = Visibility.Collapsed;
                cAPTCHA.Visibility = Visibility.Collapsed;
                cAPTCHA.Clear();
            }

        }
        private void DrawCapth(string pwd)
        {
            Random rnd = new();
            System.Drawing.Rectangle rect = new(0, 0, 100, 30);

            // Создаём битмап с нужными размерами и форматом пикселей.
            Bitmap bmp1 = new(50, 20);
            var pen = new System.Drawing.Pen(System.Drawing.Color.White, 3);
            using (Graphics g = Graphics.FromImage(bmp1))
            using (Font font = new("Arial", 12))
            {
                // Заливаем фон нужным цветом.
                g.FillRectangle(System.Drawing.Brushes.White, rect);

                // Выводим текст.
                g.DrawString(pwd, font, System.Drawing.Brushes.Black, rect, StringFormat.GenericTypographic);
                g.DrawLine(pen, rnd.Next(30, 70), rnd.Next(10, 50), rnd.Next(5, 31), rnd.Next(0, 6));
                for (int i = 0; i < 100; i++)
                {
                    g.DrawRectangle(Pens.White, rnd.Next(0, 50), rnd.Next(0, 50), 1, 1); //белая точка
                }
            }
            Captcha.Source = Imaging.CreateBitmapSourceFromHBitmap(bmp1.GetHbitmap(), IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
        }
        private string TextCapth()
        {
            string allowchar = string.Empty;
            allowchar = "A,B,C,D,E,F,G,H,I,J,K,L,M,N,O,P,Q,R,S,T,U,V,W,X,Y,Z";
            allowchar += "a,b,c,d,e,f,g,h,i,j,k,l,m,n,o,p,q,r,s,t,u,v,w,y,z";
            allowchar += "1,2,3,4,5,6,7,8,9,0";
            string[] ar = allowchar.Split(',');
            string pwd = string.Empty;

            Random rnd = new();

            for (int i = 0; i < 4; i++)
            {
                pwd += ar[(rnd.Next(0, ar.Length))];
            }
            return pwd;
        }
    }
}
