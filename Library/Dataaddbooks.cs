using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    internal class Dataaddbooks
    {
        SqlConnection connect = new SqlConnection("Data Source=.;Initial Catalog=Library;Integrated Security=True");

        public int BookID { get; set; }
        public string Barcode { get; set; }
        public string BookName { get; set; }
        public string Author { get; set; }
        public int Quantity { get; set; }

        public List<Dataaddbooks> GetBooks()
        {
            List<Dataaddbooks> listData = new List<Dataaddbooks>();

            if (connect.State != ConnectionState.Open)
            {
                try
                {
                    connect.Open();

                    string selectData = "SELECT * FROM books";

                    using (SqlCommand cmd = new SqlCommand(selectData, connect))
                    {
                        SqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            Dataaddbooks dab = new Dataaddbooks();

                            dab.BookID = (int)reader["BookID"];
                            dab.Barcode = reader["Barcode"].ToString();
                            dab.BookName = reader["BookName"].ToString();
                            dab.Author = reader["Author"].ToString();
                            dab.Quantity = (int)reader["Quantity"];

                            listData.Add(dab);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    connect.Close();
                }
            }

            return listData;
        }
    }
}
