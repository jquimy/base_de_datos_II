using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace CapaDatos
{
    public class UsuarioDAL
    {
        public int Insertar (CapaEntidad.Usuario obj)
        {
            int resultado = 0;
            SqlConnection cn = Conexion.crearInstancia().crearConexion();
            try
            {
                SqlCommand cmd = new SqlCommand("InsertarUsuario", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@usuario", obj.NombreUsuario);
                cmd.Parameters.AddWithValue("@pass", obj.Pass);

                cn.Open();
                resultado = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                cn.Close();
            }
            return resultado;
        }
        //login
        public CapaEntidad.Usuario Login(string usuario, string pass)
        {
            CapaEntidad.Usuario obj = null;
            SqlConnection cn = Conexion.crearInstancia().crearConexion();
            try
            {
                SqlCommand cmd = new SqlCommand("LoginUsuario", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@usuario", usuario);
                cmd.Parameters.AddWithValue("@pass", pass);

                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    obj = new CapaEntidad.Usuario()
                    {
                        IdUsuario = Convert.ToInt32(dr["idUsuario"]),
                        NombreUsuario = dr["Usuario"].ToString()
                    };
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                cn.Close();
            }
            return obj;
        }
    }
}
