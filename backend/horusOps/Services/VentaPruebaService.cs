using horusOps.Context;
using horusOps.Entities;
using horusOps.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace horusOps.Services
{
    public class VentaPruebaService : IVentaPruebaService
    {
        private readonly HorusOpsDbContext _context;

        public VentaPruebaService(HorusOpsDbContext context) 
        { 
            _context = context;
        }

        public async Task<int> GenerarVentasAsync(int cantidad = 3)
        {
            if (cantidad <= 0)
            {
                throw new ArgumentException(
                    "La cantidad de ventas debe ser mayor que cero.",
                    nameof(cantidad));
            }

            var clientes = await _context.Cliente.ToListAsync();

            var empleados = await _context.Empleados
                .AsNoTracking()
                .Include(e => e.Sucursal)
                .Where(e => e.Activo && e.Sucursal.Activo)
                .ToListAsync();

            var productos = await _context.Productos
                .Where(p => p.Activo)
                .ToListAsync();

            if (clientes.Count == 0)
                throw new InvalidOperationException(
                    "No hay clientes disponibles para generar ventas.");

            if (empleados.Count == 0)
                throw new InvalidOperationException(
                    "No hay empleados activos asociados a sucursales activas.");

            if (productos.Count == 0)
                throw new InvalidOperationException(
                    "No hay productos activos disponibles.");

            var ventas = new List<Venta>();

            for(int i = 0; i < cantidad; i++)
            {
                var cliente = clientes[Random.Shared.Next(clientes.Count)];

                var empleado = empleados[Random.Shared.Next(empleados.Count)];

                int cantidadDetalles = Random.Shared.Next(
                    1,
                    Math.Min(3, productos.Count) + 1);

                var productosSeleccionados = productos
                    .OrderBy(order => Random.Shared.Next())
                    .Take(cantidadDetalles)
                    .ToList();

                var venta = new Venta
                {
                    FechaVenta = DateTime.Now,

                    idCliente = cliente.IdCliente,
                    DniCliente = cliente.DniCliente,
                    NombreCliente = cliente.NombreCliente,
                    DireccionEnvioCliente = cliente.DireccionEnvioCliente,

                    idEmpleado = empleado.IdEmpleado,
                    NombreEmpleado =
                        $"{empleado.NombreEmpleado} {empleado.ApellidoEmpleado}",

                    idSucursal = empleado.Sucursal.IdSucursal,
                    NombreSucursalVenta = empleado.Sucursal.NombreSucursal,
                    DireccionSucursalVenta = empleado.Sucursal.DireccionSucursal,

                    Detalles = new List<DetalleVentas>()

                };

                foreach (var producto in productosSeleccionados)
                {
                    int cantidadProducto = Random.Shared.Next(1, 6);

                    var detalle = new DetalleVentas
                    {
                        IdProducto = producto.IdProducto,
                        Producto = producto.NombreProducto,
                        Cantidad = cantidadProducto,
                        PrecioUnitario = producto.PrecioProducto
                    };

                    venta.Detalles.Add(detalle);
                }

                venta.ImporteTotal = venta.Detalles.Sum(
                    d => d.Cantidad * d.PrecioUnitario);

                ventas.Add(venta);
            }

            await _context.Set<Venta>().AddRangeAsync(ventas);

            await _context.SaveChangesAsync();

            return ventas.Count;
        }
     }
}
