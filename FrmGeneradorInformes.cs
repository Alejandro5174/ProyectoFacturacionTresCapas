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
    public partial class FrmGeneradorInformes : Form
    {
        Acceso_datos Acceso = new Acceso_datos();

        public FrmGeneradorInformes()
        {
            InitializeComponent();
        }

        private void FrmGeneradorInformes_Load(object sender, EventArgs e)
        {
            cmbInforme.Items.Clear();
            cmbInforme.Items.Add("Ventas por Fecha");
            cmbInforme.Items.Add("Ventas por Cliente");
            cmbInforme.Items.Add("Ventas por Producto");
            cmbInforme.SelectedIndex = 0;

            cmbOrdenado.Items.Clear();
            cmbOrdenado.Items.Add("Ascendente");
            cmbOrdenado.Items.Add("Descendente");
            cmbOrdenado.SelectedIndex = 0;

            dtFechaInicio.Value = DateTime.Now.AddMonths(-1);
            dtFechaFin.Value = DateTime.Now;

            rbPantalla.Checked = true;
        }

        private void BtnGenerarInforme_Click(object sender, EventArgs e)
        {
            if (!rbPantalla.Checked)
            {
                MessageBox.Show("Por ahora solo está activo el modo En Pantalla");
                return;
            }

            string tipo = cmbInforme.Text;

            if (tipo == "Ventas por Fecha")
                GenerarVentasPorFecha();

            else if (tipo == "Ventas por Cliente")
                GenerarVentasPorCliente();

            else if (tipo == "Ventas por Producto")
                GenerarVentasPorProducto();
        }

        private void GenerarVentasPorFecha()
        {
            string orden = cmbOrdenado.Text == "Ascendente" ? "ASC" : "DESC";

            string fechaInicio = dtFechaInicio.Value.ToString("yyyyMMdd");
            string fechaFinal = dtFechaFin.Value.ToString("yyyyMMdd");

            string sql = $@"
                SELECT 
                    F.IdFactura,
                    F.DtmFecha,
                    C.StrNombre AS Cliente,
                    F.NumValorTotal,
                    F.StrEstado
                FROM TBLFACTURA F
                INNER JOIN TBLCLIENTES C 
                    ON F.IdCliente = C.IdCliente
                WHERE F.DtmFecha BETWEEN '{fechaInicio}' AND '{fechaFinal}'
                ORDER BY F.DtmFecha {orden}";

            dgInforme.DataSource = Acceso.EjecutarComandoDatos(sql);
        }

        private void GenerarVentasPorCliente()
        {
            string orden = cmbOrdenado.Text == "Ascendente" ? "ASC" : "DESC";

            string sql = $@"
                SELECT 
                    C.StrNombre,
                    COUNT(F.IdFactura) AS CantidadFacturas,
                    SUM(F.NumValorTotal) AS TotalVendido
                FROM TBLFACTURA F
                INNER JOIN TBLCLIENTES C 
                    ON F.IdCliente = C.IdCliente
                GROUP BY C.StrNombre
                ORDER BY TotalVendido {orden}";

            dgInforme.DataSource = Acceso.EjecutarComandoDatos(sql);
        }

        private void GenerarVentasPorProducto()
        {
            string orden = cmbOrdenado.Text == "Ascendente" ? "ASC" : "DESC";

            string sql = $@"
                SELECT 
                    P.StrNombre,
                    SUM(D.NumCantidad) AS CantidadVendida,
                    SUM(D.NumCantidad * D.NumPrecio) AS TotalVendido
                FROM TBLDETALLE_FACTURA D
                INNER JOIN TBLPRODUCTO P 
                    ON D.IdProducto = P.IdProducto
                GROUP BY P.StrNombre
                ORDER BY TotalVendido {orden}";

            dgInforme.DataSource = Acceso.EjecutarComandoDatos(sql);
        }

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
