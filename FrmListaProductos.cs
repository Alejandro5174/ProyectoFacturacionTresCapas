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
using CapaNegocios;

namespace Pantallas_Sistema_Facturacion
{
    public partial class FrmListaProductos : Form
    {
        BLLProductos productos = new BLLProductos();
        public FrmListaProductos()
        {
            InitializeComponent();
        }
        void CargarProductos()
        {
            dgvProductos.DataSource = productos.ListarProductos();

            dgvProductos.Columns["IdProducto"].Visible = false;

            dgvProductos.Columns["StrNombre"].HeaderText = "PRODUCTO";
            dgvProductos.Columns["StrCodigo"].HeaderText = "REFERENCIA";
            dgvProductos.Columns["NumPrecioCompra"].HeaderText = "PRECIO COMPRA";
            dgvProductos.Columns["NumPrecioVenta"].HeaderText = "PRECIO VENTA";
            dgvProductos.Columns["NumStock"].HeaderText = "STOCK";
        }

        private void FrmListaProductos_Load(object sender, EventArgs e)
        {
            CargarProductos();

            if (!dgvProductos.Columns.Contains("Editar"))
            {
                DataGridViewButtonColumn btnEditar = new DataGridViewButtonColumn();
                btnEditar.Name = "Editar";
                btnEditar.HeaderText = "EDITAR";
                btnEditar.Text = "Editar";
                btnEditar.UseColumnTextForButtonValue = true;
                dgvProductos.Columns.Add(btnEditar);
            }

            if (!dgvProductos.Columns.Contains("Eliminar"))
            {
                DataGridViewButtonColumn btnEliminar = new DataGridViewButtonColumn();
                btnEliminar.Name = "Eliminar";
                btnEliminar.HeaderText = "BORRAR";
                btnEliminar.Text = "Eliminar";
                btnEliminar.UseColumnTextForButtonValue = true;
                dgvProductos.Columns.Add(btnEliminar);
            }
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            DataTable dt = productos.ListarProductos();

            if (txtBuscarProducto.Text != "")
            {
                DataView dv = dt.DefaultView;
                dv.RowFilter = "StrNombre LIKE '%" + txtBuscarProducto.Text + "%'";
                dgvProductos.DataSource = dv;
            }
            else
            {
                dgvProductos.DataSource = dt;
            }
        }

        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            FrmEditorProductos frm = new FrmEditorProductos();
            frm.ShowDialog();

            CargarProductos();
        }

        private void dgvProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvProductos.Columns[e.ColumnIndex].Name == "Editar")
            {
                FrmEditorProductos frm = new FrmEditorProductos();

                frm.IdProducto = Convert.ToInt32(dgvProductos.CurrentRow.Cells["IdProducto"].Value);
                frm.NombreProducto = dgvProductos.CurrentRow.Cells["StrNombre"].Value.ToString();
                frm.CodigoProducto = dgvProductos.CurrentRow.Cells["StrCodigo"].Value.ToString();
                frm.PrecioCompra = dgvProductos.CurrentRow.Cells["NumPrecioCompra"].Value.ToString();
                frm.PrecioVenta = dgvProductos.CurrentRow.Cells["NumPrecioVenta"].Value.ToString();
                frm.StockProducto = dgvProductos.CurrentRow.Cells["NumStock"].Value.ToString();

                frm.ShowDialog();

                CargarProductos();
            }

            if (dgvProductos.Columns[e.ColumnIndex].Name == "Eliminar")
            {
                int id = Convert.ToInt32(dgvProductos.CurrentRow.Cells["IdProducto"].Value);

                DialogResult r = MessageBox.Show(
                    "¿Desea eliminar este producto?",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (r == DialogResult.Yes)
                {
                    productos.Eliminar(id);
                    CargarProductos();
                }
            }
        }

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

       
    
