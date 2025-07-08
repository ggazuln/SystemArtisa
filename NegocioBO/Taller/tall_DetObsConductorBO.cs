using Datos;
using System;
using System.Collections.Generic;

namespace Entidades
{
    public class tall_DetObsConductorBO
    {
        private tall_DetObsConductorDA DetObsConductor = new tall_DetObsConductorDA();

        public IList<tall_DetObsConductor> BuscarListabyID(int idOrdenTrabajo, int numot)
        {
            return new tall_DetObsConductorDA().BuscarListabyID(idOrdenTrabajo, numot);
        }

        public void InsUpDetalleObservacion(tall_DetObsConductor EntDetalleObservacion, int numot)
        {
            int idTrabajo = DetObsConductor.InsUpDetalleObservacion(EntDetalleObservacion, numot);
            foreach (mant_prod_personal item in EntDetalleObservacion.MListPersonal)
            {
                DetObsConductor.InsMecanicoResponsable(item.id, item.nombre, idTrabajo, numot);
            }
        }

        public tall_DetObsConductor BuscarbyID(int id)
        {
            return DetObsConductor.BuscarbyID(id);
        }

        public void NuevoMotivoNoReparacion(out int idIngreso, string motivo, int tipo)
        {
            idIngreso = 0;
            DetObsConductor.NuevoMotivoNoReparacion(out idIngreso, motivo, tipo);
        }

        public void NuevoMotivoFalla(string motivo)
        {
            DetObsConductor.NuevoMotivoFalla(motivo);
        }

        public void InsUpDetalleSalidaObservacion(string tipo, int idCreado, int idOt)
        {
            DetObsConductor.InsUpDetalleSalidaObservacion(tipo, idCreado, idOt);
        }

        public void EliminarMecanico(string nombre, int idSolDetalle)
        {
            DetObsConductor.EliminarMecanico(nombre, idSolDetalle);
        }

        public int validarAsignacionTecnico(string mecanico, int idorden)
        {
            // Asegúrate de que el método en DA sea accesible
            return DetObsConductor.validarAsignacionTecnico(mecanico, idorden);
        }
    }
}
