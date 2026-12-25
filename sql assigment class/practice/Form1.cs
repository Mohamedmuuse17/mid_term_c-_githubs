using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace practice
{
    public partial class Form1 : Form
    {
        // Hal mar ayaa lagu qoraa, method walbana wuu isticmaalaa
        string connStr = @"Data Source=DESKTOP-SGDV8TN\SQLEXPRESS;Initial Catalog=University;Integrated Security=True";

        public Form1()
        {
            InitializeComponent();
        }

        // READ
        private void btnread_Click(object sender, EventArgs e)
        {
            try
            {
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // INSERT
        private void btninsert_Click(object sender, EventArgs e)
        {
            SaveData("INSERT INTO Student (st_id, full_name, age, mobile) VALUES (@id, @name, @age, @mobile)",
                     "Waa la kaydiyay xogtaas.");
        }

        // UPDATE
        private void btnupdate_Click(object sender, EventArgs e)
        {
            SaveData("UPDATE Student SET full_name = @name, age = @age, mobile = @mobile WHERE st_id = @id",
                     "Waa la cusboonaysiiyay.");
        }

        // DELETE
        private void btndelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtid.Text, out int id))
            {
                MessageBox.Show("Fadlan id ku qor lambar.");
                return;
            }

            if (MessageBox.Show("Ma hubtaa inaad tirtirto?", "Xaqiiji",
                MessageBoxButtons.YesNo) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    SqlCommand cmd = new SqlCommand("DELETE FROM Student WHERE st_id = @id", con);
                    cmd.Parameters.AddWithValue("@id", id);

                    con.Open();
                    int rows = cmd.ExecuteNonQuery();

                    MessageBox.Show(rows > 0 ? "Waa la tirtiray." : "Id-gaas lama helin.");
                }
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Waxaa wadaaga insert iyo update
        private void SaveData(string sql, string message)
        {
            if (!int.TryParse(txtid.Text, out int id) || !int.TryParse(txtage.Text, out int age))
            {
                MessageBox.Show("Fadlan id iyo age ku qor lambar.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@name", txtname.Text);
                    cmd.Parameters.AddWithValue("@age", age);
                    cmd.Parameters.AddWithValue("@mobile", txtmobile.Text);

                    con.Open();
                    int rows = cmd.ExecuteNonQuery();

                    MessageBox.Show(rows > 0 ? message : "Id-gaas lama helin.");
                }
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadData()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Student", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }
    }
}