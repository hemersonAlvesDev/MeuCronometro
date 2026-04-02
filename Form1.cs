using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MeuCronometro
{
    public partial class Form1 : Form
    {

        private Stopwatch cronometro;

        public Form1()
        {
            InitializeComponent();
            
            cronometro = new Stopwatch();
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            cronometro.Start(); 
            timer1.Start(); 
        }

        private void btnPausar_Click(object sender, EventArgs e)
        {
            cronometro.Stop(); 
            timer1.Stop(); 
        }

        private void btnZerar_Click(object sender, EventArgs e)
        {
            cronometro.Reset(); /
            lblTempo.Text = "00:00:00.000"; 
            lstVoltas.Items.Clear(); 
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            
            if (cronometro.IsRunning)
            {
                int numeroDaVolta = lstVoltas.Items.Count + 1;
                lstVoltas.Items.Add($"Volta {numeroDaVolta}: {lblTempo.Text}");
            }
        }

        private void lstVoltas_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            
            TimeSpan tempo = cronometro.Elapsed;
            
            lblTempo.Text = string.Format("{0:00}:{1:00}:{2:00}.{3:000}",
            tempo.Hours,
            tempo.Minutes,
            tempo.Seconds,
            tempo.Milliseconds);
        }
    }
}
