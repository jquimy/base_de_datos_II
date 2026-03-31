using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;   
using System.Data.SqlClient;

namespace CapaDatos
{
    class Conexion
    {
        //declaración de variables privadas de está clase
        private string Base;
        private string Servidor;
        private string Usuario;
        private string Clave;
        private bool Seguridad;

        private static Conexion con = null;//crear un objeto de tipo conexión que es el que vamos a compartir

        private Conexion()
        {
            this.Base = "bases_de_datos_II";
            this.Servidor = "jquimy\\MSSQLSERVER2025";
            this.Usuario = "sa";
            this.Clave = "123";
            this.Seguridad = true;
        }

        //método publico para devolver el string de conexión
        public SqlConnection crearConexion()
        {
            //variable de tipo sqlconnection
            SqlConnection cadena = new SqlConnection();
            try
            {
                //creación de la cadena de conexión
                cadena.ConnectionString = "Server=" + this.Servidor + "; Database=" + this.Base + ";";
                //validar el tipo de seguridad utilizado en la conexión
                if (this.Seguridad)
                {
                    cadena.ConnectionString = cadena.ConnectionString + "Integrated Security = SSPI";
                }
                else
                {
                    cadena.ConnectionString = cadena.ConnectionString + "User Id=" + this.Usuario + "; Password=" + this.Clave;
                }
            }
            catch (Exception ex)
            {
                cadena = null;
                throw ex;   //mostrar mensaje con el error establecido
            }
            return cadena;
        }
        //crear un método para generar una instancia al constructor dentro de está clase
        public static Conexion crearInstancia()
        {
            if (con == null)
            {
                con = new Conexion();
            }
            return con;
        }

    }
}
