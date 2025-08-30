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

namespace TextEdit
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            numericUpDown1.Value = 8;
        }

        private void bFileNew_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
        }

        private void bFileOpen_Click(object sender, EventArgs e)
        {
            if (openFD.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.LoadFile(openFD.FileName, RichTextBoxStreamType.RichText);
                toolStripStatusLabel1.Text = openFD.FileName;
                numericUpDown1.Value = ((decimal)richTextBox1.SelectionFont.Size);
            }
        }

        private void bFileSave_Click(object sender, EventArgs e)
        {
            if (saveFD.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.SaveFile(saveFD.FileName, RichTextBoxStreamType.RichText);
                toolStripStatusLabel1.Text = saveFD.FileName;
            }
        }

        private void bFileClose_Click(object sender, EventArgs e)
        {
            richTextBox1.SaveFile(toolStripStatusLabel1.Text, RichTextBoxStreamType.RichText);
            toolStripStatusLabel1.Text = "Без имени";
            richTextBox1.Clear();
        }

        private void bCut_Click(object sender, EventArgs e)
        {
            Clipboard.SetData(DataFormats.Text, richTextBox1.SelectedText);
            richTextBox1.Text = richTextBox1.Text.Remove(richTextBox1.SelectionStart, richTextBox1.SelectedText.Length);
        }

        private void bCopy_Click(object sender, EventArgs e)
        {
            Clipboard.SetData(DataFormats.Text, richTextBox1.SelectedText);
        }

        private void bPaste_Click(object sender, EventArgs e)
        {
            richTextBox1.Paste();
        }

        private void bHelp_Click(object sender, EventArgs e)
        {
            About form_about = new About();
            form_about.ShowDialog();
        }

        private void создатьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (saveFD.ShowDialog() == DialogResult.OK)
            {
                toolStripStatusLabel1.Text = saveFD.FileName;
            }
        }

        private void открытьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (openFD.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.LoadFile(openFD.FileName, RichTextBoxStreamType.RichText);
                toolStripStatusLabel1.Text = openFD.FileName;
                numericUpDown1.Value = ((decimal)richTextBox1.SelectionFont.Size);
            }
        }

        private void сохранитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.SaveFile(toolStripStatusLabel1.Text, RichTextBoxStreamType.RichText);
        }

        private void сохранитьКакToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (saveFD.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.SaveFile(saveFD.FileName, RichTextBoxStreamType.RichText);
                toolStripStatusLabel1.Text = saveFD.FileName;
            }
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void вырезатьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Clipboard.SetData(DataFormats.Text, richTextBox1.SelectedText);
            richTextBox1.Text = richTextBox1.Text.Remove(richTextBox1.SelectionStart, richTextBox1.SelectedText.Length);
        }

        private void копироватьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Clipboard.SetData(DataFormats.Text, richTextBox1.SelectedText);
        }

        private void вставитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Paste();
        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            About f = new About();
            f.ShowDialog();
        }

        private void pToolBar_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            richTextBox1.SelectionFont = new Font(comboBox1.Text, ((float)numericUpDown1.Value), richTextBox1.Font.Style);
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            richTextBox1.SelectionFont = new Font(richTextBox1.Font.FontFamily, ((float)numericUpDown1.Value), richTextBox1.Font.Style);
        }

        private void bAlignmentL_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectionAlignment = HorizontalAlignment.Left;
        }

        private void bLlignmentC_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectionAlignment = HorizontalAlignment.Center;
        }

        private void bAlignmentR_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectionAlignment = HorizontalAlignment.Right;
        }

        private void bBold_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectionFont = new Font(richTextBox1.SelectionFont, richTextBox1.SelectionFont.Style ^ FontStyle.Bold);
        }

        private void bItalic_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectionFont = new Font(richTextBox1.SelectionFont, richTextBox1.SelectionFont.Style ^ FontStyle.Italic);
        }

        private void bUnderline_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectionFont = new Font(richTextBox1.SelectionFont, richTextBox1.SelectionFont.Style ^ FontStyle.Underline);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!richTextBox1.SelectionBullet)
                richTextBox1.SelectionBullet = true;
            else
                richTextBox1.SelectionBullet = false;
        }
    }
}
