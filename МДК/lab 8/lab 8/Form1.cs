using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab_8
{
    public partial class Form1 : Form
    {
        bool b;
        int x = 100; int y = 180; int x1 = 300;
        int x2 = 210 ; int x3 = 240; int y1 = 180;
        public Form1()
        {
            InitializeComponent();
            Alesha();
        }
        void Alesha()
        {
            SolidBrush g1 = new SolidBrush(Color.Green);
            Bitmap b = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            Graphics g = Graphics.FromImage(b);
            Color с1 = Color.FromArgb(255, 128, 128,128);
            Pen myWind = new Pen(с1, 2);
            g.FillPolygon(g1, new Point[]
            {
                new Point(x1,y), new Point(x, y), 
                new Point(150, 330), new Point(250, 330)
            });
            g.DrawRectangle(myWind, new Rectangle(192, 330, 15, 110)); 
            g.DrawPolygon(myWind, new Point[]
            {
                new Point(315,140), new Point(85, 140),
                new Point(x, y), new Point(x1,y)
            });
            g.DrawPolygon(myWind, new Point[]
            {
                new Point(290,90), new Point(260, 85),
                new Point(x2+15, y1), new Point(x3+15, y1)
            });
            g.DrawPolygon(myWind, new Point[] // нижняя часть трубочки
            {
                new Point(x2,y1), new Point(x3, y1),
                new Point(190, 330), new Point(160, 330)
            });
            g.DrawArc(myWind, 165, 440, 70, 15, new Point(180,250).X, new Point(180,180).Y);
            g.DrawLine(myWind, new Point(165, 447), new Point(235, 447));
            g.DrawArc(myWind, 260, 82, 30, 15, new Point(180, 200).X, new Point(170, 200).Y);
            pictureBox1.Image = b;
            
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (b == true)
            {
                if (timer1.Enabled == true)
                {
                    if (x < 149)
                    {
                        x++; y += 3; x1--;
                        x3--; x2--; y1 += 3;
                    }
                    Alesha();
                }
            }      
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 gfldkg = new Form2();
            gfldkg.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
            if (button2.Enabled == true)
            {
                x = 100; y = 180; x1 = 300;
                x2 = 210; x3 = 240; y1 = 180;
                b = true;
                timer1.Enabled = true;
            }
            
        }
    }
}
