using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BD;

namespace reservas2
{
    public partial class Form1 : Form
    {
        private nombre nombres = new nombre();
        public Form1()
        {
            InitializeComponent();
            DGV.DataSource = nombres.Lista;

        }

        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void BtAgregar_Click(object sender, EventArgs e)
        {
            DateTime fechaSeleccionada = DtpFecha.Value;
            Nombre Nombre = new Nombre(TxtNombre.Text,fechaSeleccionada);
            
            nombres.insert(Nombre);
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void BtEliminar_Click(object sender, EventArgs e)
        {
            nombres.BorrarTodo();
            DGV.DataSource = null;
            DGV.DataSource = nombres.Lista;
        }
    }
}
