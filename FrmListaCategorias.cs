using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaDatos1;
using CapaNegocios;
using MaterialSkin;
using MaterialSkin.Controls;

namespace Pantallas_Sistema_Facturacion
{
    public partial class FrmListaCategorias : Form
    {
        BLLCategorias categorias = new BLLCategorias();

        public FrmListaCategorias()
        {
            InitializeComponent();
        }
        void CargarCategorias()
        {

            dgvCategorias.DataSource = categorias.ListarCategorias();

            dgvCategorias.Columns["IdCategoria"].Visible = false;

            dgvCategorias.Columns["StrDescripcion"].HeaderText = "DESCRIPCION";

        }
        private void FrmListaCategorias_Load(object sender, EventArgs e)
        {
            CargarCategorias();

            DataGridViewButtonColumn btnEditar = new DataGridViewButtonColumn();
            btnEditar.Name = "Editar";
            btnEditar.HeaderText = "EDITAR";
            btnEditar.Text = "Editar";
            btnEditar.UseColumnTextForButtonValue = true;
            dgvCategorias.Columns.Add(btnEditar);

            DataGridViewButtonColumn btnEliminar = new DataGridViewButtonColumn();
            btnEliminar.Name = "Eliminar";
            btnEliminar.HeaderText = "BORRAR";
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseColumnTextForButtonValue = true;
            dgvCategorias.Columns.Add(btnEliminar);
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            DataTable dt = categorias.ListarCategorias();

            if (txtBuscarCategoria.Text != "")
            {

                DataView dv = dt.DefaultView;

                dv.RowFilter = "StrDescripcion LIKE '%" + txtBuscarCategoria.Text + "%'";

                dgvCategorias.DataSource = dv;
            }
            else
            {

                dgvCategorias.DataSource = dt;

            }
        }

        private void dgvCategorias_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvCategorias.Columns[e.ColumnIndex].Name == "Editar")
            {

                FrmEditorCategorias frm = new FrmEditorCategorias();

                frm.IdCategoria = Convert.ToInt32(dgvCategorias.CurrentRow.Cells["IdCategoria"].Value);
                frm.DescripcionCategoria = dgvCategorias.CurrentRow.Cells["StrDescripcion"].Value.ToString();

                frm.ShowDialog();

                CargarCategorias();

            }

            if (dgvCategorias.Columns[e.ColumnIndex].Name == "Eliminar")
            {

                int id = Convert.ToInt32(dgvCategorias.CurrentRow.Cells["IdCategoria"].Value);

                DialogResult r = MessageBox.Show(
                    "¿Desea eliminar esta categoría?",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (r == DialogResult.Yes)
                {

                    categorias.Eliminar(id);

                    CargarCategorias();

                }

            }
        }

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            FrmEditorCategorias frm = new FrmEditorCategorias();
            frm.ShowDialog();

            CargarCategorias();
        }
    }
}
