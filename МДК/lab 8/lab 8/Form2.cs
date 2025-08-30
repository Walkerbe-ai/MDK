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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            Graphik();
        }
        private float Y(float x)
        {
            return (float)(1/Math.Tan(x/3)+Math.Sin(x)/2);
        }
        private void Graphik()
        {
            for (float x = -6; x < 6; x += 0.1f)
            {
                if (x >= -0.2 && x <= 0.2)
                {
                    continue;
                }
                chart1.Series[0].Points.AddXY(x, Y(x));
            }
              
        }
       
        private void pictureBox1_Click(object sender, EventArgs e)
        {

            Pen myWind = new Pen(Color.Black, 2);
            Graphics g = pictureBox1.CreateGraphics();
            int width = pictureBox1.Width;
            int height = pictureBox1.Height;
            width = width / 2;
            height = height / 2;
            g.DrawLine(myWind, new Point(width - 200, height), new Point(width + 200, height));
            g.DrawLine(myWind, new Point(width, height - 200), new Point(width, height + 200));

            PointF[] ptf = new PointF[118];
            int widthX; int heightX;
            double funX, funY;
            double j;

            widthX = pictureBox1.Width;
            heightX = pictureBox1.Height;

            int i = 0;
            for (j = -6; j < 6; j += 0.1)
            {
                if (j <= -0.2 || j >= 0.2)
                {
                    funX = (j * 25) + (int)(widthX / 2);
                    double tmp = Y((float)(j));
                    tmp *= 10;
                    funY = (int)(heightX / 2) - tmp;
                    if (Math.Abs(Y((float)(j))) > 26)
                    {
                        continue;
                    }
                    ptf[i].X = (float)(funX);
                    ptf[i].Y = (float)(funY);
                    i++;
                }
                
            }
            g.DrawLines(Pens.Blue, ptf);
        }
        
    }
}
