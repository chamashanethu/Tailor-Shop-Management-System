using System;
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
    public partial class Customers : Form
    {
        public Customers()
        {
            InitializeComponent();
            populate();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Acer\Documents\Customerdatabase.mdf;Integrated Security=True;Connect Timeout=30");
       private void populate()
        {
            Con.Open();
            String query = "Select * from CustomerTb1";
            SqlDataAdapter sda = new SqlDataAdapter(query, Con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            CustomersDGV.DataSource = ds.Tables[0];
            Con.Close();
        }
        private void reset()
        {
            textcustomername.Text = "";
            textcustomerage.Text = "";
            textcustomerphone.Text = "";
            textaddress.Text = "";
            comgend.SelectedIndex = -1;
            key = 0;
        }

        
        private void Savebtn_Click(object sender, EventArgs e)
        {
            if (textcustomername.Text == "" || textcustomerage.Text == "" || comgend.SelectedIndex== -1 || textcustomerphone.Text == "" || textaddress.Text == "") 
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    Con.Open();
                    String query = "insert into CustomerTb1 values('"+textcustomername.Text+"',"+textcustomerage.Text+",'"+comgend.SelectedIndex.ToString()+"','"+textcustomerphone.Text+"','"+textaddress.Text+"')";
                    SqlCommand cmd = new SqlCommand(query, Con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Saved Successfully");
                    Con.Close();
                    reset();
                    populate();

                }
                catch(Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }   
              
                
                
                
        }
        int key = 0;
        private void CustomersDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            textcustomername.Text = CustomersDGV.SelectedRows[0].Cells[1].Value.ToString();
            textcustomerage.Text = CustomersDGV.SelectedRows[0].Cells[2].Value.ToString();
            comgend.SelectedItem = CustomersDGV.SelectedRows[0].Cells[3].Value.ToString();
            textcustomerphone.Text = CustomersDGV.SelectedRows[0].Cells[4].Value.ToString();
            textaddress.Text = CustomersDGV.SelectedRows[0].Cells[5].Value.ToString();
            if(textcustomername.Text == "")
            {
                key = 0;
            }
            else
            {
                key = Convert.ToInt32(CustomersDGV.SelectedRows[0].Cells[0].Value.ToString());
            }

        }

        private void Deletebtn_Click(object sender, EventArgs e)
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
                    String query = "delete from CustomerTb1 where CstId ="+key+";";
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
            }
        }

        private void label9_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Editbtn_Click(object sender, EventArgs e)
        {
            if (textcustomername.Text == "" || textcustomerage.Text == "" || comgend.SelectedIndex == -1 || textcustomerphone.Text == "" || textaddress.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    Con.Open();
                    String query = "Update  CustomerTb1 set CstName='" + textcustomername.Text + "' ,CstAge='" + textcustomerage.Text + "', CstGender='" + comgend.SelectedIndex.ToString() + " ',CstPhone='" + textcustomerphone.Text + "',CstAdd='" + textaddress.Text + "'where CstId=" + key + ";";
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
            }
        }

        private void Backbtn_Click(object sender, EventArgs e)
        {
            Form2 main = new Form2();
            main.Show();
            this.Hide();
        }
        private void SearchData()
        {
            Con.Open();
            String query = "SELECT * FROM CustomerTb1 WHERE CstName LIKE '%" + txtsearch.Text + "%'";
            SqlDataAdapter sda = new SqlDataAdapter(query, Con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            CustomersDGV.DataSource = ds.Tables[0];
            Con.Close();
        }

        private void txtsearch_TextChanged(object sender, EventArgs e)
        {
            SearchData();
        }
    }
}
