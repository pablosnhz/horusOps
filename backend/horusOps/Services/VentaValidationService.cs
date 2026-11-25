using horusOps.Dtos.Venta;
using horusOps.Entities;
using horusOps.Services.Interfaces;

namespace horusOps.Services
{
    public class VentaValidationService : IVentaValidationService
    {
        public ResultadoValidacionVenta ValidarVenta(Venta venta)
        {
            ArgumentNullException.ThrowIfNull(venta);

            var resultado = new ResultadoValidacionVenta();

            if (venta.Detalles == null || !venta.Detalles.Any())
            {

                resultado.Errores.Add("La venta no contiene detalles.");
                resultado.EsValida = false;

                return resultado;
            }

            foreach (var detalle in venta.Detalles)
            {
                if (detalle.Cantidad <= 0)
                {
                    resultado.Errores.Add(
                        $"La cantidad del detalle {detalle.IdDetalleVenta} debe ser mayor a cero.");
                }

                if (detalle.PrecioUnitario <= 0)
                {
                    resultado.Errores.Add(
                        $"El precio unitario del detalle {detalle.IdDetalleVenta} debe ser mayor a cero.");
                }
            }

            if (resultado.Errores.Count == 0)
            {
                decimal totalCalculado = venta.Detalles.Sum(
                    detalle => detalle.Cantidad * detalle.PrecioUnitario);

                if (totalCalculado != venta.ImporteTotal)
                {
                    resultado.Errores.Add(
                        "El importe total de la venta no coincide con la suma de sus detalles.");
                }
            }

            resultado.EsValida = resultado.Errores.Count == 0;

            return resultado;
        }
    }
}
