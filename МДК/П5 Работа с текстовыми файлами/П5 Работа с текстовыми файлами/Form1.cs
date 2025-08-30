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

namespace П5_Работа_с_текстовыми_файлами
{
    public partial class Form1 : Form
    {
        string path;
        int cyrillicCount = 0;
        int latinCount = 0;
        string res = string.Empty;
        public Form1()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                dataGridView1.Rows.Clear(); // очищаем строки в датегрид
                dataGridView1.ColumnCount = 0; // присваиваем кол-во столбцов 0(тоже как очистка)
                if (openFileDialog1.ShowDialog() == DialogResult.OK) // если нажали на диалоговое окно
                {
                    path = openFileDialog1.FileName; // открываем файл
                }
                string[] s1 = File.ReadAllText(path).Split(';'); // записываем в массив строк строки из файла отделенные ;
                string[] s = s1[0].Split(); // разделяем первую строку
                List<char> s3 = new List<char>(); // создаем массив(лист) символов
                using (StreamReader j = new StreamReader(path)) // считываем файл 
                {
                    string[] s5 = j.ReadToEnd().Split(); // создаем массив и читаем до конца и разделяем сплитом
                    for (int i = 0; i < s5.Length; i++)  // цикл по длине массива выше
                    {
                        foreach (char item in s5[i]) // перебираем каждый символ массива
                        {
                            s3.Add(item); // добавляем в лист
                        }
                    }
                }
                for (int i = 0; i < s.Length; i++) // цикл по длине 1 строки
                {
                    DataGridViewTextBoxColumn a = new DataGridViewTextBoxColumn(); // ячейки
                    a.HeaderText = s[i]; // передаем ячейкам наши названия
                    a.Name = s[i]; // передаем столбцам наши названия
                    dataGridView1.Columns.AddRange(a); // добавляем диапозон столбцов в нашу коллекцию
                }
                for (int i = 1; i < s1.Length; i++) // цикл по длине самому изначальному массиву строк
                {
                    dataGridView1.Rows.Add(s1[i].Split('\t')); // добавляем их в нашу коллекцию , разделяя 4 пробелами
                }
                this.Text = path; // название формы меняется на путь по которому находится выбранный файл
                foreach(char i in s3) // перебираем символы в нашем листе
                {
                    if (((int)i >= 'а' && (int)i <= 'я') || ((int)i >= 'А' && (int)i <= 'Я'))
                        cyrillicCount++; 

                    if (((int)i >= 'a' && (int)i <= 'z') || ((int)i >= 'A' && (int)i <= 'Z'))
                        latinCount++;
                }
                if (cyrillicCount > latinCount)
                    res = "Кириллицы больше";

                if (cyrillicCount < latinCount)
                    res = "Латиницы больше";

                if (cyrillicCount == latinCount)
                    res = "Одинаково";
                label1.Text = res;
                label2.Text += cyrillicCount;
                label3.Text += latinCount;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
