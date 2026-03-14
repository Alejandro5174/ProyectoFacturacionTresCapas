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
using MaterialSkin;
using MaterialSkin.Controls;

namespace Pantallas_Sistema_Facturacion
{
    public partial class FrmEditorCategorias : Form
    {
        BLLCategorias categorias = new BLLCategorias();

        public int IdCategoria = 0;
        public string DescripcionCategoria;

        public FrmEditorCategorias()
        {
            InitializeComponent();
        }

        private void FrmEditorCategorias_Load(object sender, EventArgs e)
        {
            if (IdCategoria != 0)
            {
                txtDescripcionCategoria.Text = DescripcionCategoria;
            }
        }

        private void BtnActualizar_Click(object sender, EventArgs e)
        {
            if (txtDescripcionCategoria.Text == "")
            {
                MessageBox.Show("Ingrese la descripción de la categoría");
                return;
            }

            if (IdCategoria == 0)
            {

                categorias.Insertar(txtDescripcionCategoria.Text);

                MessageBox.Show("Categoría registrada correctamente");

            }
            else
            {

                categorias.Editar(IdCategoria, txtDescripcionCategoria.Text);

                MessageBox.Show("Categoría actualizada correctamente");

            }

            this.Close();
        }

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

 
    }    
}

