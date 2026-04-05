using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library
{
    public partial class MainFrm : Form
    {
        public MainFrm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void dashboard_btn_Click(object sender, EventArgs e)
        {
            dashboard1.Visible = true;
            addBooks1.Visible = false;
            iseuedBook1.Visible = false;
            returnbooks1.Visible = false;
        }

        private void addbooks_btn_Click(object sender, EventArgs e)
        {
            addBooks1.Visible = true;
            dashboard1.Visible = false;
            iseuedBook1.Visible = false;
            returnbooks1.Visible = false;

        }

        private void issuebooks_btn_Click(object sender, EventArgs e)
        {
            iseuedBook1.Visible = true;
            dashboard1.Visible = false;
            addBooks1.Visible = false;
            returnbooks1.Visible = false;
        }

        private void returnbooks_btn_Click(object sender, EventArgs e)
        {
            returnbooks1.Visible = true;
            dashboard1.Visible = false;
            addBooks1.Visible = false;
            iseuedBook1.Visible = false;
        }

        private void iseuedBook1_Load(object sender, EventArgs e)
        {

        }

        private void backgroundWorker2_DoWork(object sender, DoWorkEventArgs e)
        {

        }

        private void MainFrm_Load(object sender, EventArgs e)
        {
            
        }

        private void dashboard2_Load(object sender, EventArgs e)
        {

        }

        private void returnbooks1_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
