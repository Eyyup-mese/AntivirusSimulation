using System;
using System.IO;
using System.Windows.Forms;

namespace AntivirusSimulation
{
    public partial class Form1 : Form
    {
        string selectedFilePath = "";

        string[] virusSignatures =
        {
            "keylogger",
            "trojan",
            "virus",
            "malware",
            "hack"
        };

        public Form1()
        {
            InitializeComponent();
        }

        private void btnSelectFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Text Files|*.txt|All Files|*.*";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                selectedFilePath = ofd.FileName;
                lblFile.Text = "Seçilen Dosya: " + Path.GetFileName(selectedFilePath);
            }
        }

        private void btnScan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedFilePath))
            {
                MessageBox.Show("Lütfen önce bir dosya seçin.");
                return;
            }

            string content = File.ReadAllText(selectedFilePath).ToLower();
            bool threatFound = false;

            foreach (string signature in virusSignatures)
            {
                if (content.Contains(signature))
                {
                    threatFound = true;
                    txtResult.Text = "⚠️ TEHDİT BULUNDU!\r\nİmza: " + signature;
                    break;
                }
            }

            if (!threatFound)
            {
                txtResult.Text = "✅ Dosya temiz. Herhangi bir tehdit bulunamadı.";
            }
        }
    }
}
