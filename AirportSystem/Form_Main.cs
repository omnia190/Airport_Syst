using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AirportSystem
{
    public partial class Form_Main : Form
    {
        public Form_Main()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form_Flights frm = new Form_Flights();
            frm.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form_Passenger f = new Form_Passenger();
            f.Show();
        }
    }
}
