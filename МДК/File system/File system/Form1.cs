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

namespace File_system
{
    public partial class Form1 : Form
    {
        string path = "";
        public Form1()
        {
            InitializeComponent();
            treeView1.BeforeExpand += treeView1_BeforeExpand;
            FillDriveNodes();
        }
        void treeView1_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            e.Node.Nodes.Clear();
            string[] dirs;
            string[] files;
            try
            {
                if (Directory.Exists(e.Node.FullPath))
                {
                    dirs = Directory.GetDirectories(e.Node.FullPath);
                    if (dirs.Length != 0)
                    {
                        for (int i = 0; i < dirs.Length; i++)
                        {

                            TreeNode dirNode = new TreeNode(new DirectoryInfo(dirs[i]).Name);
                            FillTreeNode(dirNode, dirs[i]);
                            e.Node.Nodes.Add(dirNode);
                        }
                    }
                    
                }
                files = Directory.GetFiles(e.Node.FullPath);
                if (files.Length != 0)
                {
                    for (int i = 0; i < files.Length; i++)
                    {
                        if (File.Exists(files[i]))
                        {
                            TreeNode dirNode = new TreeNode(new DirectoryInfo(files[i]).Name);
                            FillTreeNode(dirNode, files[i]);
                            e.Node.Nodes.Add(dirNode);
                        }
                    }
                }
            }
            catch (Exception) { }
        }
        private void FillDriveNodes()
        {
            try
            {
                foreach (DriveInfo drive in DriveInfo.GetDrives())
                {
                    TreeNode driveNode = new TreeNode { Text = drive.Name };
                    FillTreeNode(driveNode, drive.Name);
                    treeView1.Nodes.Add(driveNode);
                }
            }
            catch (Exception) { }
        }
        private void FillTreeNode(TreeNode driveNode, string path)
        {
            try
            {
                string[] files = Directory.GetFiles(path);
                string[] dirs = Directory.GetDirectories(path);
                foreach (string s in dirs)
                {
                    TreeNode dirNode = new TreeNode();
                    dirNode.Text = s.Remove(0, s.LastIndexOf("\\") + 1);
                    driveNode.Nodes.Add(dirNode);
                }
                foreach (string s in files)
                {
                    TreeNode dirNode = new TreeNode();
                    dirNode.Text = s.Remove(0, s.LastIndexOf("\\") + 1);
                    driveNode.Nodes.Add(dirNode);
                }
            }
            catch (Exception) { }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            try
            { 
              System.Diagnostics.Process.Start(path);
            }
            catch (Exception) { }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            listView1.Clear();
            string b = treeView1.SelectedNode.FullPath;
            string[] files = Directory.GetFiles(b); // все файлы выбранного дерева
            string j = textBox1.Text;
            if (textBox1.Text.StartsWith("*"))
            {
                j = j.Replace("*", "");
                for (int i = 0; i < files.Length; i++)
                {
                    if (files[i].Contains(j))
                    {
                        listView1.Items.Add(files[i]);
                       
                    }
                }
                
            }
            else
            {
                if (File.Exists(b + "\\" + textBox1.Text))
                {
                    listView1.Items.Add(b + "\\" + textBox1.Text);
                   
                }
            }
        }

        private void listView1_Click(object sender, EventArgs e)
        {
            path = listView1.SelectedItems[0].Text;
        }
    }
}
