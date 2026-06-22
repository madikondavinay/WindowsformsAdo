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

namespace WindowsformsAdo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
   

        private void Submit_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=Vinay\\SQLEXPRESS;Initial Catalog=MyData;Integrated Security=true");
            con.Open();
            SqlCommand cmd = new SqlCommand("insert into UsersInfo values('" + txtUsername.Text + "','" + txtPassword.Text + "')", con);
            cmd.ExecuteNonQuery();

            lblResult.Text = "Data Inserted Successfully";
            lblResult.ForeColor = System.Drawing.Color.Green;
            txtUsername.Text = "";
            txtPassword.Text = "";
            lblResult.Text = "";
            con.Close();

        }
        
    }
}

