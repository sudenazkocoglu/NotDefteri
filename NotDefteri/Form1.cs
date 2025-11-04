using System;
using System.IO;
using System.Windows.Forms;

namespace BasitNotDefteri
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        string dosyaYolu = "";

        // === DOSYA MENÜSÜ ===
        private void yeniToolStripMenuItem_Click(object sender, EventArgs e)
        {
            txtNot.Clear();
            dosyaYolu = "";
            Text = "Yeni Belge - Basit Not Defteri";
        }

        private void açToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Metin Dosyası|.txt|Tüm Dosyalar|.*";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtNot.Text = File.ReadAllText(ofd.FileName);
                dosyaYolu = ofd.FileName;
                Text = Path.GetFileName(dosyaYolu) + " - Basit Not Defteri";
            }
        }

        private void kaydetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(dosyaYolu))
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Metin Dosyası|.txt|Tüm Dosyalar|.*";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllText(sfd.FileName, txtNot.Text);
                    dosyaYolu = sfd.FileName;
                    Text = Path.GetFileName(dosyaYolu) + " - Basit Not Defteri";
                }
            }
            else
            {
                File.WriteAllText(dosyaYolu, txtNot.Text);
            }
        }

        private void çıkışToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // === DÜZEN MENÜSÜ ===
        private void temizleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            txtNot.Clear();
        }

        private void kopyalaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtNot.SelectedText))
                txtNot.Copy();
        }

        private void yapıştırToolStripMenuItem_Click(object sender, EventArgs e)
        {
            txtNot.Paste();
        }
private void Form1_Load(object sender, EventArgs e)
        {
            txtNot.SelectAll();
        }

        private void txtNot_TextChanged(object sender, EventArgs e)
        {
            txtNot.SelectAll();
        }
    }
}