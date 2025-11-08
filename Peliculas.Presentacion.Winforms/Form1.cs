using Peliculas.Core.Dtos;
using Peliculas.Presentacion.Winforms.Forms;
using Peliculas.Presentacion.Winforms.Servicios;
using System;
using System.Diagnostics;
using System.Net.Http;
using System.Security.Policy;
using System.Threading.Tasks;

namespace Peliculas.Presentacion.Winforms
{
    public partial class Form1 : Form
    {
        private readonly PeliculaServicio _peliculaServicio;
        private PeliculaDto peliculaDto;
        public Form1()
        {
            InitializeComponent();
            _peliculaServicio = new PeliculaServicio();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {

            var peliculas = await _peliculaServicio.ObtenerPeliculasAsync();
            this.listBox1.DataSource = peliculas;
        }

        private void buttonAgregarNuevo_Click(object sender, EventArgs e)
        {
            FormPelicula formPelicula = new FormPelicula();
            formPelicula.ShowDialog();
        }


        private async void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {

            //if (listBox1.SelectedRows.Count > 0)
            //    try
            //    {
            //        var row = dataGridView1.SelectedRows[0];
            //        peliculaDto = row.DataBoundItem as PeliculaDto;
            //        if (string.IsNullOrEmpty(peliculaDto.Trailer))
            //            buttonAbrirNavegador.Enabled = false;
            //        else
            //            buttonAbrirNavegador.Enabled = true;
            //        picturePoster.Image = await _peliculaServicio.ObtenerImageAsync(peliculaDto.Id);
            //    }
            //    catch (Exception)
            //    {


            //    }
        }

        private void buttonAbrirNavegador_Click(object sender, EventArgs e)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = peliculaDto.Trailer,
                    UseShellExecute = true // Importante en .NET Core
                };
                Process.Start(psi);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo abrir la URL: " + ex.Message);
            }
        }

        private void toolStripStatusLabel1_Click(object sender, EventArgs e)
        {

        }
    }
}
