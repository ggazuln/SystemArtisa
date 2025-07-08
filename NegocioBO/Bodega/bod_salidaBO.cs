using Datos;
using Entidades;
using System;

namespace Negocio
{
    public class bod_salidaBO
    {
        private bod_salidaDA SalidaDA = new bod_salidaDA();

        public bod_Salida BuscarbyIDSalida(int idSalida)
        {
            return SalidaDA.BuscarbyIDSalida(idSalida);
        }

        public void ActualizarEstado(bool estado, int idsalida)
        {
            SalidaDA.ActualizarEstado(estado, idsalida);
        }

        public void ActualizarSalida(bod_Salida entSalida)
        {
            try
            {
                SalidaDA.ActualizarSalida(entSalida, 0);
            }
            catch (Exception error)
            {
                throw error;
            }
        }

        public void CreaSalida(out int idsalida, bod_Salida entSalida)
        {
            SalidaDA.CrearSalida(out idsalida, entSalida);
        }

        public void ObtenSalidaOT(out string numCamion, out string numRampla, out string numCentCosto, string numOt)
        {
            SalidaDA.ObtenSalidaOT(out numCamion, out numRampla, out numCentCosto, numOt);
        }

        public string AnularSalida(string idsalida, int usuario)
        {
            try
            {
                return SalidaDA.AnularSalida(idsalida, usuario);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string ActivarSalida(string idsalida)
        {
            try
            {
                return SalidaDA.ActivarSalida(idsalida);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void EliminarSalida(int numSalida)
        {
            try
            {
                SalidaDA.EliminarSalida(numSalida);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void CheckSalidaDetalle(int iddetalle, bool chk)
        {
            SalidaDA.CheckSalidaDetalle(iddetalle, chk);
        }
    }
}
