using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pantallas_Sistema_Facturacion
{

    public partial class FrmListaClientes : Form
    {
        DataTable dt = new DataTable();
        Acceso_datos Acceso = new Acceso_datos();

        public FrmListaClientes()
        {
            InitializeComponent();
        }

        private void FrmListaClientes_Load(object sender, EventArgs e)
        {
            dgClientes.AutoGenerateColumns = false;
            LLENAR_GRID();
        }

        private void LLENAR_GRID()
        {
            dgClientes.Rows.Clear();

            string sentencia = "select * from TBLCLIENTES";

            dt = Acceso.EjecutarComandoDatos(sentencia);

            foreach (DataRow fila in dt.Rows)
            {
                dgClientes.Rows.Add(
                    fila["IdCliente"],
                    fila["StrNombre"],
                    fila["NumDocumento"],
                    fila["StrDireccion"],
                    fila["StrTelefono"],
                    fila["StrEmail"]
                );
            }
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                dgClientes.Rows.Clear();

                string texto = TxtBuscarCliente.Text;

                string sentencia =
                "SELECT IdCliente, StrNombre, NumDocumento, StrDireccion, StrTelefono, StrEmail " +
                "FROM TBLCLIENTES " +
                "WHERE StrNombre LIKE '%" + texto + "%'";

                DataTable dt = Acceso.EjecutarComandoDatos(sentencia);

                foreach (DataRow fila in dt.Rows)
                {
                    dgClientes.Rows.Add(
                        fila["IdCliente"],
                        fila["StrNombre"],
                        fila["NumDocumento"],
                        fila["StrDireccion"],
                        fila["StrTelefono"],
                        fila["StrEmail"]
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en búsqueda: " + ex.Message);
            }
        }

        private void BtnNuevo_Click(object sender, EventArgs e)
        {

            FrmEditorClientes frm = new FrmEditorClientes();

            frm.IdCliente = 0;

            frm.ShowDialog();

            LLENAR_GRID();
        }

        private void dgClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int idClientes = Convert.ToInt32(dgClientes.Rows[e.RowIndex].Cells["IdCliente"].Value);

            if (dgClientes.Columns[e.ColumnIndex].Name == "Editar")
            {
                FrmEditorClientes frm = new FrmEditorClientes();

                frm.IdCliente = idClientes;

                frm.ShowDialog();

                LLENAR_GRID();
            }

            if (dgClientes.Columns[e.ColumnIndex].Name == "Borrar")
            {
                DialogResult r = MessageBox.Show(
                    "¿Desea eliminar este cliente?",
                    "Confirmar",
                    MessageBoxButtons.YesNo);

                if (r == DialogResult.Yes)
                {
                    string sentencia =
                        $"delete from TBLCLIENTES where IdCliente = {idClientes}";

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
   
