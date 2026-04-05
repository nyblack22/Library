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
    public partial class IseuedBook : UserControl
    {
        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-F99H72L;Initial Catalog=LibraryDB;Integrated Security=True");
        public void LoadData()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM IssuedBooks", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }
        public IseuedBook()
        {
            
            InitializeComponent();
        }
        private void IssuedBooks_Load(object sender, EventArgs e)
        {
            LoadData();
        }


        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void monthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtID.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            txtName.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            txtContact.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            txtEmail.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            txtBookTitle.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
            txtAuthor.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();
            dateTimePicker1.Text = dataGridView1.CurrentRow.Cells[6].Value.ToString();
            comboStatus.Text = dataGridView1.CurrentRow.Cells[7].Value.ToString();
        }

      

        private void add_issuedbooks_btn_Click(object sender, EventArgs e)
        {

            con.Open();

            SqlCommand cmd = new SqlCommand(
            "INSERT INTO IssuedBooks (Name,Contact,Email,BookTitle,Author,BookIssued,Status) " +
            "VALUES (@Name,@Contact,@Email,@BookTitle,@Author,@BookIssued,'Issued')", con);

            cmd.Parameters.AddWithValue("@Name", txtName.Text);
            cmd.Parameters.AddWithValue("@Contact", txtContact.Text);
            cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
            cmd.Parameters.AddWithValue("@BookTitle", txtBookTitle.Text);
            cmd.Parameters.AddWithValue("@Author", txtAuthor.Text);
            cmd.Parameters.AddWithValue("@BookIssued", dateTimePicker1.Value);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Book Issued Successfully!");

            LoadData();


        }

        private void cl_issuedbooks_btn_Click(object sender, EventArgs e)
        {
            txtID.Clear();
            txtName.Clear();
            txtContact.Clear();
            txtEmail.Clear();
            txtBookTitle.Clear();
            txtAuthor.Clear();
            comboStatus.Text = "";
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void up_issuedbooks_btn_Click(object sender, EventArgs e)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
            "UPDATE IssuedBooks SET Name=@Name,Contact=@Contact,Email=@Email,BookTitle=@BookTitle,Author=@Author,BookIssued=@BookIssued,Status=@Status WHERE IssuedID=@IssuedID",
            con);

            cmd.Parameters.AddWithValue("@IssuedID", txtID.Text);
            cmd.Parameters.AddWithValue("@Name", txtName.Text);
            cmd.Parameters.AddWithValue("@Contact", txtContact.Text);
            cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
            cmd.Parameters.AddWithValue("@BookTitle", txtBookTitle.Text);
            cmd.Parameters.AddWithValue("@Author", txtAuthor.Text);
            cmd.Parameters.AddWithValue("@BookIssued", dateTimePicker1.Value);
            cmd.Parameters.AddWithValue("@Status", comboStatus.Text);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Issued Book Updated!");

            LoadData();
        }

        private void del_issuedbooks_btn_Click(object sender, EventArgs e)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
            "DELETE FROM IssuedBooks WHERE IssuedID=@IssuedID", con);

            cmd.Parameters.AddWithValue("@IssuedID", txtID.Text);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Issued Book Deleted!");

            LoadData();
        }
    }
    }

