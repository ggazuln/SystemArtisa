namespace Datos
{
    using System.Configuration;

    public class bod_salidaDetalleDA
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;
    }
}

