using horusOps.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace horusOps.Controllers
{
    [ApiController]
    [Route("api/controller")]
    public class VentaPruebaController : ControllerBase
    {
        private readonly IVentaPruebaService _ventaPruebaService;

        public VentaPruebaController(IVentaPruebaService ventaPruebaService)
        {
            _ventaPruebaService = ventaPruebaService;
        }

        [HttpPost("generarVentaPrueba")]
        public async Task<IActionResult> GenerarVenta(
                [FromQuery] int cantidad = 3)
            {
                if(cantidad <= 0)
                {
                return BadRequest(new
                {
                    mensaje = "La cantidad debe ser mayor que cero."
                });
                }

            try
            {
                var cantidadGenerada =
                    await _ventaPruebaService.GenerarVentasAsync(cantidad);

                return Ok(new
                {
                    mensaje = "Ventas generadas correctamente.",
                    cantidadGenerada
                });
            }
            catch (InvalidOperationException ex) 
            {
                return Conflict(new
                {
                    mensaje = ex.Message
                });
            }
        }
    }
}
