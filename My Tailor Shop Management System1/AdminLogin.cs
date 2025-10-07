using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace My_Tailor_Shop_Management_System1
{
    public partial class AdminLogin : Form
    {
        public AdminLogin()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, EventArgs e)
        {
            if(psswrdtxt.Text == "")
            {
                MessageBox.Show("Enter Admin Password");
            }else if( psswrdtxt.Text == "manage")
            {
                Form2 dsh = new Form2();
                dsh.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("wrong password");
            }
        }

        private void Cancelbtn_Click(object sender, EventArgs e)
        {
            Form1 main = new Form1();
            main.Show();
            this.Hide();

        }

        private void label4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
