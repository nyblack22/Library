using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library
{
    public partial class frmlogin : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-F99H72L;Initial Catalog=LibraryDB;Integrated Security=True");
        public frmlogin()
        {
            
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            con.Open();

            SqlCommand cmd = new SqlCommand("SELECT * FROM Users WHERE username=@u AND password=@p", con);
            cmd.Parameters.AddWithValue("@u", name.Text);
            cmd.Parameters.AddWithValue("@p", pass.Text);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                MessageBox.Show("Login Success");
                MainFrm loginFrm = new MainFrm();
                loginFrm.Show();
                  this.Hide();

            }
            else
            {
                MessageBox.Show("Username or Password Wrong");
            }

            con.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void name_TextChanged(object sender, EventArgs e)
        {

        }

        private void pass_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            pass.PasswordChar = pass.PasswordChar == '*' ? '\0' : '*';
        }

        private void frmlogin_Load(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
