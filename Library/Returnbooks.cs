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
using System.Xml.Linq;

namespace Library
{
    public partial class Returnbooks : UserControl
    {
        SqlConnection con = new SqlConnection(@"Data Source=.;Initial Catalog=LibraryDB;Integrated Security=True");
        public Returnbooks()
        {

            InitializeComponent();
        }
        public void LoadData()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM IssuedBooks", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Returnbooks_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void cl_returnbooks_btn_Click(object sender, EventArgs e)
        {
            id.Clear();
            txtName.Clear();
            txtContact.Clear();
            txtEmail.Clear();
            txtBookTitle.Clear();
            txtAuthor.Clear();
            txtIssued.Clear();
            comboStatus.Text = "";
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            id.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            txtName.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            txtContact.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            txtEmail.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            txtBookTitle.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
            txtAuthor.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();
            txtIssued.Text = dataGridView1.CurrentRow.Cells[6].Value.ToString();
            comboStatus.Text = dataGridView1.CurrentRow.Cells[7].Value.ToString();
        }

        private void re_returnbooks_btn_Click(object sender, EventArgs e)
        {
             con.Open();

          
            SqlCommand cmd = new SqlCommand(
                "UPDATE IssuedBooks SET Status='Returned' WHERE IssuedID=@IssuedID", con);
            cmd.Parameters.AddWithValue("@IssuedID", id.Text);
            cmd.ExecuteNonQuery();

            SqlCommand cmdUpdateBook = new SqlCommand(
                "UPDATE Books SET Status='Available' WHERE BookName=@BookTitle", con);
            cmdUpdateBook.Parameters.AddWithValue("@BookTitle", txtBookTitle.Text);
            cmdUpdateBook.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Book Returned Successfully!");

            LoadData();
        }

        private void id_TextChanged(object sender, EventArgs e)
        {

        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "DELETE FROM IssuedBooks WHERE IssuedID=@IssuedID", con);

            cmd.Parameters.AddWithValue("@IssuedID", id.Text);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Deleted Successfully!");

            LoadData();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "UPDATE IssuedBooks SET Status=@Status WHERE IssuedID=@IssuedID", con);

            cmd.Parameters.AddWithValue("@IssuedID", id.Text);
            cmd.Parameters.AddWithValue("@Status", comboStatus.Text);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Updated Successfully!");

            LoadData();
        }
    }
}
