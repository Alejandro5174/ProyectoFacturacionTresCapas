using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaNegocios;

namespace Pantallas_Sistema_Facturacion
{
    
    public partial class Frmlogic : Form
    {
        BLLSeguridad seguridad = new BLLSeguridad();
        public Frmlogic()
        {

            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            if (seguridad.ValidarUsuario(txtUsuario.Text, txtClave.Text))
            {
                FrmPrincipal frm = new FrmPrincipal();
                frm.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show("Usuario o clave incorrectos");
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close(); 
        }
    }
}
