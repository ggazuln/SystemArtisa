using Datos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Data;

namespace Negocio
{
    public class prod_det_trabajoBO
    {
        private prod_det_trabajoDA detOrdenTrabajoDA = new prod_det_trabajoDA();

        public string insertupdateOrdenTrabajo(prod_det_trabajo entOT, int id)
        {
            try
            {
                return detOrdenTrabajoDA.insertupdatedetOrdenTrabajo(entOT, id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void eliminardetOrdenTrabajo(int idDetViaje)
        {
            try
            {
                detOrdenTrabajoDA.eliminardetOrdenTrabajo(idDetViaje);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public prod_det_trabajo BuscarbyID(string id)
        {
            try
            {
                return detOrdenTrabajoDA.BuscarbyID(id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string ActualizaEstado(string estado, string id)
        {
            try
            {
                return detOrdenTrabajoDA.ActualizaEstado(estado, id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Eliminar(string id)
        {
            try
            {
                detOrdenTrabajoDA.Eliminar(id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable BuscarViajesbyIdViajes(int idViaje)
        {
            return detOrdenTrabajoDA.BuscarViajesbyIdViajes(idViaje);
        }

        public DataTable BuscarPetroleoIdViajes(int idViaje)
        {
            return detOrdenTrabajoDA.BuscarPetroleoIdViajes(idViaje);
        }

        public DataTable BuscarAdblueIdViajes(int idViaje)
        {
            return detOrdenTrabajoDA.BuscarAdblueIdViajes(idViaje);
        }

        public DataTable BuscarDetGastosIdViajes(int idViaje)
        {
            return detOrdenTrabajoDA.BuscarDetGastosIdViajes(idViaje);
        }

        public DataTable BuscarOtrosGastosIdViajes(int idViaje)
        {
            return detOrdenTrabajoDA.BuscarOtrosGastosIdViajes(idViaje);
        }

        public List<DiasViaje> BuscarDiasFechaIdViajes(int idViaje)
        {
            return detOrdenTrabajoDA.BuscarDiasFechaIdViajes(idViaje);
        }
    }
}
