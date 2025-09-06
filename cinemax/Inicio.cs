using System;
using System.Windows.Forms;

namespace cinemax
{
    public partial class Inicio : Form
    {

        Sala1 sala1 = new Sala1();
       

        public Inicio()
        {

            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }


        private void btPeli1_Click(object sender, EventArgs e)
        {


            if (Hora1.Checked == false && Hora2.Checked == false)
            {
                MessageBox.Show("Por favor, escoja la hora de la funcion",
                                "Error de Entrada", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {

                sala1.Show();
                System.Windows.Forms.Application.OpenForms["Sala1"].Show();
                this.Hide();
            }
        }

        private void btPeli3_Click(object sender, EventArgs e)
        {
            if (Hora6.Checked == false && Hora7.Checked == false)
            {
                MessageBox.Show("Por favor, escoja la hora de la funcion",
                                "Error de Entrada", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                Sala3 form2 = new Sala3();
                form2.Show();
                this.Hide();
            }
        }

        private void btSalir_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btPeli2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}
