using System;
using System.IO;
using System.Windows.Forms;

namespace FarManager
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Sol siyahıya C:\ qovluqlarını yükləyirik
            LoadDirectories("C:\\", listBoxLeft);
            // Sağ siyahıya D:\ qovluqlarını yükləyirik (əgər varsa)
            if (Directory.Exists("D:\\"))
                LoadDirectories("D:\\", listBoxRight);
        }

        private void LoadDirectories(string path, ListBox listBox)
        {
            try
            {
                listBox.Items.Clear();
                string[] dirs = Directory.GetDirectories(path);
                foreach (string dir in dirs)
                {
                    listBox.Items.Add(Path.GetFileName(dir));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Xəta: " + ex.Message);
            }
        }

        private void buttonMove_Click(object sender, EventArgs e)
        {
            if (listBoxLeft.SelectedItem != null)
            {
                string item = listBoxLeft.SelectedItem.ToString();
                listBoxRight.Items.Add(item);
                listBoxLeft.Items.Remove(item);
            }
        }

        private void buttonCopy_Click(object sender, EventArgs e)
        {
            if (listBoxLeft.SelectedItem != null)
            {
                string item = listBoxLeft.SelectedItem.ToString();
                if (!listBoxRight.Items.Contains(item))
                    listBoxRight.Items.Add(item);
            }
        }
    }
}
