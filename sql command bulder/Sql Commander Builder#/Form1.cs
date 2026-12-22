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

namespace Sql_Commander_Builder_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-SGDV8TN\SQLEXPRESS;Initial Catalog=School;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;");
        private void btnread_Click(object sender, EventArgs e)
        {
            try
            {
                // Table in memory
                DataTable dt = new DataTable();

                // Adapter runs the SELECT query
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Student", con);

                // Fill the table with database data
                da.Fill(dt);

                // Show the data in the grid
                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void btnadd_Click(object sender, EventArgs e)
        {


            try
            {
                DataTable dt = new DataTable();

                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Student", con);

                SqlCommandBuilder cb = new SqlCommandBuilder(da);

                da.Fill(dt);

                DataRow row = dt.NewRow();

                row[0] = txtid.Text;
                row[1] = txtname.Text;
                row[2] = txtage.Text;
                row[3] = txtgender.Text;

                dt.Rows.Add(row);

                da.Update(dt);

                dataGridView1.DataSource = dt;

                MessageBox.Show("Inserted Successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            // try: run the code; if an error happens, jump to catch
            try
            {
                // Table in memory
                DataTable dt = new DataTable();

                // Adapter runs the SELECT on the Student table
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Student", con);

                // Builder creates the UPDATE command automatically
                SqlCommandBuilder cb = new SqlCommandBuilder(da);

                // Load the primary key so Find() works
                da.MissingSchemaAction = MissingSchemaAction.AddWithKey;

                // Fill the table with data from the database
                da.Fill(dt);

                // Find the student whose StudentId matches the textbox
                DataRow row = dt.Rows.Find(int.Parse(txtid.Text));

                // If the student exists
                if (row != null)
                {
                    // Change the student name (from the textbox)
                    row["StudentName"] = txtname.Text;

                    // Change the student age (from the textbox)
                    row["StudentAge"] = txtage.Text;

                    // Change the student gender (from the textbox)
                    row["StudentGender"] = txtgender.Text;

                    // Send the UPDATE to the database
                    da.Update(dt);

                    // Show the updated table in the grid
                    dataGridView1.DataSource = dt;

                    // Tell the user
                    MessageBox.Show("Updated Successfully");
                }
                // If no student has this Id
                else
                {
                    // Tell the user
                    MessageBox.Show("Student Not Found");
                }
            }
            // catch: runs only if an error happened inside try
            catch (Exception ex)
            {
                // Show the error message
                MessageBox.Show(ex.Message);
            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            try
            {
                // Table in memory
                DataTable dt = new DataTable();

                // Adapter runs the SELECT on the Student table
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Student", con);

                // Builder creates the DELETE command automatically
                SqlCommandBuilder cb = new SqlCommandBuilder(da);

                // Load the primary key so Find() works
                da.MissingSchemaAction = MissingSchemaAction.AddWithKey;

                // Fill the table with data from the database
                da.Fill(dt);

                // Find the student whose StudentId matches the textbox
                DataRow row = dt.Rows.Find(int.Parse(txtid.Text));

                // If the student exists
                if (row != null)
                {
                    // Mark the row as deleted (memory only)
                    row.Delete();

                    // Send the DELETE to the database
                    da.Update(dt);

                    // Show the updated table in the grid
                    dataGridView1.DataSource = dt;

                    // Tell the user
                    MessageBox.Show("Deleted Successfully");
                }
                // If no student has this Id
                else
                {
                    // Tell the user
                    MessageBox.Show("Student Not Found");
                }
            }
            // catch: runs only if an error happened inside try
            catch (Exception ex)
            {
                // Show the error message
                MessageBox.Show(ex.Message);
            }
        }
    }
}
