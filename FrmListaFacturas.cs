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
    public partial class FrmListaFacturas : Form
    {
        public FrmListaFacturas()
        {
            InitializeComponent();
        }

        Acceso_datos Acceso = new Acceso_datos();
        DataTable dt = new DataTable();

        private void FrmListaFactutras_Load(object sender, EventArgs e)
        {
            dgFacturas.AutoGenerateColumns = false;
            LLENAR_GRID();
        }

        public void LLENAR_GRID()
        {
            dgFacturas.DataSource = Acceso.CargarTabla("TBLFACTURA", "");
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            string condicion = "";

            if (!string.IsNullOrEmpty(txtBuscar.Text))
            {
                condicion = "WHERE IdFactura LIKE '%" + txtBuscar.Text + "%'";
            }

            dgFacturas.DataSource = Acceso.CargarTabla("TBLFACTURA", condicion);
        }

        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            FrmEditorFacturas editor = new FrmEditorFacturas();
            editor.IdFactura = 0;
            editor.ShowDialog();
            LLENAR_GRID();
        }

        private void dgFacturas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int idFactura = Convert.ToInt32(dgFacturas.Rows[e.RowIndex].Cells["IdFactura"].Value);

            if (dgFacturas.Columns[e.ColumnIndex].Name == "Editar")
            {
                FrmEditorFacturas frm = new FrmEditorFacturas();

                frm.IdFactura = idFactura;

                frm.ShowDialog();

                LLENAR_GRID();
            }

            if (dgFacturas.Columns[e.ColumnIndex].Name == "borrar")
            {
                DialogResult r = MessageBox.Show("¿Desea eliminar la factura?",
                                         "Confirmar",
                                         MessageBoxButtons.YesNo);

                if (r == DialogResult.Yes)
                {
                    string sentencia = "DELETE FROM TBLFACTURA WHERE IdFactura=" + idFactura;

                    MessageBox.Show(Acceso.EjecutarComando(sentencia));

                    LLENAR_GRID();
                }
                
            }
        }
        private void BtnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
