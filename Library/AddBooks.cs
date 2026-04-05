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
    public partial class AddBooks : UserControl
    {
        SqlConnection con = new SqlConnection(@"Data Source=.;Initial Catalog=LibraryDB;Integrated Security=True");
        public AddBooks()
        {
            InitializeComponent();
        }

        private void AddBooks_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void add_issuedbooks_btn_Click(object sender, EventArgs e)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
            "INSERT INTO Books (Barcode,BookName,Author,Quantity) VALUES (@Barcode,@BookName,@Author,@Quantity)", con);

            cmd.Parameters.AddWithValue("@Barcode", txtBarcode.Text);
            cmd.Parameters.AddWithValue("@BookName", txtBookName.Text);
            cmd.Parameters.AddWithValue("@Author", txtAuthor.Text);
            cmd.Parameters.AddWithValue("@Quantity", txtQuantity.Text);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Book Added Successfully!");

            LoadData();
        }
        public void LoadData()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Books", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void del_issuedbooks_btn_Click(object sender, EventArgs e)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
            "DELETE FROM Books WHERE BookID=@BookID", con);

            cmd.Parameters.AddWithValue("@BookID", txtBookID.Text);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Book Deleted Successfully!");

            LoadData();
        }

        private void cl_issuedbooks_btn_Click(object sender, EventArgs e)
        {
            txtBookID.Clear();
            txtBarcode.Clear();
            txtBookName.Clear();
            txtAuthor.Clear();
            txtQuantity.Clear();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void up_issuedbooks_btn_Click(object sender, EventArgs e)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
            "UPDATE Books SET Barcode=@Barcode,BookName=@BookName,Author=@Author,Quantity=@Quantity WHERE BookID=@BookID",
            con);

            cmd.Parameters.AddWithValue("@BookID", txtBookID.Text);
            cmd.Parameters.AddWithValue("@Barcode", txtBarcode.Text);
            cmd.Parameters.AddWithValue("@BookName", txtBookName.Text);
            cmd.Parameters.AddWithValue("@Author", txtAuthor.Text);
            cmd.Parameters.AddWithValue("@Quantity", txtQuantity.Text);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Book Updated Successfully!");

            LoadData();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                txtBookID.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                txtBarcode.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                txtBookName.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
                txtAuthor.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
                txtQuantity.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
            }
        }
    }
}
