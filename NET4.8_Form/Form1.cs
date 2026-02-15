using Core;
using System;
using System.Windows.Forms;
using System.Drawing;
using System.Collections.Generic;
using System.Diagnostics;

namespace NET4_8__Form
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CustomizeDataGridView();

            List<NetworkProfile> profiles = Network.GetAllNetworkProfiles();
            dgvNetworkProfiles.DataSource = profiles;

            dgvNetworkProfiles.Columns[3].Visible = false;
            dgvNetworkProfiles.Columns[4].HeaderText = "Visibility";
            ClientSize = new Size(dgvNetworkProfiles.PreferredSize.Width, ClientSize.Height);

            dgvNetworkProfiles.ClearSelection();
        }

        private void CustomizeDataGridView()
        {
            dgvNetworkProfiles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvNetworkProfiles.RowTemplate.Height = 60;

            dgvNetworkProfiles.RowHeadersVisible = false;
            dgvNetworkProfiles.EnableHeadersVisualStyles = false;

            dgvNetworkProfiles.Font = new Font(dgvNetworkProfiles.Font.FontFamily, 20);

            dgvNetworkProfiles.GridColor = BackColor;
            dgvNetworkProfiles.ForeColor = Color.DodgerBlue;
            dgvNetworkProfiles.BackgroundColor = BackColor;

            dgvNetworkProfiles.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvNetworkProfiles.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;


            dgvNetworkProfiles.ColumnHeadersDefaultCellStyle.BackColor = BackColor;
            dgvNetworkProfiles.ColumnHeadersDefaultCellStyle.ForeColor = Color.DeepPink;

            dgvNetworkProfiles.RowHeadersDefaultCellStyle.BackColor = BackColor;
            dgvNetworkProfiles.RowHeadersDefaultCellStyle.ForeColor = Color.DodgerBlue;

            dgvNetworkProfiles.RowsDefaultCellStyle.BackColor = BackColor;
            dgvNetworkProfiles.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(1, 3, 70);
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            this.Activate();
        }

        private void pictureBox1_VisibleChanged(object sender, EventArgs e)
        {
            if (!pictureBox1.Visible)
                pictureBox1.Image?.Dispose();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            panel1.Hide();
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string Password = (string)dgvNetworkProfiles.CurrentCell.Value;

            Password = Password.Trim();

            if (!string.IsNullOrEmpty(Password))
            {
                Clipboard.SetText(Password);
                MessageBox.Show("Copied To Clipboard", "Success");
            }
        }

        private void qRToolStripMenuItem_Click(object sender, EventArgs e)
        {
            pictureBox1.Image?.Dispose();

            string SSID = (string)dgvNetworkProfiles.CurrentRow.Cells[0].Value;

            SSID = SSID.Trim();

            NetworkProfile profile = Network.GetNetworkProfile(SSID);

            pictureBox1.Image = QrHelper.GenerateQRImage(profile);

            panel1.Size = ClientSize;
            panel1.Location = dgvNetworkProfiles.Location;

            panel1.Show();
        }

        private void contextMenuStrip1_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            int columnIndex = dgvNetworkProfiles.CurrentCell.ColumnIndex;

            e.Cancel = columnIndex != 0 && columnIndex != 1;

            qRToolStripMenuItem.Visible = !(columnIndex == 1);
        }

        private void llbDevelopedBy_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "https://github.com/mos2afa",
                UseShellExecute = true
            });
        }
    }
}
