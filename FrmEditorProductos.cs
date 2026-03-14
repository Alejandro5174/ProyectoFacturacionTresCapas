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
    public partial class FrmEditorProductos : MaterialForm
    {
        BLLProductos productos = new BLLProductos();
        BLLCategorias categorias = new BLLCategorias();

        public int IdProducto = 0;

        public string NombreProducto;
        public string CodigoProducto;
        public string PrecioCompra;
        public string PrecioVenta;
        public string StockProducto;

  
        public FrmEditorProductos()
        {
            InitializeComponent();
        }

        private void FrmEditorProductos_Load(object sender, EventArgs e)
        {
            cmbCategoria.DataSource = categorias.ListarCategorias();
            cmbCategoria.DisplayMember = "StrDescripcion";
            cmbCategoria.ValueMember = "IdCategoria";

            if (IdProducto != 0)
            {
                txtNombre.Text = NombreProducto;
                txtCodigo.Text = CodigoProducto;
                txtPrecioCompra.Text = PrecioCompra;
                txtPrecioVenta.Text = PrecioVenta;
                txtStock.Text = StockProducto;
            }
        }

        private void BtnActualizar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text == "")
            {
                MessageBox.Show("Ingrese el nombre del producto");
                return;
            }

            if (IdProducto == 0)
            {

                productos.Insertar(
                     txtNombre.Text,
                     txtCodigo.Text,
                     Convert.ToSingle(txtPrecioCompra.Text),
                     Convert.ToSingle(txtPrecioVenta.Text),
                     Convert.ToInt32(cmbCategoria.SelectedValue),
                     txtDescripcion.Text,
                     txtRutaImagen.Text,
                     Convert.ToInt32(txtStock.Text));
 

                 MessageBox.Show("Producto registrado correctamente");
            }
            else
            {
                productos.Editar(
                    IdProducto,
                    txtNombre.Text,
                    txtCodigo.Text,
                    Convert.ToSingle(txtPrecioCompra.Text),
                    Convert.ToSingle(txtPrecioVenta.Text),
                    Convert.ToInt32(cmbCategoria.SelectedValue),
                    txtDescripcion.Text,
                    txtRutaImagen.Text,
                    Convert.ToInt32(txtStock.Text)
                );

                MessageBox.Show("Producto actualizado correctamente");
            }

            this.Close();
        }
        private void BtnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
        
       

