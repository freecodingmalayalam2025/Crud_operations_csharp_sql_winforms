using Microsoft.Data.SqlClient;
using System.Data;

namespace WinFormsApp_crud
{

    public partial class Form1 : Form
    {
        string constr = @"Data Source=LAPTOP-R9MRDLN3\SQLEXPRESS;Initial Catalog=FreeCodingDB;Integrated Security=True;Encrypt=False;Trust Server Certificate=True";
        SqlConnection con;
        int custid = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            clear();
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            clear();
        }
        private void clear()
        {
            txtfname.Text = string.Empty;
            txtlname.Text = string.Empty;
            txtaddress.Text = string.Empty;
            txtplace.Text = string.Empty;
            LoadCustomer();
            btnadd.Enabled = true;
            btnupdate.Enabled = false;
            btndelete.Enabled = false;
            custid = 0;
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidateData())
                {
                    using (con = new SqlConnection(constr))
                    {
                        con.Open();
                        string strqry = "insert into customer(cust_fname,cust_lname,cust_address,cust_place) " +
                            " values('" + txtfname.Text.Trim() + "','" + txtlname.Text.Trim() + "','" + txtaddress.Text.Trim() + "'," +
                            "'" + txtplace.Text.Trim() + "')";

                        SqlCommand cmd = new SqlCommand(strqry, con);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Customer Added Successfully");
                        clear();
                    }

                }

            }
            catch (Exception ex)
            {

            }


        }

        private bool ValidateData()
        {
            bool isvalid = true;
            if (string.IsNullOrEmpty(txtfname.Text))
            {
                MessageBox.Show("Please Enter First Name");
                isvalid = false;
            }
            else if (string.IsNullOrEmpty(txtlname.Text))
            {
                MessageBox.Show("Please Enter Last Name");
                isvalid = false;
            }
            return isvalid;
        }

        private void LoadCustomer()
        {
            using (con = new SqlConnection(constr))
            {
                con.Open();
                string strqry = "select cust_id as Id,cust_fname as [First Name]," +
                    "cust_lname as [Last Name],cust_address as Address,cust_place as Place from customer";
                SqlDataAdapter sda = new SqlDataAdapter(strqry, con);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                dgv.DataSource = dt;
            }
        }

        private void dgv_DoubleClick(object sender, EventArgs e)
        {
            if (dgv.CurrentRow.Index >= 0)
            {
                txtfname.Text = dgv.CurrentRow.Cells[1].Value.ToString();
                txtlname.Text = dgv.CurrentRow.Cells["Last Name"].Value.ToString();
                txtaddress.Text = dgv.CurrentRow.Cells["Address"].Value.ToString();
                txtplace.Text = dgv.CurrentRow.Cells["Place"].Value.ToString();
                custid = Convert.ToInt32(dgv.CurrentRow.Cells["Id"].Value.ToString());
                btnupdate.Enabled = true;
                btndelete.Enabled = true;
                btnadd.Enabled = false;
            }
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {


            try
            {
                if (ValidateData() && custid > 0)
                {
                    using (con = new SqlConnection(constr))
                    {
                        con.Open();
                        string strqry = "update customer set cust_fname='" + txtfname.Text.Trim() + "'," +
                            "cust_lname='" + txtlname.Text.Trim() + "'," +
                            "cust_address='" + txtaddress.Text.Trim() + "'," +
                            "cust_place='" + txtplace.Text.Trim() + "' where cust_id=" + custid + "";
                        SqlCommand cmd = new SqlCommand(strqry, con);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Customer Updated Successfully");
                        clear();
                    }

                }

            }
            catch (Exception ex)
            {

            }


        }

        private void btndelete_Click(object sender, EventArgs e)
        {

            try
            {
                if (custid > 0)
                {
                    using (con = new SqlConnection(constr))
                    {
                        con.Open();
                        string strqry = "delete customer where cust_id=" + custid + "";
                        SqlCommand cmd = new SqlCommand(strqry, con);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Customer Deleted Successfully");
                        clear();
                    }

                }

            }
            catch (Exception ex)
            {

            }



        }
    }
}
