using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ramos_BSIT201NS_Lesson4Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void textBox15_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox5_Enter(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void textBox12_TextChanged(object sender, EventArgs e)
        {
            try
            {
                double ratePerHour = double.Parse(txtRatePerHour1.Text);

            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter a valid number for the Rate per Hour.");
                txtRatePerHour1.Focus();
            }


        }

        private void textBox16_TextChanged(object sender, EventArgs e)
        {
            try
            {
                double rate = Convert.ToDouble(txtRatePerHour3.Text);
            }
            catch
            {
                MessageBox.Show("Error: Please enter numbers only, not letters!");
                txtRatePerHour3.Clear();
            }
        }

        private void textBox13_TextChanged(object sender, EventArgs e)
        {
            try
            {
                double rate = Convert.ToDouble(txtRatePerHour2.Text);
            }
            catch
            {
                MessageBox.Show("Error: Please enter numbers only, not letters!");
                txtRatePerHour2.Clear();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
          
            if (txtRatePerHour3.Text == "" || txtRatePerHour1.Text == "")
            {
                MessageBox.Show("You forgot to fill in all the boxes!");
            }
            else
            {
               
                MessageBox.Show("Calculating now...");
            }
        }
    }
}
