using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _6_Работа_с_массивами
{
    public partial class Form1 : Form
    {
        int n, m= 0; 
        public Form1()
        {
            InitializeComponent();
        }
        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            char number = e.KeyChar;
            if (!Char.IsDigit(number) && number != 8)
            {
                e.Handled = true;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (textBox1.Text != "" && textBox2.Text != "" && textBox1.Text != "0" && textBox2.Text != "0")
            {
                dataGridView1.Rows.Clear();
                n = Convert.ToInt32(textBox1.Text);
                m = Convert.ToInt32(textBox2.Text);
                dataGridView1.RowCount = n;
                dataGridView1.ColumnCount = m;
                dataGridView2.RowCount = n;
                dataGridView2.ColumnCount = m;
                for (int i = 0; i < m; i++)
                {
                    dataGridView1.Columns[i].Width = 40;
                    dataGridView2.Columns[i].Width = 40;
                }
                

            }
        }
        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            textBox1_TextChanged(sender, e);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1_TextChanged(sender, e);
            Random random = new Random();
            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                for (int j = 0; j < dataGridView1.ColumnCount; j++)
                {
                    dataGridView1.Rows[i].Cells[j].Value = Math.Round(random.Next(-100, 100) + random.NextDouble(), 2);
                    dataGridView2.Rows[i].Cells[j].Value = dataGridView1.Rows[i].Cells[j].Value;
                }
            }

            
        }
        private void button3_Click(object sender, EventArgs e)
        {
            
            if (dataGridView1.RowCount > 0 && dataGridView1.ColumnCount > 0)
            {
                for (int i = dataGridView1.RowCount - 1; i > 0; i--)
                    for (int j = 0; i != j; ++j)
                    {
                        (dataGridView2.Rows[i].Cells[j].Value, dataGridView2.Rows[j].Cells[i].Value) = (dataGridView1.Rows[j].Cells[i].Value, dataGridView1.Rows[i].Cells[j].Value);
                    }
            }

        }
    }
}
