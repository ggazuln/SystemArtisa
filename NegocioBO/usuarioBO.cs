using Datos;
using Entidades;
using System;

namespace Negocio
{
    public class usuarioBO
    {
        private usuarioDA usuarioDA = new usuarioDA();

        public static usuario Ticket2Usuario(string r)
        {
            return usuarioDA.Ticket2Usuario(r);
        }

        public static usuario BuscarPassUsuario(string user)
        {
            return usuarioDA.BuscarbyUsuario(user);
        }

        public static usuario BuscarbyUsuario(string user)
        {
            return usuarioDA.BuscarbyUsuario(user);
        }

        public static void Actualizar(usuario user2)
        {
            usuarioDA.ActualizarDatosUsuario(user2);
        }

        public static void Auditoria(string id, string valorOld, string valor, string idProducto, int idSalida)
        {
            usuarioDA.Auditoria(id, valorOld, valor, idProducto, idSalida);
        }

        public static string DifHora()
        {
            return usuarioDA.DifHora();
        }

        public void InsertUpdate(usuario entUsuario)
        {
            try
            {
                usuarioDA.InsertUpdate(entUsuario);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static usuario BuscarbyUsuarioId(string userId)
        {
            return usuarioDA.BuscarbyUsuarioId(userId);
        }

        public static usuario BuscarEmpresa(string empresa)
        {
            return usuarioDA.BuscarEmpresa(empresa);
        }
    }
}
