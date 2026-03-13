using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lr4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

            }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            double a = 0;
            bool a1 = double.TryParse(textBox1.Text, out a);
            if (((string)listBox1.SelectedItem).Equals("sin"))
            {
                double z = Math.Round(Math.Sin(a), 3);
                textBox2.Text = z.ToString();
                textBox3.Text = z.ToString();
            }
            else if (((string)listBox1.SelectedItem).Equals("cos"))
            {
                double z = Math.Round(Math.Cos(a), 3);
                textBox2.Text = z.ToString();
                textBox3.Text = z.ToString();

            }
            else if (((string)listBox1.SelectedItem).Equals("tg"))
            {
                double z = Math.Round(Math.Tan(a), 3);
                textBox2.Text = z.ToString();
                textBox3.Text = z.ToString();
            }     
        }
    }
}

