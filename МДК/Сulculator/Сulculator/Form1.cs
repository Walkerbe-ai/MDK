using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Сulculator
{
    public partial class Form1 : Form
    {
        double value = 0;
        String operation = "";
        bool operation_pressed = false;
        double K = 0;
        public Form1()
        {
            InitializeComponent();
        }
        private void button_Click_Click(object sender, EventArgs e)
        {
            if ((result.Text == "0") || (operation_pressed))
                result.Clear();
            Button b = (Button)sender;
            result.Text += b.Text;
            operation_pressed = false;
            equation.Text = value + " " + operation;
        }
        private void button8_Click(object sender, EventArgs e)
        {
            result.Text = "0";
        }
        private void button3_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            result.Text += b.Text;
        }
        private void operator_click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            operation = b.Text;
            value = Double.Parse(result.Text);
            operation_pressed = true;
        }
        private void button4_Click(object sender, EventArgs e)
        {
            equation.Text = "";
            switch (operation)
            {
                case "+":
                    result.Text = (value + Double.Parse(result.Text)).ToString();
                    break;
                case "-":
                    result.Text = (value - Double.Parse(result.Text)).ToString();
                    break;
                case "*":
                    result.Text = (value * Double.Parse(result.Text)).ToString();
                    break;
                case "/":
                    if (Double.Parse(result.Text) != 0)
                    {
                        result.Text = (value / Double.Parse(result.Text)).ToString();
                    }
                    else
                    {
                        result.Text = "Деление на ноль невозможно";
                    }
                    break;
                case "x^y":
                    result.Text = Math.Pow(value, Double.Parse(result.Text)).ToString();
                    break;
                default:
                    break;
            }
        }
        private void button13_Click(object sender, EventArgs e)
        {
            result.Text = "0";
            value = 0;
        }
        private void button17_Click(object sender, EventArgs e)
        {
            if (result.Text.Length > 0)
            {
                result.Text = result.Text.Substring(0, result.Text.Length - 1);
            }
        }
        private void button14_Click(object sender, EventArgs e)
        {
            if (result.Text.Length > 0)
            {
                result.Text = (-1 * Int32.Parse(result.Text)).ToString();
            }
        }
        private void button9_Click(object sender, EventArgs e)
        {
            if (result.Text.Length > 0)
            {
                result.Text = Math.Sin(Int32.Parse(result.Text)).ToString();
            }
        }
        private void button5_Click(object sender, EventArgs e)
        {
            if (result.Text.Length > 0)
            {
                result.Text = Math.Cos(Int32.Parse(result.Text)).ToString();
            }
        }
        private void button6_Click(object sender, EventArgs e)
        {
            if (result.Text.Length > 0)
            {
                result.Text = Math.Sqrt(Int32.Parse(result.Text)).ToString();
            }
        }
        private void button10_Click(object sender, EventArgs e)
        {
            if (result.Text.Length > 0)
            {
                result.Text = (1/Double.Parse(result.Text)).ToString();
            }
        }
        private void button30_Click(object sender, EventArgs e)
        {
            K = 0;
        }
        private void button29_Click(object sender, EventArgs e)
        {
            result.Text = K.ToString();
        }
        private void button28_Click(object sender, EventArgs e)
        {
            try
            {
                K += Convert.ToDouble(result.Text);
            }
            catch
            {
                result.Text = "Неверные данные";
            }
        }
        private void button7_Click(object sender, EventArgs e)
        {
            try
            {
                K -= Convert.ToDouble(result.Text);
            }
            catch
            {
                result.Text = "Неверные данные";
            }
        }
    }
}