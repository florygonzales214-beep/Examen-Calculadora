using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Examen_Calculadora
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textMaria .Text == "admin" &&  text5449.Text == "5449")
               {
                this.Hide();
                Form2 app = new Form2();
                app.Show();


            }
            else
            {
                MessageBox.Show("Sus datos son invalidospor favor intente de nuevo");

            }
        }
    }
}



