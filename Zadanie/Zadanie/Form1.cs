using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Zadanie
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        //=============== ZADANIE 1 ==============
        private void button1_Click(object sender, EventArgs e)
        {
            Program.Zadanie1(textBox1, label3);
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        //=============== ZADANIE 2 ==============
        private void button2_Click(object sender, EventArgs e)
        {
            Program.Zadanie2(textBox2, label4);
        }


        //=============== ZADANIE 3 ==============
        private void button3_Click(object sender, EventArgs e)
        {
            Program.Zadanie3(label6);
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }


        // =================ZADANIE 4===============
        private void button4_Click(object sender, EventArgs e)
        {
            Program.Zadanie4(textBox3, label9);
        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            Program.Zadanie5(textBox4, label11);
        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            Program.Zadanie6(textBox5, label13);
           
        }
    }
}
