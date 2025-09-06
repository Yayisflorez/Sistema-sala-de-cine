using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace cinemax
{


    public partial class Sala1 : Form

    {
        private readonly Color colorSeleccionado = Color.Blue;
        private readonly Color colorNoSeleccionado = Color.FromArgb(211, 62, 81);
        private readonly Color colorOcupado = Color.Green;
        public static List<string> lista = new List<string>();
        public int limiteSilla=0;
        public static int sillasselect;
        int valorsilla = 10000;
        public static int valortotal;
        int ocupadas;
        private Button[] sillas;
        



        public Sala1()
        {
            InitializeComponent();

            // Cada vez que el form se active, ejecutamos las comparaciones
            this.Activated += Sala1_Activated;
            // Guardamos todas las sillas en un arreglo
            sillas = new Button[] { A1, A2, A3, A4, A5, A6, A7, A8, A9, A10, A11, A12,
                B1, B2, B3, B4, B5, B6, B7, B8, B9, B10, B11, B12,
                C1, C2, C3, C4, C5, C6, C7, C8, C9, C10, C11, C12,
                D1, D2, D3, D4, D5, D6, D7, D8, D9, D10, D11, D12,
                E1, E2, E3, E4, E5, E6, E7, E8, E9, E10, E11, E12,
                F1,F2,F3,F4,F5,F6,F7,F8,F9,F10,F11,F12,
            };

            // Asignar evento de clic a todas las sillas
            foreach (Button silla in sillas)
            {
                silla.Click += SeleccionarSilla;
            }

        }
        private void Sala1_Load(object sender, EventArgs e)
        {

            // Restaurar estado de las sillas desde la clase global
            for (int i = 0; i < sillas.Length; i++)
            {
                sillas[i].BackColor = EstadoSala1.SillasOcupadas[i] ? colorOcupado : colorSeleccionado;
            }

            // Mostrar contador guardado
            lblOcupadas.Text = EstadoSala1.Ocupadas.ToString();
        }
        private void SeleccionarSilla(object sender, EventArgs e)
        {
            Button silla = (Button)sender;

            // Alternar entre seleccionada y libre
            if (silla.BackColor == colorSeleccionado)
                silla.BackColor = colorSeleccionado;
            else if (silla.BackColor == colorNoSeleccionado)
                        silla.BackColor = colorNoSeleccionado;
            else if (silla.BackColor == colorOcupado)
                silla.BackColor = colorOcupado;

            
        }
        public static class EstadoSala1
        {

            public static bool[] SillasOcupadas = new bool[100]; // Estado de cada silla
            public static int Ocupadas = 0; // Número de sillas ocupadas
        }

        private void Sala1_Activated(object sender, EventArgs e)
        {
            lblSelec.Text = sillasselect.ToString();
            lblValor.Text = valortotal.ToString();


            if (A1.BackColor == colorOcupado)
            {
                A1.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();

            }
            else if (A1.BackColor == colorNoSeleccionado)
            {

                A1.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo

            }
            if (A2.BackColor == colorOcupado)
            {
                A2.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();

            }
            else if (A2.BackColor == colorNoSeleccionado)
            {

                A2.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (A3.BackColor == colorOcupado)
            {
                A3.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();

            }
            else if (A3.BackColor == colorNoSeleccionado)
            {

                A3.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            
            if (A4.BackColor == colorOcupado)
            {
                A4.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();

            }
            else if (A4.BackColor == colorNoSeleccionado)
            {

                A4.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (A5.BackColor == colorOcupado)
            {
                A5.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();

            }
            else if (A5.BackColor == colorNoSeleccionado)
            {

                A5.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (A6.BackColor == colorOcupado)
            {
                A6.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();

            }
            else if (A6.BackColor == colorNoSeleccionado)
            {

                A6.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (A7.BackColor == colorOcupado)
            {
                A7.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();

            }
            else if (A7.BackColor == colorNoSeleccionado)
            {

                A7.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (A8.BackColor == colorOcupado)
            {
                A8.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();

            }
            else if (A8.BackColor == colorNoSeleccionado)
            {

                A8.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (A9.BackColor == colorOcupado)
            {
                A9.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();

            }
            else if (A9.BackColor == colorNoSeleccionado)
            {

                A9.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (A10.BackColor == colorOcupado)
            {
                A10.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();

            }
            else if (A10.BackColor == colorNoSeleccionado)
            {

                A10.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (A11.BackColor == colorOcupado)
            {
                A11.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();


            }
            else if (A11.BackColor == colorNoSeleccionado)
            {

                A11.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (A12.BackColor == colorOcupado)
            {
                A12.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();

            }
            else if (A12.BackColor == colorNoSeleccionado)
            {

                A12.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (B1.BackColor == colorOcupado)
            {
                B1.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();

            }
            else if (B1.BackColor == colorNoSeleccionado)
            {

                B1.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (B2.BackColor == colorOcupado)
            {
                B2.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (B2.BackColor == colorNoSeleccionado)
            {
                B2.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (B3.BackColor == colorOcupado)
            {
                B3.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (B3.BackColor == colorNoSeleccionado)
            {
                B3.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (B4.BackColor == colorOcupado)
            {
                B4.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (B4.BackColor == colorNoSeleccionado)
            {
                B4.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (B5.BackColor == colorOcupado)
            {
                B5.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (B5.BackColor == colorNoSeleccionado)
            {
                B5.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (B6.BackColor == colorOcupado)
            {
                B6.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (B6.BackColor == colorNoSeleccionado)
            {
                B6.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (B7.BackColor == colorOcupado)
            {
                B7.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (B7.BackColor == colorNoSeleccionado)
            {
                B7.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (B8.BackColor == colorOcupado)
            {
                B8.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (B8.BackColor == colorNoSeleccionado)
            {
                B8.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (B9.BackColor == colorOcupado)
            {
                B9.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (B9.BackColor == colorNoSeleccionado)
            {
                B9.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (B10.BackColor == colorOcupado)
            {
                B10.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (B10.BackColor == colorNoSeleccionado)
            {
                B10.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (B11.BackColor == colorOcupado)
            {
                B11.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (B11.BackColor == colorNoSeleccionado)
            {
                B11.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (B12.BackColor == colorOcupado)
            {
                B12.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (B12.BackColor == colorNoSeleccionado)
            {
                B12.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (D1.BackColor == colorOcupado)
            {
                D1.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (D1.BackColor == colorNoSeleccionado)
            {
                D1.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (D2.BackColor == colorOcupado)
            {
                D2.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (D2.BackColor == colorNoSeleccionado)
            {
                D2.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (D3.BackColor == colorOcupado)
            {
                D3.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (D3.BackColor == colorNoSeleccionado)
            {
                D3.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (D4.BackColor == colorOcupado)
            {
                D4.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (D4.BackColor == colorNoSeleccionado)
            {
                D4.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (D5.BackColor == colorOcupado)
            {
                D5.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (D5.BackColor == colorNoSeleccionado)
            {
                D5.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (D6.BackColor == colorOcupado)
            {
                D6.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (D6.BackColor == colorNoSeleccionado)
            {
                D6.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (D7.BackColor == colorOcupado)
            {
                D7.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (D7.BackColor == colorNoSeleccionado)
            {
                D7.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (D8.BackColor == colorOcupado)
            {
                D8.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (D8.BackColor == colorNoSeleccionado)
            {
                D8.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (D9.BackColor == colorOcupado)
            {
                D9.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (D9.BackColor == colorNoSeleccionado)
            {
                D9.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (D10.BackColor == colorOcupado)
            {
                D10.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (D10.BackColor == colorNoSeleccionado)
            {
                D10.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (D11.BackColor == colorOcupado)
            {
                D11.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (D11.BackColor == colorNoSeleccionado)
            {
                D11.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (D12.BackColor == colorOcupado)
            {
                D12.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (D12.BackColor == colorNoSeleccionado)
            {
                D12.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (E1.BackColor == colorOcupado)
            {
                E1.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (E1.BackColor == colorNoSeleccionado)
            {
                E1.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (E2.BackColor == colorOcupado)
            {
                E2.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (E2.BackColor == colorNoSeleccionado)
            {
                E2.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (E3.BackColor == colorOcupado)
            {
                E3.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (E3.BackColor == colorNoSeleccionado)
            {
                E3.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (E4.BackColor == colorOcupado)
            {
                E4.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (E4.BackColor == colorNoSeleccionado)
            {
                E4.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (E5.BackColor == colorOcupado)
            {
                E5.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (E5.BackColor == colorNoSeleccionado)
            {
                E5.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (E6.BackColor == colorOcupado)
            {
                E6.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (E6.BackColor == colorNoSeleccionado)
            {
                E6.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (E7.BackColor == colorOcupado)
            {
                E7.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (E7.BackColor == colorNoSeleccionado)
            {
                E7.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (E8.BackColor == colorOcupado)
            {
                E8.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (E8.BackColor == colorNoSeleccionado)
            {
                E8.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (E9.BackColor == colorOcupado)
            {
                E9.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (E9.BackColor == colorNoSeleccionado)
            {
                E9.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (E10.BackColor == colorOcupado)
            {
                E10.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (E10.BackColor == colorNoSeleccionado)
            {
                E10.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (E11.BackColor == colorOcupado)
            {
                E11.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (E11.BackColor == colorNoSeleccionado)
            {
                E11.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (E12.BackColor == colorOcupado)
            {
                E12.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (E12.BackColor == colorNoSeleccionado)
            {
                E12.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (F1.BackColor == colorOcupado)
            {
                F1.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (F1.BackColor == colorNoSeleccionado)
            {
                F1.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (F2.BackColor == colorOcupado)
            {
                F2.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (F2.BackColor == colorNoSeleccionado)
            {
                F2.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (F3.BackColor == colorOcupado)
            {
                F3.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (F3.BackColor == colorNoSeleccionado)
            {
                F3.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (F4.BackColor == colorOcupado)
            {
                F4.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (F4.BackColor == colorNoSeleccionado)
            {
                F4.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (F5.BackColor == colorOcupado)
            {
                F5.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (F5.BackColor == colorNoSeleccionado)
            {
                F5.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (F6.BackColor == colorOcupado)
            {
                F6.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (F6.BackColor == colorNoSeleccionado)
            {
                F6.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (F7.BackColor == colorOcupado)
            {
                F7.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (F7.BackColor == colorNoSeleccionado)
            {
                F7.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (F8.BackColor == colorOcupado)
            {
                F8.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (F8.BackColor == colorNoSeleccionado)
            {
                F8.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (F9.BackColor == colorOcupado)
            {
                F9.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (F9.BackColor == colorNoSeleccionado)
            {
                F9.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (F10.BackColor == colorOcupado)
            {
                F10.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (F10.BackColor == colorNoSeleccionado)
            {
                F10.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (F11.BackColor == colorOcupado)
            {
                F11.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (F11.BackColor == colorNoSeleccionado)
            {
                F11.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }
            if (F12.BackColor == colorOcupado)
            {
                F12.BackColor = colorOcupado;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
            }
            else if (F12.BackColor == colorNoSeleccionado)
            {
                F12.BackColor = colorNoSeleccionado; // Asegura que el color inicial sea rojo
            }

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (A1.BackColor == colorSeleccionado)
            {
                A1.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (A1.BackColor == colorOcupado)
            {
                A1.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (A2.BackColor == colorSeleccionado)
            {
                A2.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (A2.BackColor == colorOcupado)
            {
                A2.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (A3.BackColor == colorSeleccionado)
            {
                A3.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (A3.BackColor == colorOcupado)
            {
                A3.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (A4.BackColor == colorSeleccionado)
            {
                A4.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (A4.BackColor == colorOcupado)
            {
                A4.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (A5.BackColor == colorSeleccionado)
            {
                A5.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (A5.BackColor == colorOcupado)
            {
                A5.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (A6.BackColor == colorSeleccionado)
            {
                A6.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (A6.BackColor == colorOcupado)
            {
                A6.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (A7.BackColor == colorSeleccionado)
            {
                A7.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (A7.BackColor == colorOcupado)
            {
                A7.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (A8.BackColor == colorSeleccionado)
            {
                A8.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (A8.BackColor == colorOcupado)
            {
                A8.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (A9.BackColor == colorSeleccionado)
            {
                A9.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (A9.BackColor == colorOcupado)
            {
                A9.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (A10.BackColor == colorSeleccionado)
            {
                A10.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (A10.BackColor == colorOcupado)
            {
                A10.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (A11.BackColor == colorSeleccionado)
            {
                A11.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (A11.BackColor == colorOcupado)
            {
                A11.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (A12.BackColor == colorSeleccionado)
            {
                A12.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (A12.BackColor == colorOcupado)
            {
                A12.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (B1.BackColor == colorSeleccionado)
            {
                B1.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (B1.BackColor == colorOcupado)
            {
                B1.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (B2.BackColor == colorSeleccionado)
            {
                B2.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (B2.BackColor == colorOcupado)
            {
                B2.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (B3.BackColor == colorSeleccionado)
            {
                B3.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (B3.BackColor == colorOcupado)
            {
                B3.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (B4.BackColor == colorSeleccionado)
            {
                B4.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (B4.BackColor == colorOcupado)
            {
                B4.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (B5.BackColor == colorSeleccionado)
            {
                B5.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (B5.BackColor == colorOcupado)
            {
                B5.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (B6.BackColor == colorSeleccionado)
            {
                B6.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (B6.BackColor == colorOcupado)
            {
                B6.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (B7.BackColor == colorSeleccionado)
            {
                B7.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (B7.BackColor == colorOcupado)
            {
                B7.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (B8.BackColor == colorSeleccionado)
            {
                B8.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (B8.BackColor == colorOcupado)
            {
                B8.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (B9.BackColor == colorSeleccionado)
            {
                B9.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (B9.BackColor == colorOcupado)
            {
                B9.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (B10.BackColor == colorSeleccionado)
            {
                B10.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (B10.BackColor == colorOcupado)
            {
                B10.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (B11.BackColor == colorSeleccionado)
            {
                B11.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (B11.BackColor == colorOcupado)
            {
                B11.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (B12.BackColor == colorSeleccionado)
            {
                B12.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (B12.BackColor == colorOcupado)
            {
                B12.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (C1.BackColor == colorSeleccionado)
            {
                C1.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (C1.BackColor == colorOcupado)
            {
                C1.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (C2.BackColor == colorSeleccionado)
            {
                C2.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (C2.BackColor == colorOcupado)
            {
                C2.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (C3.BackColor == colorSeleccionado)
            {
                C3.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (C3.BackColor == colorOcupado)
            {
                C3.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (C4.BackColor == colorSeleccionado)
            {
                C4.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (C4.BackColor == colorOcupado)
            {
                C4.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (C5.BackColor == colorSeleccionado)
            {
                C5.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (C5.BackColor == colorOcupado)
            {
                C5.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (C6.BackColor == colorSeleccionado)
            {
                C6.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (C6.BackColor == colorOcupado)
            {
                C6.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (C7.BackColor == colorSeleccionado)
            {
                C7.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (C7.BackColor == colorOcupado)
            {
                C7.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (C8.BackColor == colorSeleccionado)
            {
                C8.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (C8.BackColor == colorOcupado)
            {
                C8.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (C9.BackColor == colorSeleccionado)
            {
                C9.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (C9.BackColor == colorOcupado)
            {
                C9.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (C10.BackColor == colorSeleccionado)
            {
                C10.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (C10.BackColor == colorOcupado)
            {
                C10.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (C11.BackColor == colorSeleccionado)
            {
                C11.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (C11.BackColor == colorOcupado)
            {
                C11.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (C12.BackColor == colorSeleccionado)
            {
                C12.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (C12.BackColor == colorOcupado)
            {
                C12.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (D1.BackColor == colorSeleccionado)
            {
                D1.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (D1.BackColor == colorOcupado)
            {
                D1.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (D2.BackColor == colorSeleccionado)
            {
                D2.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (D2.BackColor == colorOcupado)
            {
                D2.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (D3.BackColor == colorSeleccionado)
            {
                D3.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (D3.BackColor == colorOcupado)
            {
                D3.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (D4.BackColor == colorSeleccionado)
            {
                D4.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (D4.BackColor == colorOcupado)
            {
                D4.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (D5.BackColor == colorSeleccionado)
            {
                D5.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (D5.BackColor == colorOcupado)
            {
                D5.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (D6.BackColor == colorSeleccionado)
            {
                D6.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (D6.BackColor == colorOcupado)
            {
                D6.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (D7.BackColor == colorSeleccionado)
            {
                D7.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (D7.BackColor == colorOcupado)
            {
                D7.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (D8.BackColor == colorSeleccionado)
            {
                D8.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (D8.BackColor == colorOcupado)
            {
                D8.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (D9.BackColor == colorSeleccionado)
            {
                D9.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (D9.BackColor == colorOcupado)
            {
                D9.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (D10.BackColor == colorSeleccionado)
            {
                D10.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (D10.BackColor == colorOcupado)
            {
                D10.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (D11.BackColor == colorSeleccionado)
            {
                D11.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (D11.BackColor == colorOcupado)
            {
                D11.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (D12.BackColor == colorSeleccionado)
            {
                D12.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (D12.BackColor == colorOcupado)
            {
                D12.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (E1.BackColor == colorSeleccionado)
            {
                E1.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (E1.BackColor == colorOcupado)
            {
                E1.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (E2.BackColor == colorSeleccionado)
            {
                E2.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (E2.BackColor == colorOcupado)
            {
                E2.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (E3.BackColor == colorSeleccionado)
            {
                E3.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (E3.BackColor == colorOcupado)
            {
                E3.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (E4.BackColor == colorSeleccionado)
            {
                E4.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (E4.BackColor == colorOcupado)
            {
                E4.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (E5.BackColor == colorSeleccionado)
            {
                E5.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (E5.BackColor == colorOcupado)
            {
                E5.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (E6.BackColor == colorSeleccionado)
            {
                E6.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (E6.BackColor == colorOcupado)
            {
                E6.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (E7.BackColor == colorSeleccionado)
            {
                E7.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (E7.BackColor == colorOcupado)
            {
                E7.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (E8.BackColor == colorSeleccionado)
            {
                E8.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (E8.BackColor == colorOcupado)
            {
                E8.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (E9.BackColor == colorSeleccionado)
            {
                E9.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (E9.BackColor == colorOcupado)
            {
                E9.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (E10.BackColor == colorSeleccionado)
            {
                E10.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (E10.BackColor == colorOcupado)
            {
                E10.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (E11.BackColor == colorSeleccionado)
            {
                E11.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (E11.BackColor == colorOcupado)
            {
                E11.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (E12.BackColor == colorSeleccionado)
            {
                E12.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (E12.BackColor == colorOcupado)
            {
                E12.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (F1.BackColor == colorSeleccionado)
            {
                F1.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (F1.BackColor == colorOcupado)
            {
                F1.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (F2.BackColor == colorSeleccionado)
            {
                F2.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (F2.BackColor == colorOcupado)
            {
                F2.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (F3.BackColor == colorSeleccionado)
            {
                F3.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (F3.BackColor == colorOcupado)
            {
                F3.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (F4.BackColor == colorSeleccionado)
            {
                F4.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (F4.BackColor == colorOcupado)
            {
                F4.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (F5.BackColor == colorSeleccionado)
            {
                F5.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (F5.BackColor == colorOcupado)
            {
                F5.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (F6.BackColor == colorSeleccionado)
            {
                F6.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (F6.BackColor == colorOcupado)
            {
                F6.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (F7.BackColor == colorSeleccionado)
            {
                F7.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (F7.BackColor == colorOcupado)
            {
                F7.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (F8.BackColor == colorSeleccionado)
            {
                F8.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (F8.BackColor == colorOcupado)
            {
                F8.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (F9.BackColor == colorSeleccionado)
            {
                F9.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (F9.BackColor == colorOcupado)
            {
                F9.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (F10.BackColor == colorSeleccionado)
            {
                F10.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (F10.BackColor == colorOcupado)
            {
                F10.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (F11.BackColor == colorSeleccionado)
            {
                F11.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (F11.BackColor == colorOcupado)
            {
                F11.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            if (F12.BackColor == colorSeleccionado)
            {
                F12.BackColor = colorNoSeleccionado; // Vuelve a rojo
                sillasselect = 0;
                valortotal = 0;
            }
            else if (F12.BackColor == colorOcupado)
            {
                F12.BackColor = colorOcupado; // Mantiene verde si está ocupado
                sillasselect = 0;
                valortotal = 0;
            }
            Application.OpenForms["Inicio"].Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

       
        private void A1_Click(object sender, EventArgs e)
        {
            if (A1.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("A1");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    A1.BackColor = colorSeleccionado;
                }
            }
            else if (A1.BackColor == colorSeleccionado)
            {
                lista.Remove("A1");
                if (sillasselect > 0) sillasselect--;
                if (valortotal >= valorsilla) valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                A1.BackColor = colorNoSeleccionado;
            }
            else if (A1.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void A2_Click(object sender, EventArgs e)
        {
            if (A2.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("A2");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    A2.BackColor = colorSeleccionado;
                }
            }
            else if (A2.BackColor == colorSeleccionado)
            {
                lista.Remove("A2");
                if (sillasselect > 0) sillasselect--;
                if (valortotal >= valorsilla) valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                A2.BackColor = colorNoSeleccionado;
            }
            else if (A2.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void Confirmar_Click(object sender, EventArgs e)
        {

            {
                for (int i = 0; i < sillas.Length; i++)
                {
                    if (sillas[i].BackColor == colorSeleccionado)
                    {
                        sillas[i].BackColor = colorOcupado;
                        EstadoSala1.SillasOcupadas[i] = true;
                        EstadoSala1.Ocupadas++;
                    }
                }
                // Actualizar contador global y en pantalla
                lblOcupadas.Text = EstadoSala1.Ocupadas.ToString();
            }
           if (lista.Count == 0)
            {
                MessageBox.Show("Por favor, seleccione al menos una silla",
                                "Error de Entrada", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (A1.BackColor == colorSeleccionado)
                {
                    A1.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                  

                }

                if (A2.BackColor == colorSeleccionado)
                {
                    A2.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada

                }
                if (A3.BackColor == colorSeleccionado)
                {
                    A3.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1;

                }
                if (A4.BackColor == colorSeleccionado)
                {
                    A4.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1;

                }
                if (A5.BackColor == colorSeleccionado)
                {
                    A5.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1;

                }
                if (A6.BackColor == colorSeleccionado)
                {
                    A6.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1;

                }
                if (A7.BackColor == colorSeleccionado)
                {
                    A7.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1;
                }
                if (A8.BackColor == colorSeleccionado)
                {
                    A8.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1;
                }
                if (A9.BackColor == colorSeleccionado)
                {
                    A9.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                }
                if (A10.BackColor == colorSeleccionado)
                {
                    A10.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                }
                if (A11.BackColor == colorSeleccionado)
                {
                    A11.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                }
                if (A12.BackColor == colorSeleccionado)
                {
                    A12.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                }
                if (B1.BackColor == colorSeleccionado)
                {
                    B1.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                }
                if (B2.BackColor == colorSeleccionado)
                {
                    B2.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                }
                if (B3.BackColor == colorSeleccionado)
                {
                    B3.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                }
                if (B4.BackColor == colorSeleccionado)
                {
                    B4.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                }
                if (B5.BackColor == colorSeleccionado)
                {
                    B5.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                }
                if (B6.BackColor == colorSeleccionado)
                {
                    B6.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                }
                if (B7.BackColor == colorSeleccionado)
                {
                    B7.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                }
                if (B8.BackColor == colorSeleccionado)
                {
                    B8.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                }
                if (B9.BackColor == colorSeleccionado)
                {
                    B9.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                }
                if (B10.BackColor == colorSeleccionado)
                {
                    B10.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                }
                if (B11.BackColor == colorSeleccionado)
                {
                    B11.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                }
                if (B12.BackColor == colorSeleccionado)
                {
                    B12.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                }
                if (C1.BackColor == colorSeleccionado)
                {
                    C1.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                }
                if (C2.BackColor == colorSeleccionado)
                {
                    C2.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                }
                if (C3.BackColor == colorSeleccionado)
                {
                    C3.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                }
                if (C4.BackColor == colorSeleccionado)
                {
                    C4.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                }
                if (C5.BackColor == colorSeleccionado)
                {
                    C5.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                }
                if (C6.BackColor == colorSeleccionado)
                {
                    C6.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                }
                if (C7.BackColor == colorSeleccionado)
                {
                    C7.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                }
                if (C8.BackColor == colorSeleccionado)
                {
                    C8.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                }
                if (C9.BackColor == colorSeleccionado)
                {
                    C9.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                }
                if (C10.BackColor == colorSeleccionado)
                {
                    C10.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                }
                if (C11.BackColor == colorSeleccionado)
                {
                    C11.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                }
                if (C12.BackColor == colorSeleccionado)
                {
                    C12.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                }
                if (D1.BackColor == colorSeleccionado)
                {
                    D1.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                }
                if (D2.BackColor == colorSeleccionado)
                {
                    D2.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                }
                if (D3.BackColor == colorSeleccionado)
                {
                    D3.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                }
                if (D4.BackColor == colorSeleccionado)
                {
                    D4.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                }
                if (D5.BackColor == colorSeleccionado)
                {
                    D5.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                }
                if (D6.BackColor == colorSeleccionado)
                {
                    D6.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                }
                if (D7.BackColor == colorSeleccionado)
                {
                    D7.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                }
                if (D8.BackColor == colorSeleccionado)
                {
                    D8.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                }
                if (D9.BackColor == colorSeleccionado)
                {
                    D9.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                }
                if (D10.BackColor == colorSeleccionado)
                {
                    D10.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                }
                if (D11.BackColor == colorSeleccionado)
                {
                    D11.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                }
                if (D12.BackColor == colorSeleccionado)
                {
                    D12.BackColor = colorOcupado; // Cambia a verde
                    valortotal -= valorsilla; // Resta el valor de la silla ocupada
                    sillasselect -= 1; // Resta una silla seleccionada
                }




                decimal total = sillasselect * valorsilla;
                Tickete confirmar = new Tickete();
                confirmar.NombrePelicula = "Elemental";
                confirmar.ValorTotal = total;
                confirmar.SillasCompradas = new List<string>(lista);

                this.Hide();
                confirmar.Show();

            }
        }

        private void A3_Click(object sender, EventArgs e)
        {
            if (A3.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("A3");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    A3.BackColor = colorSeleccionado;
                }
            }
            else if (A3.BackColor == colorSeleccionado)
            {
                lista.Remove("A3");
                if (sillasselect > 0) sillasselect--;
                if (valortotal >= valorsilla) valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                A3.BackColor = colorNoSeleccionado;
            }
            else if (A3.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void A4_Click(object sender, EventArgs e)
        {
            if (A4.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("A4");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    A4.BackColor = colorSeleccionado;
                }
            }
            else if (A4.BackColor == colorSeleccionado)
            {
                lista.Remove("A4");
                if (sillasselect > 0) sillasselect--;
                if (valortotal >= valorsilla) valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                A4.BackColor = colorNoSeleccionado;
            }
            else if (A4.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void A5_Click(object sender, EventArgs e)
        {
            if (A5.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("A5");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    A5.BackColor = colorSeleccionado;
                }
            }
            else if (A5.BackColor == colorSeleccionado)
            {
                lista.Remove("A5");
                if (sillasselect > 0) sillasselect--;
                if (valortotal >= valorsilla) valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                A5.BackColor = colorNoSeleccionado;
            }
            else if (A5.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void A6_Click(object sender, EventArgs e)
        {
            if (A6.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("A6");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    A6.BackColor = colorSeleccionado;
                }
            }
            else if (A6.BackColor == colorSeleccionado)
            {
                lista.Remove("A6");
                if (sillasselect > 0) sillasselect--;
                if (valortotal >= valorsilla) valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                A6.BackColor = colorNoSeleccionado;
            }
            else if (A6.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void A7_Click(object sender, EventArgs e)
        {
            if (A7.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("A7");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    A7.BackColor = colorSeleccionado;
                }
            }
            else if (A7.BackColor == colorSeleccionado)
            {
                lista.Remove("A7");
                if (sillasselect > 0) sillasselect--;
                if (valortotal >= valorsilla) valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                A7.BackColor = colorNoSeleccionado;
            }
            else if (A7.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void A8_Click(object sender, EventArgs e)
        {
            if (A8.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("A8");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    A8.BackColor = colorSeleccionado;
                }
            }
            else if (A8.BackColor == colorSeleccionado)
            {
                lista.Remove("A8");
                if (sillasselect > 0) sillasselect--;
                if (valortotal >= valorsilla) valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                A8.BackColor = colorNoSeleccionado;
            }
            else if (A8.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void A9_Click(object sender, EventArgs e)
        {
            if (A9.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("A9");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    A9.BackColor = colorSeleccionado;
                }
            }
            else if (A9.BackColor == colorSeleccionado)
            {
                lista.Remove("A9");
                if (sillasselect > 0) sillasselect--;
                if (valortotal >= valorsilla) valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                A9.BackColor = colorNoSeleccionado;
            }
            else if (A9.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void A10_Click(object sender, EventArgs e)
        {
            if (A10.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("A10");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    A10.BackColor = colorSeleccionado;
                }
            }
            else if (A10.BackColor == colorSeleccionado)
            {
                lista.Remove("A10");
                if (sillasselect > 0) sillasselect--;
                if (valortotal >= valorsilla) valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                A10.BackColor = colorNoSeleccionado;
            }
            else if (A10.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void A11_Click(object sender, EventArgs e)
        {
            if (A11.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("A11");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    A11.BackColor = colorSeleccionado;
                }
            }
            else if (A11.BackColor == colorSeleccionado)
            {
                lista.Remove("A11");
                if (sillasselect > 0) sillasselect--;
                if (valortotal >= valorsilla) valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                A11.BackColor = colorNoSeleccionado;
            }
            else if (A11.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void A12_Click(object sender, EventArgs e)
        {
            if (A12.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("A12");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    A12.BackColor = colorSeleccionado;
                }
            }
            else if (A12.BackColor == colorSeleccionado)
            {
                lista.Remove("A12");
                if (sillasselect > 0) sillasselect--;
                if (valortotal >= valorsilla) valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                A12.BackColor = colorNoSeleccionado;
            }
            else if (A12.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

     private void B1_Click(object sender, EventArgs e)
{
    if (B1.BackColor == colorNoSeleccionado)
    {
        if (sillasselect >= 8)
        {
            MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        else
        {
            lista.Add("B1");
            sillasselect++;
            valortotal += valorsilla;
            lblSelec.Text = sillasselect.ToString();
            lblValor.Text = valortotal.ToString();
            B1.BackColor = colorSeleccionado;
        }
    }
    else if (B1.BackColor == colorSeleccionado)
    {
        lista.Remove("B1");
        sillasselect--;
        valortotal -= valorsilla;
        lblSelec.Text = sillasselect.ToString();
        lblValor.Text = valortotal.ToString();
        B1.BackColor = colorNoSeleccionado;
    }
    else if (B1.BackColor == colorOcupado)
    {
        MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}

private void B2_Click(object sender, EventArgs e)
{
    if (B2.BackColor == colorNoSeleccionado)
    {
        if (sillasselect >= 8)
        {
            MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        else
        {
            lista.Add("B2");
            sillasselect++;
            valortotal += valorsilla;
            lblSelec.Text = sillasselect.ToString();
            lblValor.Text = valortotal.ToString();
            B2.BackColor = colorSeleccionado;
        }
    }
    else if (B2.BackColor == colorSeleccionado)
    {
        lista.Remove("B2");
        sillasselect--;
        valortotal -= valorsilla;
        lblSelec.Text = sillasselect.ToString();
        lblValor.Text = valortotal.ToString();
        B2.BackColor = colorNoSeleccionado;
    }
    else if (B2.BackColor == colorOcupado)
    {
        MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}

private void B3_Click(object sender, EventArgs e)
{
    if (B3.BackColor == colorNoSeleccionado)
    {
        if (sillasselect >= 8)
        {
            MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        else
        {
            lista.Add("B3");
            sillasselect++;
            valortotal += valorsilla;
            lblSelec.Text = sillasselect.ToString();
            lblValor.Text = valortotal.ToString();
            B3.BackColor = colorSeleccionado;
        }
    }
    else if (B3.BackColor == colorSeleccionado)
    {
        lista.Remove("B3");
        sillasselect--;
        valortotal -= valorsilla;
        lblSelec.Text = sillasselect.ToString();
        lblValor.Text = valortotal.ToString();
        B3.BackColor = colorNoSeleccionado;
    }
    else if (B3.BackColor == colorOcupado)
    {
        MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}

private void B4_Click(object sender, EventArgs e)
{
    if (B4.BackColor == colorNoSeleccionado)
    {
        if (sillasselect >= 8)
        {
            MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        else
        {
            lista.Add("B4");
            sillasselect++;
            valortotal += valorsilla;
            lblSelec.Text = sillasselect.ToString();
            lblValor.Text = valortotal.ToString();
            B4.BackColor = colorSeleccionado;
        }
    }
    else if (B4.BackColor == colorSeleccionado)
    {
        lista.Remove("B4");
        sillasselect--;
        valortotal -= valorsilla;
        lblSelec.Text = sillasselect.ToString();
        lblValor.Text = valortotal.ToString();
        B4.BackColor = colorNoSeleccionado;
    }
    else if (B4.BackColor == colorOcupado)
    {
        MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}

private void B5_Click(object sender, EventArgs e)
{
    if (B5.BackColor == colorNoSeleccionado)
    {
        if (sillasselect >= 8)
        {
            MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        else
        {
            lista.Add("B5");
            sillasselect++;
            valortotal += valorsilla;
            lblSelec.Text = sillasselect.ToString();
            lblValor.Text = valortotal.ToString();
            B5.BackColor = colorSeleccionado;
        }
    }
    else if (B5.BackColor == colorSeleccionado)
    {
        lista.Remove("B5");
        sillasselect--;
        valortotal -= valorsilla;
        lblSelec.Text = sillasselect.ToString();
        lblValor.Text = valortotal.ToString();
        B5.BackColor = colorNoSeleccionado;
    }
    else if (B5.BackColor == colorOcupado)
    {
        MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}

private void B6_Click(object sender, EventArgs e)
{
    if (B6.BackColor == colorNoSeleccionado)
    {
        if (sillasselect >= 8)
        {
            MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        else
        {
            lista.Add("B6");
            sillasselect++;
            valortotal += valorsilla;
            lblSelec.Text = sillasselect.ToString();
            lblValor.Text = valortotal.ToString();
            B6.BackColor = colorSeleccionado;
        }
    }
    else if (B6.BackColor == colorSeleccionado)
    {
        lista.Remove("B6");
        sillasselect--;
        valortotal -= valorsilla;
        lblSelec.Text = sillasselect.ToString();
        lblValor.Text = valortotal.ToString();
        B6.BackColor = colorNoSeleccionado;
    }
    else if (B6.BackColor == colorOcupado)
    {
        MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}

private void B7_Click(object sender, EventArgs e)
{
    if (B7.BackColor == colorNoSeleccionado)
    {
        if (sillasselect >= 8)
        {
            MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        else
        {
            lista.Add("B7");
            sillasselect++;
            valortotal += valorsilla;
            lblSelec.Text = sillasselect.ToString();
            lblValor.Text = valortotal.ToString();
            B7.BackColor = colorSeleccionado;
        }
    }
    else if (B7.BackColor == colorSeleccionado)
    {
        lista.Remove("B7");
        sillasselect--;
        valortotal -= valorsilla;
        lblSelec.Text = sillasselect.ToString();
        lblValor.Text = valortotal.ToString();
        B7.BackColor = colorNoSeleccionado;
    }
    else if (B7.BackColor == colorOcupado)
    {
        MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}

private void B8_Click(object sender, EventArgs e)
{
    if (B8.BackColor == colorNoSeleccionado)
    {
        if (sillasselect >= 8)
        {
            MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        else
        {
            lista.Add("B8");
            sillasselect++;
            valortotal += valorsilla;
            lblSelec.Text = sillasselect.ToString();
            lblValor.Text = valortotal.ToString();
            B8.BackColor = colorSeleccionado;
        }
    }
    else if (B8.BackColor == colorSeleccionado)
    {
        lista.Remove("B8");
        sillasselect--;
        valortotal -= valorsilla;
        lblSelec.Text = sillasselect.ToString();
        lblValor.Text = valortotal.ToString();
        B8.BackColor = colorNoSeleccionado;
    }
    else if (B8.BackColor == colorOcupado)
    {
        MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}

private void B9_Click(object sender, EventArgs e)
{
    if (B9.BackColor == colorNoSeleccionado)
    {
        if (sillasselect >= 8)
        {
            MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        else
        {
            lista.Add("B9");
            sillasselect++;
            valortotal += valorsilla;
            lblSelec.Text = sillasselect.ToString();
            lblValor.Text = valortotal.ToString();
            B9.BackColor = colorSeleccionado;
        }
    }
    else if (B9.BackColor == colorSeleccionado)
    {
        lista.Remove("B9");
        sillasselect--;
        valortotal -= valorsilla;
        lblSelec.Text = sillasselect.ToString();
        lblValor.Text = valortotal.ToString();
        B9.BackColor = colorNoSeleccionado;
    }
    else if (B9.BackColor == colorOcupado)
    {
        MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}

private void B10_Click(object sender, EventArgs e)
{
    if (B10.BackColor == colorNoSeleccionado)
    {
        if (sillasselect >= 8)
        {
            MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        else
        {
            lista.Add("B10");
            sillasselect++;
            valortotal += valorsilla;
            lblSelec.Text = sillasselect.ToString();
            lblValor.Text = valortotal.ToString();
            B10.BackColor = colorSeleccionado;
        }
    }
    else if (B10.BackColor == colorSeleccionado)
    {
        lista.Remove("B10");
        sillasselect--;
        valortotal -= valorsilla;
        lblSelec.Text = sillasselect.ToString();
        lblValor.Text = valortotal.ToString();
        B10.BackColor = colorNoSeleccionado;
    }
    else if (B10.BackColor == colorOcupado)
    {
        MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}

private void B11_Click(object sender, EventArgs e)
{
    if (B11.BackColor == colorNoSeleccionado)
    {
        if (sillasselect >= 8)
        {
            MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        else
        {
            lista.Add("B11");
            sillasselect++;
            valortotal += valorsilla;
            lblSelec.Text = sillasselect.ToString();
            lblValor.Text = valortotal.ToString();
            B11.BackColor = colorSeleccionado;
        }
    }
    else if (B11.BackColor == colorSeleccionado)
    {
        lista.Remove("B11");
        sillasselect--;
        valortotal -= valorsilla;
        lblSelec.Text = sillasselect.ToString();
        lblValor.Text = valortotal.ToString();
        B11.BackColor = colorNoSeleccionado;
    }
    else if (B11.BackColor == colorOcupado)
    {
        MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}

private void B12_Click(object sender, EventArgs e)
{
    if (B12.BackColor == colorNoSeleccionado)
    {
        if (sillasselect >= 8)
        {
            MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        else
        {
            lista.Add("B12");
            sillasselect++;
            valortotal += valorsilla;
            lblSelec.Text = sillasselect.ToString();
            lblValor.Text = valortotal.ToString();
            B12.BackColor = colorSeleccionado;
        }
    }
    else if (B12.BackColor == colorSeleccionado)
    {
        lista.Remove("B12");
        sillasselect--;
        valortotal -= valorsilla;
        lblSelec.Text = sillasselect.ToString();
        lblValor.Text = valortotal.ToString();
        B12.BackColor = colorNoSeleccionado;
    }
    else if (B12.BackColor == colorOcupado)
    {
        MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}


        private void C1_Click(object sender, EventArgs e)
        {
            if (C1.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("C1");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    C1.BackColor = colorSeleccionado;
                }
            }
            else if (C1.BackColor == colorSeleccionado)
            {
                lista.Remove("C1");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                C1.BackColor = colorNoSeleccionado;
            }
            else if (C1.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void C2_Click(object sender, EventArgs e)
        {
            if (C2.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("C2");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    C2.BackColor = colorSeleccionado;
                }
            }
            else if (C2.BackColor == colorSeleccionado)
            {
                lista.Remove("C2");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                C2.BackColor = colorNoSeleccionado;
            }
            else if (C2.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void C3_Click(object sender, EventArgs e)
        {
            if (C3.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("C3");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    C3.BackColor = colorSeleccionado;
                }
            }
            else if (C3.BackColor == colorSeleccionado)
            {
                lista.Remove("C3");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                C3.BackColor = colorNoSeleccionado;
            }
            else if (C3.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void C4_Click(object sender, EventArgs e)
        {
            if (C4.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("C4");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    C4.BackColor = colorSeleccionado;
                }
            }
            else if (C4.BackColor == colorSeleccionado)
            {
                lista.Remove("C4");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                C4.BackColor = colorNoSeleccionado;
            }
            else if (C4.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void C5_Click(object sender, EventArgs e)
        {
            if (C5.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("C5");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    C5.BackColor = colorSeleccionado;
                }
            }
            else if (C5.BackColor == colorSeleccionado)
            {
                lista.Remove("C5");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                C5.BackColor = colorNoSeleccionado;
            }
            else if (C5.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void C6_Click(object sender, EventArgs e)
        {
            if (C6.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("C6");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    C6.BackColor = colorSeleccionado;
                }
            }
            else if (C6.BackColor == colorSeleccionado)
            {
                lista.Remove("C6");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                C6.BackColor = colorNoSeleccionado;
            }
            else if (C6.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void C7_Click(object sender, EventArgs e)
        {
            if (C7.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("C7");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    C7.BackColor = colorSeleccionado;
                }
            }
            else if (C7.BackColor == colorSeleccionado)
            {
                lista.Remove("C7");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                C7.BackColor = colorNoSeleccionado;
            }
            else if (C7.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void C8_Click(object sender, EventArgs e)
        {
            if (C8.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("C8");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    C8.BackColor = colorSeleccionado;
                }
            }
            else if (C8.BackColor == colorSeleccionado)
            {
                lista.Remove("C8");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                C8.BackColor = colorNoSeleccionado;
            }
            else if (C8.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void C9_Click(object sender, EventArgs e)
        {
            if (C9.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("C9");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    C9.BackColor = colorSeleccionado;
                }
            }
            else if (C9.BackColor == colorSeleccionado)
            {
                lista.Remove("C9");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                C9.BackColor = colorNoSeleccionado;
            }
            else if (C9.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void C10_Click(object sender, EventArgs e)
        {
            if (C10.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("C10");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    C10.BackColor = colorSeleccionado;
                }
            }
            else if (C10.BackColor == colorSeleccionado)
            {
                lista.Remove("C10");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                C10.BackColor = colorNoSeleccionado;
            }
            else if (C10.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void C11_Click(object sender, EventArgs e)
        {
            if (C11.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("C11");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    C11.BackColor = colorSeleccionado;
                }
            }
            else if (C11.BackColor == colorSeleccionado)
            {
                lista.Remove("C11");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                C11.BackColor = colorNoSeleccionado;
            }
            else if (C11.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void C12_Click(object sender, EventArgs e)
        {
            if (C12.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("C12");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    C12.BackColor = colorSeleccionado;
                }
            }
            else if (C12.BackColor == colorSeleccionado)
            {
                lista.Remove("C12");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                C12.BackColor = colorNoSeleccionado;
            }
            else if (C12.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void D1_Click(object sender, EventArgs e)
        {
            if (D1.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("D1");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    D1.BackColor = colorSeleccionado;
                }
            }
            else if (D1.BackColor == colorSeleccionado)
            {
                lista.Remove("D1");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                D1.BackColor = colorNoSeleccionado;
            }
            else if (D1.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void D2_Click(object sender, EventArgs e)
        {
            if (D2.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("D2");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    D2.BackColor = colorSeleccionado;
                }
            }
            else if (D2.BackColor == colorSeleccionado)
            {
                lista.Remove("D2");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                D2.BackColor = colorNoSeleccionado;
            }
            else if (D2.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void D3_Click(object sender, EventArgs e)
        {
            if (D3.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("D3");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    D3.BackColor = colorSeleccionado;
                }
            }
            else if (D3.BackColor == colorSeleccionado)
            {
                lista.Remove("D3");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                D3.BackColor = colorNoSeleccionado;
            }
            else if (D3.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void D4_Click(object sender, EventArgs e)
        {
            if (D4.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("D4");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    D4.BackColor = colorSeleccionado;
                }
            }
            else if (D4.BackColor == colorSeleccionado)
            {
                lista.Remove("D4");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                D4.BackColor = colorNoSeleccionado;
            }
            else if (D4.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void D5_Click(object sender, EventArgs e)
        {
            if (D5.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("D5");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    D5.BackColor = colorSeleccionado;
                }
            }
            else if (D5.BackColor == colorSeleccionado)
            {
                lista.Remove("D5");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                D5.BackColor = colorNoSeleccionado;
            }
            else if (D5.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void D6_Click(object sender, EventArgs e)
        {
            if (D6.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("D6");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    D6.BackColor = colorSeleccionado;
                }
            }
            else if (D6.BackColor == colorSeleccionado)
            {
                lista.Remove("D6");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                D6.BackColor = colorNoSeleccionado;
            }
            else if (D6.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void D7_Click(object sender, EventArgs e)
        {
            if (D7.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("D7");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    D7.BackColor = colorSeleccionado;
                }
            }
            else if (D7.BackColor == colorSeleccionado)
            {
                lista.Remove("D7");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                D7.BackColor = colorNoSeleccionado;
            }
            else if (D7.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void D8_Click(object sender, EventArgs e)
        {
            if (D8.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("D8");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    D8.BackColor = colorSeleccionado;
                }
            }
            else if (D8.BackColor == colorSeleccionado)
            {
                lista.Remove("D8");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                D8.BackColor = colorNoSeleccionado;
            }
            else if (D8.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void D9_Click(object sender, EventArgs e)
        {
            if (D9.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("D9");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    D9.BackColor = colorSeleccionado;
                }
            }
            else if (D9.BackColor == colorSeleccionado)
            {
                lista.Remove("D9");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                D9.BackColor = colorNoSeleccionado;
            }
            else if (D9.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void D10_Click(object sender, EventArgs e)
        {
            if (D10.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("D10");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    D10.BackColor = colorSeleccionado;
                }
            }
            else if (D10.BackColor == colorSeleccionado)
            {
                lista.Remove("D10");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                D10.BackColor = colorNoSeleccionado;
            }
            else if (D10.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void D11_Click(object sender, EventArgs e)
        {
            if (D11.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("D11");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    D11.BackColor = colorSeleccionado;
                }
            }
            else if (D11.BackColor == colorSeleccionado)
            {
                lista.Remove("D11");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                D11.BackColor = colorNoSeleccionado;
            }
            else if (D11.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void D12_Click(object sender, EventArgs e)
        {
            if (D12.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("D12");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    D12.BackColor = colorSeleccionado;
                }
            }
            else if (D12.BackColor == colorSeleccionado)
            {
                lista.Remove("D12");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                D12.BackColor = colorNoSeleccionado;
            }
            else if (D12.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void E1_Click(object sender, EventArgs e)
        {
            if (E1.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("E1");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    E1.BackColor = colorSeleccionado;
                }
            }
            else if (E1.BackColor == colorSeleccionado)
            {
                lista.Remove("E1");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                E1.BackColor = colorNoSeleccionado;
            }
            else if (E1.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void E2_Click(object sender, EventArgs e)
        {
            if (E2.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("E2");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    E2.BackColor = colorSeleccionado;
                }
            }
            else if (E2.BackColor == colorSeleccionado)
            {
                lista.Remove("E2");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                E2.BackColor = colorNoSeleccionado;
            }
            else if (E2.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void E3_Click(object sender, EventArgs e)
        {
            if (E3.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("E3");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    E3.BackColor = colorSeleccionado;
                }
            }
            else if (E3.BackColor == colorSeleccionado)
            {
                lista.Remove("E3");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                E3.BackColor = colorNoSeleccionado;
            }
            else if (E3.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void E4_Click(object sender, EventArgs e)
        {
            if (E4.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("E4");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    E4.BackColor = colorSeleccionado;
                }
            }
            else if (E4.BackColor == colorSeleccionado)
            {
                lista.Remove("E4");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                E4.BackColor = colorNoSeleccionado;
            }
            else if (E4.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void E5_Click(object sender, EventArgs e)
        {
            if (E5.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("E5");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    E5.BackColor = colorSeleccionado;
                }
            }
            else if (E5.BackColor == colorSeleccionado)
            {
                lista.Remove("E5");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                E5.BackColor = colorNoSeleccionado;
            }
            else if (E5.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void E6_Click(object sender, EventArgs e)
        {
            if (E6.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("E6");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    E6.BackColor = colorSeleccionado;
                }
            }
            else if (E6.BackColor == colorSeleccionado)
            {
                lista.Remove("E6");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                E6.BackColor = colorNoSeleccionado;
            }
            else if (E6.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void E7_Click(object sender, EventArgs e)
        {
            if (E7.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("E7");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    E7.BackColor = colorSeleccionado;
                }
            }
            else if (E7.BackColor == colorSeleccionado)
            {
                lista.Remove("E7");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                E7.BackColor = colorNoSeleccionado;
            }
            else if (E7.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void E8_Click(object sender, EventArgs e)
        {
            if (E8.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("E8");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    E8.BackColor = colorSeleccionado;
                }
            }
            else if (E8.BackColor == colorSeleccionado)
            {
                lista.Remove("E8");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                E8.BackColor = colorNoSeleccionado;
            }
            else if (E8.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void E9_Click(object sender, EventArgs e)
        {
            if (E9.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("E9");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    E9.BackColor = colorSeleccionado;
                }
            }
            else if (E9.BackColor == colorSeleccionado)
            {
                lista.Remove("E9");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                E9.BackColor = colorNoSeleccionado;
            }
            else if (E9.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void E10_Click(object sender, EventArgs e)
        {
            if (E10.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("E10");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    E10.BackColor = colorSeleccionado;
                }
            }
            else if (E10.BackColor == colorSeleccionado)
            {
                lista.Remove("E10");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                E10.BackColor = colorNoSeleccionado;
            }
            else if (E10.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void E11_Click(object sender, EventArgs e)
        {
            if (E11.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("E11");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    E11.BackColor = colorSeleccionado;
                }
            }
            else if (E11.BackColor == colorSeleccionado)
            {
                lista.Remove("E11");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                E11.BackColor = colorNoSeleccionado;
            }
            else if (E11.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void E12_Click(object sender, EventArgs e)
        {
            if (E12.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("E12");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    E12.BackColor = colorSeleccionado;
                }
            }
            else if (E12.BackColor == colorSeleccionado)
            {
                lista.Remove("E12");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                E12.BackColor = colorNoSeleccionado;
            }
            else if (E12.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void F1_Click(object sender, EventArgs e)
        {
            if (F1.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("F1");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    F1.BackColor = colorSeleccionado;
                }
            }
            else if (F1.BackColor == colorSeleccionado)
            {
                lista.Remove("F1");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                F1.BackColor = colorNoSeleccionado;
            }
            else if (F1.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void F2_Click(object sender, EventArgs e)
        {
            if (F2.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("F2");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    F2.BackColor = colorSeleccionado;
                }
            }
            else if (F2.BackColor == colorSeleccionado)
            {
                lista.Remove("F2");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                F2.BackColor = colorNoSeleccionado;
            }
            else if (F2.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void F3_Click(object sender, EventArgs e)
        {
            if (F3.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("F3");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    F3.BackColor = colorSeleccionado;
                }
            }
            else if (F3.BackColor == colorSeleccionado)
            {
                lista.Remove("F3");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                F3.BackColor = colorNoSeleccionado;
            }
            else if (F3.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void F4_Click(object sender, EventArgs e)
        {
            if (F4.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("F4");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    F4.BackColor = colorSeleccionado;
                }
            }
            else if (F4.BackColor == colorSeleccionado)
            {
                lista.Remove("F4");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                F4.BackColor = colorNoSeleccionado;
            }
            else if (F4.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void F5_Click(object sender, EventArgs e)
        {
            if (F5.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("F5");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    F5.BackColor = colorSeleccionado;
                }
            }
            else if (F5.BackColor == colorSeleccionado)
            {
                lista.Remove("F5");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                F5.BackColor = colorNoSeleccionado;
            }
            else if (F5.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void F6_Click(object sender, EventArgs e)
        {
            if (F6.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("F6");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    F6.BackColor = colorSeleccionado;
                }
            }
            else if (F6.BackColor == colorSeleccionado)
            {
                lista.Remove("F6");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                F6.BackColor = colorNoSeleccionado;
            }
            else if (F6.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void F7_Click(object sender, EventArgs e)
        {
            if (F7.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("F7");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    F7.BackColor = colorSeleccionado;
                }
            }
            else if (F7.BackColor == colorSeleccionado)
            {
                lista.Remove("F7");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                F7.BackColor = colorNoSeleccionado;
            }
            else if (F7.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void F8_Click(object sender, EventArgs e)
        {
            if (F8.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("F8");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    F8.BackColor = colorSeleccionado;
                }
            }
            else if (F8.BackColor == colorSeleccionado)
            {
                lista.Remove("F8");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                F8.BackColor = colorNoSeleccionado;
            }
            else if (F8.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void F9_Click(object sender, EventArgs e)
        {
            if (F9.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("F9");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    F9.BackColor = colorSeleccionado;
                }
            }
            else if (F9.BackColor == colorSeleccionado)
            {
                lista.Remove("F9");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                F9.BackColor = colorNoSeleccionado;
            }
            else if (F9.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void F10_Click(object sender, EventArgs e)
        {
            if (F10.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("F10");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    F10.BackColor = colorSeleccionado;
                }
            }
            else if (F10.BackColor == colorSeleccionado)
            {
                lista.Remove("F10");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                F10.BackColor = colorNoSeleccionado;
            }
            else if (F10.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void F11_Click(object sender, EventArgs e)
        {
            if (F11.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("F11");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    F11.BackColor = colorSeleccionado;
                }
            }
            else if (F11.BackColor == colorSeleccionado)
            {
                lista.Remove("F11");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                F11.BackColor = colorNoSeleccionado;
            }
            else if (F11.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void F12_Click(object sender, EventArgs e)
        {
            if (F12.BackColor == colorNoSeleccionado)
            {
                if (sillasselect >= 8)
                {
                    MessageBox.Show("No puedes seleccionar más de 8 sillas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lista.Add("F12");
                    sillasselect++;
                    valortotal += valorsilla;
                    lblSelec.Text = sillasselect.ToString();
                    lblValor.Text = valortotal.ToString();
                    F12.BackColor = colorSeleccionado;
                }
            }
            else if (F12.BackColor == colorSeleccionado)
            {
                lista.Remove("F12");
                sillasselect--;
                valortotal -= valorsilla;
                lblSelec.Text = sillasselect.ToString();
                lblValor.Text = valortotal.ToString();
                F12.BackColor = colorNoSeleccionado;
            }
            else if (F12.BackColor == colorOcupado)
            {
                MessageBox.Show("Esta silla ya está ocupada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}