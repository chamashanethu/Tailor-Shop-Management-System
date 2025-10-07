using System.Data.SqlClient;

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
    public partial class Orders : Form
    {
        public Orders()
        {
            InitializeComponent();
            FillCstId();
            FillEmpId();
            populate();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Acer\Documents\Customerdatabase.mdf;Integrated Security=True;Connect Timeout=30");
        private void FillCstId()
        {
            Con.Open();
            SqlCommand cmd = new SqlCommand("select CstId from CustomerTb1", Con);
            SqlDataReader rdr;
            rdr = cmd.ExecuteReader();
            DataTable ds = new DataTable();
            ds.Columns.Add("CstId", typeof(int));
            ds.Load(rdr);
            cstid.ValueMember = "CstId";
            cstid.DataSource = ds;
            Con.Close();
        

    }
        private void FillEmpId()
        {
            Con.Open();
            SqlCommand cmd = new SqlCommand("select EmpName from EmployeeTb1", Con);
            SqlDataReader rdr;
            rdr = cmd.ExecuteReader();
            DataTable ds = new DataTable();
            ds.Columns.Add("EmpName", typeof(String)); ; 
            ds.Load(rdr);
            reseivedby.ValueMember = "EmpName"; 
            reseivedby.DataSource = ds;
            Con.Close();


        }
        private void populate()
        {
            Con.Open();
            String query = "Select * from OrderTb1";
            SqlDataAdapter sda = new SqlDataAdapter(query, Con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            OrderDGV.DataSource = ds.Tables[0];
            Con.Close();
        }
        private void Filter()
        {
            Con.Open();
            String Query = "SELECT * FROM OrderTb1 WHERE Status = '" + comboBox4.SelectedItem + "'";
            SqlDataAdapter sda = new SqlDataAdapter(Query, Con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            OrderDGV.DataSource = ds.Tables[0];
            Con.Close();
        }

        int key = 0;
        private void reset()
        {
            
            clothtype.SelectedIndex = -1;
            amountpaid.Text = "";
            balance.Text = "";
            status.SelectedIndex = -1;

            key = 0;
        }
        private void order_Click(object sender, EventArgs e)
        {
            if (cstid.SelectedIndex == -1 || clothtype.SelectedIndex == -1 || reseivedby.SelectedIndex == -1 || status.SelectedIndex == -1 || amountpaid.Text == "" || balance.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    Con.Open();
                    String query = "insert into OrderTb1 values(" + cstid.SelectedValue.ToString() + ",'" + clothtype.SelectedItem.ToString() + "','" + date.Value.Date + "','" + reseivedby.SelectedValue.ToString() + "','" + amountpaid.Text + "','" + balance.Text + "', '" + status.SelectedItem.ToString() + "')";
                    SqlCommand cmd = new SqlCommand(query, Con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show(" Order Saved Successfully");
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

        private void OrderDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            cstid.SelectedValue = OrderDGV.SelectedRows[0].Cells[1].Value.ToString();
            clothtype.SelectedItem = OrderDGV.SelectedRows[0].Cells[2].Value.ToString();
            date.Text = OrderDGV.SelectedRows[0].Cells[3].Value.ToString();
            reseivedby.SelectedValue = OrderDGV.SelectedRows[0].Cells[4].Value.ToString();
            amountpaid.Text = OrderDGV.SelectedRows[0].Cells[5].Value.ToString();
            balance.Text = OrderDGV.SelectedRows[0].Cells[6].Value.ToString();
            status.SelectedItem = OrderDGV.SelectedRows[0].Cells[7].Value.ToString();

            if (amountpaid.Text == "")
            {
                key = 0;
            }
            else
            {
                key = Convert.ToInt32(OrderDGV.SelectedRows[0].Cells[0].Value.ToString());
            }

        }

        private void back_Click(object sender, EventArgs e)
        {
            Form1 log = new Form1();
            log.Show();
            this.Hide();
        }

        private void label12_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Deliver_Click(object sender, EventArgs e)
        {

            if (key == 0)
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    String status = "Delivered";
                    Con.Open();
                    String query = "Update  OrderTb1 set Status='" + status + "' where OrdId=" + key + ";";
                    SqlCommand cmd = new SqlCommand(query, Con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Order Delivered Successfully");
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




        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
            Filter();

        }

        private void refresh_Click(object sender, EventArgs e)
        {
            populate();
        }

        private void Cancel_Click(object sender, EventArgs e)
        {
            if (key == 0)
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    String status = "Cancelled";
                    Con.Open();
                    String query = "Update  OrderTb1 set status='" + status + "' where OrdId=" + key + ";";
                    SqlCommand cmd = new SqlCommand(query, Con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Order Cancelled Successfully");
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

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
        
        private void searchtxt_TextChanged(object sender, EventArgs e)
        {
           
        }
    }

}
