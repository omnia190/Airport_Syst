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

namespace AirportSystem
{
    public partial class Form_Flights : Form
    {
        public Form_Flights()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = new SqlConnection(@"server=.;DataBase=AirportDB;Integrated Security=true");
                con.Open();

                string query = "INSERT INTO flight (Flight_Number, Departure_Time, Arrival_Time, Destination, Airport_Code) " +
                               "VALUES (@num, @dep, @arr, @dest, @code)";

                SqlCommand cmd = new SqlCommand(query, con);

                //cmd.Parameters.AddWithValue("@num", txtFlightNum.Text);
                //cmd.Parameters.AddWithValue("@dep", dtpDeparture.Value);
                //cmd.Parameters.AddWithValue("@arr", dtpArrival.Value);
                //cmd.Parameters.AddWithValue("@dest", txtDestination.Text);
                //cmd.Parameters.AddWithValue("@code", txtAirportCode.Text);

                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Flight added successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
