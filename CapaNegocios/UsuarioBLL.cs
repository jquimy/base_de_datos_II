using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocios
{
    public class UsuarioBLL
    {
        CapaDatos.UsuarioDAL dal = new CapaDatos.UsuarioDAL();

        public int Insertar(CapaEntidad.Usuario obj)
        {
            if (string.IsNullOrWhiteSpace(obj.NombreUsuario))
                throw new Exception("El nombre de usuario es obligatorio.");
            if (string.IsNullOrWhiteSpace(obj.Pass))
                throw new Exception("La contraseña es obligatoria.");

            return dal.Insertar(obj);
        }

        public CapaEntidad.Usuario Login(string usuario, string pass)
        {
            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(pass))
                throw new Exception("Ingresa usuario y contraseña.");

            return dal.Login(usuario, pass);
        }
    }
}
