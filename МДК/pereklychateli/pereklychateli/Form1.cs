using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pereklychateli
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (checkBox1.Checked)
                {
                    int k = Convert.ToInt32(textBox1.Text);
                    int k1 = k / 4;
                    int k2 = k % 4;
                    Result1.Text = $"{k} = {k1} * 4 + {k2}";
                }
                else
                {
                    Result1.Text = "";
                }
            }
            catch
            {
                MessageBox.Show("Введите число!");
            }

        }
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {               
                double k = Convert.ToInt32(textBox1.Text);
                Result1.Text = (k % 4).ToString();   
            }
            catch
            {
                MessageBox.Show("Введите число!");
            }
        }
        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (checkBox2.Checked)
                {
                    int k = Convert.ToInt32(textBox1.Text);
                    int k1 = k / 4;
                    int k2 = k % 4;
                    Result1.Text = $"{k} = {k1} * 4 + {k2}";
                }
                else
                {
                    Result1.Text = "";
                }
            }
            catch
            {
                MessageBox.Show("Введите число!");
            }
        }
        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (checkBox3.Checked)
                {
                    int k = Convert.ToInt32(textBox1.Text);
                    int k1 = k / 4;
                    int k2 = k % 4;
                    Result1.Text = $"{k} = {k1} * 4 + {k2}";
                }
                else
                {
                    Result1.Text = "";
                }
            }
            catch
            {
                MessageBox.Show("Введите число!");
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                double k = Convert.ToInt32(textBox2.Text);
                Result2.Text = (k % 4).ToString();
            }
            catch
            {
                MessageBox.Show("Введите число!");
            }
        }
        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (radioButton1.Checked)
                {
                    int k = Convert.ToInt32(textBox2.Text);
                    int k1 = k / 4;
                    int k2 = k % 4;
                    Result2.Text = $"{k} = {k1} * 4 + {k2}";
                }
                else
                {
                    Result1.Text = "";
                }
            }
            catch
            {
                MessageBox.Show("Введите число!");
            }

        }
        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (radioButton2.Checked)
                {
                    int k = Convert.ToInt32(textBox2.Text);
                    int k1 = k / 4;
                    int k2 = k % 4;
                    Result2.Text = $"{k} = {k1} * 4 + {k2}";
                }
                else
                {
                    Result1.Text = "";
                }
            }
            catch
            {
                MessageBox.Show("Введите число!");
            }
        }
        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (radioButton3.Checked)
                {
                    int k = Convert.ToInt32(textBox2.Text);
                    int k1 = k / 4;
                    int k2 = k % 4;
                    Result2.Text = $"{k} = {k1} * 4 + {k2}";
                }
                else
                {
                    Result1.Text = "";
                }
            }
            catch
            {
                MessageBox.Show("Введите число!");
            }

        }
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                int k = Convert.ToInt32(textBox3.Text);
                int k1 = k / 4;
                int k2 = k % 4;
                switch (listBox1.SelectedIndex)
                {
                    case 0:
                        MessageBox.Show($"{k} = {k1} * 4");
                        break;
                    case 1:
                        MessageBox.Show($"{k} = {k1} * 4 + {k2}");
                        break;
                    case 2:
                        MessageBox.Show($"{k} = {k1} * 4 + {k2}");
                        break;
                    case 3:
                        MessageBox.Show($"{k} = {k1} * 4 + {k2}");
                        break;

                }
            }
            catch
            {
                MessageBox.Show("Введите число!");
            }

        }
        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                double k = Convert.ToInt32(textBox3.Text);
                Result3.Text = (k % 4).ToString();
            }
            catch
            {
                MessageBox.Show("Введите число!");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                double k = Convert.ToInt32(textBox4.Text);
                Result4.Text = (k % 4).ToString();
            }
            catch
            {
                MessageBox.Show("Введите число!");
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                int k = Convert.ToInt32(textBox4.Text);
                int k1 = k / 4;
                int k2 = k % 4;
                switch (comboBox1.SelectedIndex)
                {
                    case 0:
                        MessageBox.Show($"{k} = {k1} * 4");
                        break;
                    case 1:
                        MessageBox.Show($"{k} = {k1} * 4 + {k2}");
                        break;
                    case 2:
                        MessageBox.Show($"{k} = {k1} * 4 + {k2}");
                        break;
                    case 3:
                        MessageBox.Show($"{k} = {k1} * 4 + {k2}");
                        break;

                }
            }
            catch
            {
                MessageBox.Show("Введите число!");
            }
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (checkBox4.Checked)
                {
                    int k = Convert.ToInt32(textBox1.Text);
                    int k1 = k / 4;
                    Result1.Text = $"{k} = {k1} * 4";
                }
                else
                {
                    Result1.Text = "";
                }
            }
            catch
            {
                MessageBox.Show("Введите число!");
            }
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton4.Checked)
            {
                int k = Convert.ToInt32(textBox2.Text);
                int k1 = k / 4;
                Result2.Text = $"{k} = {k1} * 4";
            }
            else
            {
                Result1.Text = "";
            }
        }
    }
}
