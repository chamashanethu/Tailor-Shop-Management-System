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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Admin_Click(object sender, EventArgs e)
        {
            AdminLogin AL = new AdminLogin();
            AL.Show();
            this.Hide();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Acer\Documents\Customerdatabase.mdf;Integrated Security=True;Connect Timeout=30");
        private void Login_Click(object sender, EventArgs e)
        {
            if (textusername.Text == "" || textpassword.Text == "")
            {
                MessageBox.Show("Enter Username and Password");
            }
            else
            {
                Con.Open();
                SqlDataAdapter sda = new SqlDataAdapter("select count (*) from EmployeeTb1 where EmpName ='" + textusername.Text + "'and EmpPassword='" + textpassword.Text+"'", Con);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                if(dt.Rows[0][0].ToString() == "1")
                {
                    Orders obj = new Orders();
                    obj.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("wrong Username or Password");

                }
            }   Con.Close();
             
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
