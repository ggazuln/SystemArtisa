
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Datos;
using Entidades;


namespace Negocio
{
    public class prod_rendicion_viajeBO
    {
        prod_rendicion_viaje entRendicion = new prod_rendicion_viaje();
        prod_rendicion_viajeDA RendicionDA = new prod_rendicion_viajeDA();
       
     
 
       public string insertupdateRendicion(prod_rendicion_viaje entRendicion)
       {
           string mensaje = "";

           mensaje = RendicionDA.insertupdateRendicion(entRendicion );

           return mensaje;

       }

       public string insertarOrdenTrabajoRendicion(int idOrden, int rendicion)
       {
           string mensaje = "";
     
           mensaje = RendicionDA.insertarOrdenTrabajoRendicion(idOrden, rendicion);

           return mensaje;

       }

       public string buscarMontoaRendir(string idrendicion)
       {
           string mensaje = "";

           mensaje = RendicionDA.buscarMontoaRendir(idrendicion);

           return mensaje;

       }

       public prod_rendicion_viaje BucarbyIdOT(int idOT)
       {
           //prod_rendicion_viaje entRendicion = new prod_rendicion_viaje();
           //prod_rendicion_viajeDA RendicionDA = new prod_rendicion_viajeDA();

           entRendicion = RendicionDA.BucarbyIdOT(idOT);

           return entRendicion;
       }
    }
}
