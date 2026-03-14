using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pantallas_Sistema_Facturacion
{
    public class Acceso_datos
    {
        SqlConnection conexion;
        SqlCommand cmd;
        SqlDataReader LectorDatos = null;
        SqlDataAdapter da;
        DataTable dt;
        DataSet ds;
        public void AbrirBd()
        {
            try
            {
                conexion = new SqlConnection(
                "Data Source=.\\SQLEXPRESS;Initial Catalog=DBFACTURAS;Integrated Security=True");

                conexion.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Falló conexión: " + ex.Message);
            }
        }
        public void CerrarrBd()
        {
            try
            {
                if (conexion != null && conexion.State == ConnectionState.Open)
                {
                    conexion.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Falló cerrar conexión: " + ex.Message);
            }
        }
        public string ValidarUsuario(string StrUsuario, string StrClave)
        {
            try
            {
                string strEmpleado = "";

                string sentencia =
                    $"SELECT e.StrNombre, e.IdRolEmpleado " +
                    $"FROM TBLSEGURIDAD s JOIN TBLEMPLEADO e " +
                    $"ON s.IdEmpleado = e.IdEmpleado " +
                    $"WHERE StrUsuario='{StrUsuario}' AND StrClave='{StrClave}'";

                AbrirBd();

                cmd = new SqlCommand();
                cmd.Connection = conexion;
                cmd.CommandText = sentencia;
                cmd.CommandType = CommandType.Text;
                cmd.CommandTimeout = 10;

                LectorDatos = cmd.ExecuteReader();

                while (LectorDatos.Read())
                {
                    strEmpleado = Convert.ToString(LectorDatos.GetValue(0));
                }

                if (LectorDatos != null)
                    LectorDatos.Close();

                CerrarrBd();

                return strEmpleado;
            }
            catch (Exception ex)
            {
                MessageBox.Show("FALLA LECTURA: " + ex.Message);
                return "";
            }
        }
        public string EjecutarComando(string sentencia)
        {
            string salida = "LOS DATOS SE ACTUALIZARON SATISFACTORIAMENTE!";

            try
            {
                int retornado;

                AbrirBd();

                cmd = new SqlCommand(sentencia, conexion);
                retornado = cmd.ExecuteNonQuery();

                CerrarrBd();

                if (retornado > 0)
                    salida = "Los datos fueron actualizados correctamente";
                else
                    salida = "Los datos no fueron actualizados";
            }
            catch (Exception ex)
            {
                salida = "Falló inserción: " + ex.Message;
            }

            return salida;
        }
        public DataTable CargarTabla(string tabla, string strCondicion)
        {
            try
            {
                AbrirBd();

                string sql = "SELECT * FROM " + tabla + " " + strCondicion;

                da = new SqlDataAdapter(sql, conexion);
                ds = new DataSet();

                da.Fill(ds, tabla);

                dt = ds.Tables[tabla];

                CerrarrBd();

                return dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERROR EN LA CONSULTA: " + ex.Message);
                return null;
            }
        }

        public DataTable EjecutarComandoDatos(string comando)
        {
            try
            {
                AbrirBd();

                da = new SqlDataAdapter(comando, conexion);

                dt = new DataTable();

                da.Fill(dt);

                CerrarrBd();

                return dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("FALLÓ OPERACIÓN: " + ex.Message);
                return null;
            }
        }

        public object EjecutarComandoEscalar(string sql)
        {
            try
            {
                AbrirBd();

                cmd = new SqlCommand(sql, conexion);

                object resultado = cmd.ExecuteScalar();

                CerrarrBd();

                return resultado;
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERROR EN EXECUTESCALAR: " + ex.Message);
                return null;
            }
        }
    }
}

