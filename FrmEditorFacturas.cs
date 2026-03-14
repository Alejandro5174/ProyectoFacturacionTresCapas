using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;



namespace Pantallas_Sistema_Facturacion
{
    public partial class FrmEditorFacturas : MaterialForm
    {
        public FrmEditorFacturas()
        {
            InitializeComponent();
        }

        public int IdFactura { get; set; }

        Acceso_datos Acceso = new Acceso_datos();
        DataTable dt = new DataTable();

        private void FrmEditorFacturas_Load(object sender, EventArgs e)
        {
            MessageBox.Show("IdFactura recibido: " + IdFactura);
            dgDetalles.AutoGenerateColumns = false;
            CARGAR_CLIENTES();
            CARGAR_EMPLEADOS();
            CARGAR_ESTADO();
            LLENAR_FACTURA();
            CARGAR_DETALLE();
        }
        private void CARGAR_CLIENTES()
        {
            cbCliente.DataSource = Acceso.CargarTabla("TBLCLIENTES", "");
            cbCliente.DisplayMember = "StrNombre";
            cbCliente.ValueMember = "IdCliente";
        }
        private void CARGAR_EMPLEADOS()
        {
            cbEmpleado.DataSource = Acceso.CargarTabla("TBLEMPLEADO", "");
            cbEmpleado.DisplayMember = "StrNombre";
            cbEmpleado.ValueMember = "IdEmpleado";
        }
        private void CARGAR_ESTADO()
        {
            cbEstado.DataSource = Acceso.CargarTabla("TBLESTADO_FACTURA", "");
            cbEstado.DisplayMember = "StrDescripcion";
            cbEstado.ValueMember = "IdEstadoFactura";
        }
        private void CARGAR_DETALLE()
        {
            MessageBox.Show("IdFactura: " + IdFactura);
            string sentencia = $@"
            SELECT 
            p.IdProducto,
            p.StrNombre,
            d.NumCantidad,
            d.NumPrecio,
            (d.NumCantidad * d.NumPrecio) AS colSubTotal
            FROM TBLDETALLE_FACTURA d
            INNER JOIN TBLPRODUCTO p
            ON d.IdProducto = p.IdProducto
            WHERE d.IdFactura = {IdFactura}";
          

            dgDetalles.DataSource = Acceso.EjecutarComandoDatos(sentencia);
        }


        private void GUARDAR_DETALLE(int idFactura)
        {
            foreach (DataGridViewRow row in dgDetalles.Rows)
            {
                if (row.Cells["IdProducto"].Value != null)
                {
                    int idProducto = Convert.ToInt32(row.Cells["IdProducto"].Value);
                    int cantidad = Convert.ToInt32(row.Cells["NumCantidad"].Value);
                    double precio = Convert.ToDouble(row.Cells["NumPrecio"].Value);

                    string sentencia = $@"
                    INSERT INTO TBLDETALLE_FACTURA
                    (IdFactura, IdProducto, NumCantidad, NumPrecio)
                    VALUES
                    ({idFactura}, {idProducto}, {cantidad}, {precio})";

                    Acceso.EjecutarComando(sentencia);
                }
            }
        }

        private void LLENAR_FACTURA()
        {
            if (IdFactura == 0)
            {
                txtfactura.Text = "0";
                return;
            }
            string sentencia = $"SELECT * FROM TBLFACTURA WHERE IdFactura = {IdFactura}";
            DataTable dt = Acceso.EjecutarComandoDatos(sentencia);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];

                txtIdFactura.Text = IdFactura.ToString();
                txtfactura.Text = row["IdFactura"].ToString();
                dtFecha.Value = Convert.ToDateTime(row["DtmFecha"]);

                cbCliente.SelectedValue = row["IdCliente"];
                cbEmpleado.SelectedValue = row["IdEmpleado"];
                cbEstado.SelectedValue = row["IdEstado"];

                txtDescuento.Text = row["NumDescuento"].ToString();
                txtIVA.Text = row["NumImpuesto"].ToString();
                txtTotalFactura.Text = row["NumValorTotal"].ToString();

            }

        }
        private bool Guardar()
        {
            try
            {
                string sentencia = $@"EXEC actualizar_factura{txtfactura.Text},{cbCliente.SelectedValue},{cbEmpleado.SelectedValue},{txtDescuento.Text},{txtIVA.Text},{txtTotalFactura.Text},
                {cbEstado.SelectedValue},
                '{DateTime.Now}',
                'Admin'";

                Acceso.EjecutarComando(sentencia);

                int idFactura = Convert.ToInt32(txtfactura.Text);

                GUARDAR_DETALLE(idFactura);

                MessageBox.Show("Factura guardada correctamente");

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar factura: " + ex.Message);
                return false;
            }
        }

        private void BtnActualizar_Click(object sender, EventArgs e)
        {

            if (Guardar())
            {
                this.Close();
            }

        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (IdFactura == 0) return;

            DialogResult r = MessageBox.Show(
                "¿Desea eliminar esta factura?",
                "Confirmar",
                MessageBoxButtons.YesNo);

            if (r == DialogResult.Yes)
            {
                string sentencia = $"DELETE FROM TBLFACTURA WHERE IdFactura = {IdFactura}";
                MessageBox.Show(Acceso.EjecutarComando(sentencia));
                this.Close();
            }
        }

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgDetalles_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgDetalles.Columns[e.ColumnIndex].Name == "Quitar")
            {
                dgDetalles.Rows.RemoveAt(e.RowIndex);
                CALCULAR_TOTAL();
            }

        }
        private void CALCULAR_TOTAL()
        {
            double subtotal = 0;

            foreach (DataGridViewRow row in dgDetalles.Rows)
            {
                if (row.Cells["colSubTotal"].Value != null)
                {
                    subtotal += Convert.ToDouble(row.Cells["colSubTotal"].Value);
                }
            }
            double iva = subtotal * 0.19;

            txtIVA.Text = iva.ToString("0.00");
            txtTotalFactura.Text = (subtotal + iva).ToString("0.00");
        }

  
    }
}        