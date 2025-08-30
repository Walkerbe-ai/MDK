using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Drawing.Drawing2D;

namespace animation
{
    public partial class Form1 : Form
    {
        int x = 450, y = 450, r = 10, rad = 200;
        double alf = 0;
        public Form1()
        {
            InitializeComponent();
            Risunok();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            alf++;
            x = 450 + (int)(rad * Math.Cos(Math.PI * alf / 180));
            y = 450 + (int)(rad * Math.Sin(Math.PI * alf / 180));
            Risunok();
        }

        class Planets
        {
            protected string name;
            protected int x,y, radius, rad;
            protected Color colorplan1, colorplan2;
            public Planets(string name, int radius, int x, int y,int rad, Color colorplan1, Color colorplan2)
            {
                this.name = name;
                this.radius = radius;
                this.x = x;
                this.y = y;
                this.rad = rad;
                this.colorplan1 = colorplan1;
                this.colorplan2 = colorplan2;
            }
            public virtual void Drawing(Graphics g, Brush b, Font f)
            {
                Point p1 = new Point(x - radius, y - radius);
                Point p2 = new Point(x + radius, y + radius);
                Brush b3 = new LinearGradientBrush(p1, p2, colorplan1, colorplan2);
                g.FillEllipse(b3, x - radius, y - radius, 2 * radius, 2 * radius);
                Brush b2 = new SolidBrush(Color.White);
                g.DrawString(name, f, b2, x - 0.5f * radius, y - 1.5f * radius);

            }
        }
        private void Risunok()
        {
            
            Bitmap bm = new Bitmap("C:\\Users\\79991\\OneDrive\\Рабочий стол\\космостарс.jpg");
            bm.MakeTransparent();
            Graphics g = Graphics.FromImage(bm);
            Brush b = null;
            Planets sun = new Planets("Солнце", 100, 500, 500, 0, Color.Yellow, Color.FromArgb(100, 100, 255, 150));
            sun.Drawing(g, b, Font);
            Planets merc = new Planets("Меркурий", r, x, y, rad, Color.Gray, Color.FromArgb(100,100,255,150));
            merc.Drawing(g, b, Font);
            Planets venera = new Planets("Венера", r+10, x+20 ,y+20, rad+30, Color.Orange, Color.FromArgb(100, 100, 255, 150));
            venera.Drawing(g, b, Font);
            Planets zemlya = new Planets("Земля", r + 20, x + 50, y + 50, rad + 40, Color.Blue, Color.FromArgb(100, 100, 255, 150));
            zemlya.Drawing(g, b, Font);
            Planets youpiter = new Planets("Юпитер", r + 30, x + 80, y + 80, rad + 50, Color.Orange, Color.FromArgb(40, 20, 45, 255));
            youpiter.Drawing(g, b, Font);
            pictureBox1.Image = bm;
        }

    }
}
