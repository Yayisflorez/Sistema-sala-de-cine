using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace cinemax
{
    
    public partial class Tickete : Form
    {

        public string NombrePelicula { get; set; }
        public List<string> SillasCompradas { get; set; }
        string texto = "";
        public Tickete()
        {
            InitializeComponent();

        }
        public decimal ValorTotal { get; set; }

        private void Tickete_Load(object sender, EventArgs e)
        {
            lblPeli.Text = NombrePelicula;
            lblValorTotal.Text = ValorTotal.ToString("C0");

            if (SillasCompradas != null)
            {

                lblCompradas.Text = SillasCompradas.Count.ToString();
                lblTsillas.Text= string.Join(", ", SillasCompradas);

            }
            else
            {
                lblCompradas.Text = " ";
                lblTsillas.Text = " ";

            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Z_Click(object sender, EventArgs e)
        {

        }

        private void btOk_Click(object sender, EventArgs e)
        {
            // Limpia los datos del ticket


            lblPeli.Text = "";
            
            lblTsillas.Text = "";
            lblValorTotal.Text = "";

            Sala1.lista.Clear(); 


            // Mostrar el formulario de inicio y cerrar el actual
            if (Application.OpenForms["Inicio"] != null)
            {
                Sala1.sillasselect = 0;
                Sala1.valortotal = 0;
                Application.OpenForms["Inicio"].Show();
            }
            this.Close();
        }

        private void lblTsilas_Click(object sender, EventArgs e)
        {

        }
    }
}
