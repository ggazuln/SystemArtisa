using Datos;
using Entidades;
using System;
using System.Data;

namespace Negocio
{
    public class mant_prod_productoBO
    {
        private mant_prod_productoDA produductoDA = new mant_prod_productoDA();

        public mant_prod_producto BuscarbyCodigoProducto(string Codigo, string idbodega, string tipoProducto)
        {
            try
            {
                return produductoDA.BuscarbyCodigoProducto(Codigo, idbodega, tipoProducto);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void InsUpDateProducto(mant_prod_producto entProducto)
        {
            try
            {
                produductoDA.InsUpDateProducto(entProducto);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public mant_prod_producto BuscarbyidProducto(int idProducto)
        {
            try
            {
                return produductoDA.BuscarbyidProducto(idProducto);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void RebajarStockBodega(decimal ValorUnitario, int salida, string Codigo, int idCentroCosto, int iddetalle, int idsalida, int idproducto, string descripcion, int idbodega)
        {
            try
            {
                produductoDA.RebajarStockBodega(ValorUnitario, salida, Codigo, idCentroCosto, iddetalle, idsalida, idproducto, descripcion, idbodega, 0);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable ObtenerStockProducto(string codigo, string alerta, string idbodega, string familia)
        {
            try
            {
                return produductoDA.ObtenerStockProducto(codigo, alerta, idbodega, familia);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void IngresoaBodega(decimal ValorUnitario, int Entrada, string Codigo, int iddetalle, int idingreso, int idproducto, string descripcion, int idbodega)
        {
            try
            {
                produductoDA.IngresoaBodega(ValorUnitario, Entrada, Codigo, iddetalle, idingreso, idproducto, descripcion, idbodega);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable ReporteEPP(string fechaEmision, string fechaEmision2, string codigo, string idcentrocosto, string idbodega)
        {
            try
            {
                return produductoDA.ReporteEPP(fechaEmision, fechaEmision2, codigo, idcentrocosto, idbodega);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable ObtenerLibrodeCompra(string desde, string hasta, string bodega, string proveedor, string factura, string rut)
        {
            try
            {
                return produductoDA.ObtenerLibrodeCompra(desde, hasta, bodega, proveedor, factura, rut);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable ReporteInventario(string desde, string hasta, string codigo, string idbodega, string familia, string inventario)
        {
            try
            {
                return produductoDA.ReporteInventario(desde, hasta, codigo, idbodega, familia, inventario);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable ReporteInventarioCC(string fechaEmision, string fechaEmision2, string codigo, string idcentrocosto, string idbodega, string tipo, string familia)
        {
            try
            {
                return produductoDA.ReporteInventarioCC(fechaEmision, fechaEmision2, codigo, idcentrocosto, idbodega, tipo, familia);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable ReporteInventarioSinMov(string fechaEmision, string fechaEmision2, string familia)
        {
            try
            {
                return produductoDA.ReporteInventarioSinMov(fechaEmision, fechaEmision2, familia);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable ObtenerInventarioProducto(string codigo, string alerta, string idbodega)
        {
            try
            {
                return produductoDA.ObtenerInventarioProducto(codigo, alerta, idbodega);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void acturalizarUbicacion(string ubicacion, string codi, int idbodega)
        {
            try
            {
                produductoDA.acturalizarUbicacion(ubicacion, codi, idbodega);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
