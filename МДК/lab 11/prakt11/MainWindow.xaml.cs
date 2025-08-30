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

namespace lab_11
{
    public partial class MainWindow : Window
    {
        int n = 0, shag = 0;
        Kletka[,] kl;
        System.Windows.Threading.DispatcherTimer timer = new System.Windows.Threading.DispatcherTimer();
        public MainWindow()
        {
            InitializeComponent();
            timer.Tick += new EventHandler(timerTick);
            timer.Interval = new TimeSpan(0, 0, 0,3);
        }
        private void timerTick(object sender, EventArgs e)
        {
            DrawG();
            shag++;
            Spisok();
            Step();
        } 
        private void DrawG()
        {
            unigr.Children.Clear();
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    kl[i, j].InitStatus();
                    Rectangle r = new Rectangle();
                    r.Fill = kl[i, j].Col;
                    unigr.Children.Add(r);
                }
            }
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            txtB.IsEnabled = true;
            if (txtB.Text != "" && txtB.Text != "0" && txtB.Text != "00" && txtB.Text != "000")
            {
                n = int.Parse(txtB.Text);
                unigr.Rows = n;
                unigr.Columns = n;
                kl = new Kletka[n, n];
                for (int i = 0; i < n; i++)
                    for (int j = 0; j < n; j++)
                    {
                        kl[i, j] = new Kletka(i, j);
                        Rectangle r = new Rectangle();
                        r.Fill = Brushes.Green;
                        unigr.Children.Add(r);
                    }
                timer.Start();
                kl[n / 2, n / 2].St = Status.Zarag;
                kl[n / 2, n / 2].Kol = 1;
            }
        }
        private void Step()
        {
            Random rnd = new Random();
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (kl[i, j].St == Status.Zarag)
                    {
                        bool f = false;
                        for (int v = -1; v < 2; v++)
                            for (int z = -1; z < 2; z++)
                            {
                                int ver = rnd.Next(2);
                                if (ver == 1 && !f)
                                {
                                    if (i + v >= 0 && j + z >= 0 && i + v < n && j + z < n && kl[i + v, j + z].St == Status.Zdorov && kl[i, j].Kol != 1)
                                    {
                                        kl[i + v, j + z].St = Status.Zarag;
                                        kl[i + v, j + z].Kol++;
                                        f = true;
                                    }
                                }
                            }
                        kl[i, j].Kol++;
                    }
                    if (kl[i, j].St == Status.Nevosp)
                    {
                        kl[i, j].Kol++;
                    }
                }
            }

        }
        public void Spisok()
        {
            int k1 = 0, k2 = 0, k3 = 0;
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                {
                    if (kl[i, j].St == Status.Zarag)
                        k1++;
                    if (kl[i, j].St == Status.Nevosp)
                        k2++;
                    if (kl[i, j].St == Status.Zdorov)
                        k3++;
                }
            lstB.Items.Add("Шаг: " + shag.ToString());
            lstB.Items.Add("Зараженных: " + k1.ToString());
            lstB.Items.Add("Невосприимчивых: " + k2.ToString());
            lstB.Items.Add("Здоровых - " + k3.ToString());
            lstB.Items.Add("");
            if (k3 == n * n)
                timer.Stop();
        }
        enum Status
        {
            Zarag, Zdorov, Nevosp
        }

        private void txtB_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (txtB.Text.Length < 3)
            {
                e.Handled = "0123456789".IndexOf(e.Text) < 0;
            }
            else txtB.IsEnabled = false;
        }

        class Kletka
        {
            Status st;
            int x, y;
            int kol;
            SolidColorBrush col;
            public Status St
            {
                get { return st; }
                set { st = value; }
            }
            public SolidColorBrush Col
            {
                get { return col; }
                set { col = value; }
            }
            public int X { get { return x; } set { x = value; } }
            public int Y { get { return y; } set { y = value; } }
            public int Kol { get { return kol; } set { kol = value; } }
            public Kletka(int x, int y)
            {
                Kol = 0;
                St = Status.Zdorov;
                X = x;
                Y = y;
                Col = Brushes.Green;
            }
            public void InitStatus()
            {
                if (Kol == 0 || kol == 14) 
                {
                    St = Status.Zdorov;
                    Col = Brushes.Green;
                    Kol = 0;
                }
                else if (kol > 6 && Kol < 14) 
                {
                    St = Status.Nevosp;
                    Col = Brushes.Yellow;

                }
                else if (kol < 6)
                {
                    St = Status.Zarag;
                    Col = Brushes.Red;
                }
            }
        }
    }
}