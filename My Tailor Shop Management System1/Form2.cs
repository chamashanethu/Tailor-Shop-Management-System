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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Customer_Click(object sender, EventArgs e)
        {
            Customers cst = new Customers();
            this.Hide();
            cst.Show();

        }

        private void Employee_Click(object sender, EventArgs e)
        {
            Employee emp = new Employee();
            this.Hide();
            emp.Show();
        }

        private void Logout_Click(object sender, EventArgs e)
        {
           Form1 lg = new Form1();
            this.Hide();
            lg.Show();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Order_Click(object sender, EventArgs e)
        {
            Orders od = new Orders();
            this.Hide();
            od.Show();
        }
    }
}
