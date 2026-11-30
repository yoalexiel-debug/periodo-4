using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Actividad2
{
    public partial class Frmmenu : Form
    {

        public Frmmenu()
        {
            InitializeComponent();
        }

        private void Frmmenu_Load(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
        private void saludoToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmsaludo menusaludo = new frmsaludo();
            menusaludo.Show();
        }

        private void menusaludo_Click(object sender, EventArgs e)
        {
            frmsaludo menusaludo = new frmsaludo();
            menusaludo.Show();
        }

        private void menudatospersonales_Click(object sender, EventArgs e)
        {
            frmdataper menudatospersonales = new frmdataper();
            menudatospersonales.Show();

        }

        private void menuopcionesbasicas_Click(object sender, EventArgs e)
        {
            frmopcionesbasicas menuopcionesbasicas = new frmopcionesbasicas();
            menuopcionesbasicas.Show();
        }     
    } 
}
    
  
