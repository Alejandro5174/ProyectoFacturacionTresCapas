using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;

namespace Pantallas_Sistema_Facturacion
{
    public partial class FrmPrincipal : MaterialForm
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void BtnCLientes_Click(object sender, EventArgs e)
        {
            FrmListaClientes listaClientes = new FrmListaClientes();
            AbrirForm(listaClientes);
        }

        private void BtnProductos_Click(object sender, EventArgs e)
        {
            FrmListaProductos listaProductos = new FrmListaProductos();
            AbrirForm(listaProductos);
        }

        private void BtnCategorias_Click(object sender, EventArgs e)
        {
            FrmListaCategorias listaCategoria = new FrmListaCategorias();
            AbrirForm(listaCategoria);
        }

        private void BtnFacturas_Click(object sender, EventArgs e)
        {
            FrmListaFacturas listaFacturas = new FrmListaFacturas();
            AbrirForm(listaFacturas);
        }

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnEmpleados_Click(object sender, EventArgs e)
        {
            FrmListaEmpleados listaEmplados = new FrmListaEmpleados();
            AbrirForm(listaEmplados);
        }

        private void BtnRoles_Click(object sender, EventArgs e)
        {
            FrmRol rol = new FrmRol();
            AbrirForm(rol);
        }

        private void BtnSeguridad_Click(object sender, EventArgs e)
        {
            AbrirForm(new FrmAdministracionUsuarios());
        }
        private void AbrirForm(Form formularioHijo)
        {
            PnlContenedor.Controls.Clear();

            formularioHijo.TopLevel = false;
            formularioHijo.FormBorderStyle = FormBorderStyle.None;
            formularioHijo.Dock = DockStyle.Fill;

            PnlContenedor.Controls.Add(formularioHijo);
            formularioHijo.BringToFront();
            formularioHijo.Show();
        }
        private void BtnAyuda_Click(object sender, EventArgs e)
        {
            FrmAyuda ayuda = new FrmAyuda();
            AbrirForm(ayuda);
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {

        }

        private void BtnAcerca_Click(object sender, EventArgs e)
        {
            FrmAcerca_De acerca = new FrmAcerca_De();  
            AbrirForm(acerca);
        }

        private void BtnInformes_Click(object sender, EventArgs e)
        {
            FrmGeneradorInformes informes = new FrmGeneradorInformes();
            AbrirForm(informes);
        }
    }
}
