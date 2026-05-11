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
using System.Data;

namespace AirportSystem
{
    public partial class Form1 : Form
    {
        SqlConnection con = new SqlConnection("server=.;DataBase=AirportDB;Integrated Security=true");
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlDataAdapter ad = new SqlDataAdapter("select * from users where username='" + textBox1.Text+"' and password='"+textBox2.Text+ "'", con);
            DataTable dt = new DataTable();
            ad.Fill(dt);
            if(dt.Rows.Count > 0 )
            {
                MessageBox.Show("Login Successful!");

                Form_Main mainForm = new Form_Main();

                mainForm.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show("Username or password is wrong");
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 f = new Form2();
            f.Show();
        }
    }
}
