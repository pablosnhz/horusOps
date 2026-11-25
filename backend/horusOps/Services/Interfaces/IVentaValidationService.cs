using horusOps.Dtos.Venta;
using horusOps.Entities;

namespace horusOps.Services.Interfaces
{
    public interface IVentaValidationService
    {
        ResultadoValidacionVenta ValidarVenta(Venta venta);
    }
}
