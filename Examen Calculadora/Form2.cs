using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace Examen_Calculadora
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int N1 = int.Parse(textnum1.Text);
            int N2 = int.Parse(textnum2.Text);
            int suma = N1 + N2;
            MessageBox.Show("El resultado de la suma es " + suma);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            int N1 = int.Parse(textnum1.Text);
            int N2 = int.Parse(textnum2.Text);
            int resta = N1 - N2;
            MessageBox.Show("El resultado de la resta es " + resta);

        }

        private void button3_Click(object sender, EventArgs e)
        {
            float N1 = float.Parse(textnum1.Text);
            float N2 = float.Parse(textnum1.Text);

            if (N2 > 0) ;
            {
                float division = N1 / N2;
                MessageBox.Show("El resultado es * + division");
            }
            else
            {
                MessageBox.Show("la division es indefinida ");

            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int N1 = int.Parse(textnum1.Text);
            int N2 = int.Parse(textnum2.Text);
            int 
           
        }
    }

