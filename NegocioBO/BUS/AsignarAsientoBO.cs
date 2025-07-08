using Datos;
using Entidades;
using System;
using System.Collections.Generic;

namespace Negocio
{
    public class AsignarAsientoBO
    {
        public IList<EntBus> CargaAsientos(string patente, int numviaje)
        {
            try
            {
                return AsignarAsientoDA.CargaAsientos(patente, numviaje);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static string CrearViaje(string patente, string fecha, int id, string ruta)
        {
            try
            {
                AsignarAsientoDA.CrearViaje(patente, fecha, id, ruta, out var numviaje);
                return numviaje.ToString();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void asignarAsiento(string QR, string numviaje, string asiento, string temperatura, string patente, string conductor)
        {
            AsignarAsientoDA.AsignarAsiento(QR, numviaje, asiento, temperatura, patente, conductor);
        }

        public static void CerrarViaje(string numviaje)
        {
            AsignarAsientoDA.CerrarViaje(numviaje);
        }

        public EntBus ViajeConductor(int id)
        {
            return AsignarAsientoDA.ViajeConductor(id);
        }

        public static void CancelarViaje(string id)
        {
            AsignarAsientoDA.CancelarViaje(id);
        }
    }
}
