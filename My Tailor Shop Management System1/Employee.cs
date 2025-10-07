using System;
using System.Data.Sql;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace My_Tailor_Shop_Management_System1
{
    public partial class Employee : Form
    {
        public Employee()
        {
            InitializeComponent();
            populate();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Acer\Documents\Customerdatabase.mdf;Integrated Security=True;Connect Timeout=30");
        private void populate()
        {
            Con.Open();
            String query = "Select * from EmployeeTb1";
            SqlDataAdapter sda = new SqlDataAdapter(query, Con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            var dt = new DataSet();
            sda.Fill(dt);
            EmployeeDGV.DataSource = dt.Tables[0];
            Con.Close();
        }
        private void button2_Click(object sender, EventArgs e)
        {

        }
        private void reset()
        {
            textemployeename.Text = "";
            textphonenumber.Text = "";
            textemployeepassword.Text = "";
            textemployeeaddress.Text = "";
            combempgend.SelectedIndex = -1;
            key = 0;
        }


        private void Add_Click(object sender, EventArgs e)
        {
            if (textemployeename.Text == "" || textphonenumber.Text == "" || textemployeeaddress.Text == "" || textemployeepassword.Text == "" || combempgend.SelectedIndex == -1)
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    Con.Open();
                    String query = "INSERT INTO EmployeeTb1 (EmpName, EmpPhone, EmpAdd, EmpPassword, EmpGender) VALUES (@name, @phone, @address, @password, @gender)";
                    SqlCommand cmd = new SqlCommand(query, Con);
                    cmd.Parameters.AddWithValue("@name", textemployeename.Text);
                    cmd.Parameters.AddWithValue("@phone", textphonenumber.Text);
                    cmd.Parameters.AddWithValue("@address", textemployeeaddress.Text);
                    cmd.Parameters.AddWithValue("@password", textemployeepassword.Text);
                    cmd.Parameters.AddWithValue("@gender", combempgend.SelectedItem.ToString());
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Saved Successfully");
                    Con.Close();
                    reset();
                    populate();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
                
            }

        }


        int key = 0;
        private void EmployeeDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            textemployeename.Text = EmployeeDGV.SelectedRows[0].Cells[1].Value.ToString();
            textphonenumber.Text = EmployeeDGV.SelectedRows[0].Cells[2].Value.ToString();
            textemployeeaddress.Text = EmployeeDGV.SelectedRows[0].Cells[3].Value.ToString();
            textemployeepassword.Text = EmployeeDGV.SelectedRows[0].Cells[4].Value.ToString();
            combempgend.SelectedItem = EmployeeDGV.SelectedRows[0].Cells[5].Value.ToString();
            if (textemployeename.Text == "")
            {
                key = 0;
            }
            else
            {
                key = Convert.ToInt32(EmployeeDGV.SelectedRows[0].Cells[0].Value.ToString());
            }

        }

        private void label10_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Editbtn_Click(object sender, EventArgs e)
        {
            if (textemployeename.Text == "" || textphonenumber.Text == "" || textemployeeaddress.Text == "" || textemployeepassword.Text == "" || combempgend.SelectedItem.ToString() == "")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    Con.Open();
                    String query = "Update  EmployeeTb1 set EmpName='" + textemployeename.Text + "' ,EmpPhone='" + textphonenumber.Text + "', EmpAdd='" + textemployeeaddress.Text + "',EmpPassword='" + textemployeepassword.Text + "',  EmpGender = '" + combempgend.SelectedItem.ToString() + "'where EmpId=" + key + ";";
                    SqlCommand cmd = new SqlCommand(query, Con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Updated Successfully");
                    Con.Close();
                    reset();
                    populate();

                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
                finally
                {
                    Con.Close();
                }
            }
        }

        private void Delete_Click(object sender, EventArgs e)
        {

            if (key == 0)
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    Con.Open();
                    String query = "delete from EmployeeTb1 where EmpId =" + key + ";";
                    SqlCommand cmd = new SqlCommand(query, Con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Deleted successfully");
                    Con.Close();
                    reset();
                    populate();

                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
                finally
                {
                    Con.Close();
                }
            }
        }

        private void Back_Click(object sender, EventArgs e)
        {
            Form2 home = new Form2();
            home.Show();
            this.Hide();
            


        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private void SearchData()
        {
            Con.Open();
            String query = "SELECT * FROM EmployeeTb1 WHERE EmpName LIKE '%" + Search.Text + "%'";
            SqlDataAdapter sda = new SqlDataAdapter(query, Con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
           EmployeeDGV.DataSource = ds.Tables[0];
            Con.Close();
        }

        private void Search_TextChanged(object sender, EventArgs e)
        {
            SearchData();
        }
    }
}
    


