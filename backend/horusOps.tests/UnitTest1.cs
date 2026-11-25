using horusOps.Services;
using horusOps.Entities;
using Xunit;

namespace horusOps.tests
{
    public class VentaValidationServiceTests
    {
        [Fact]
        public void ValidarVenta_CuandoVentaEsValida_RetornaResultadoValido()
        {
            var servicio = new VentaValidationService();

            var venta = new Venta
            {
                ImporteTotal = 25000m,
                Detalles = new List<DetalleVentas>
                {
                    new DetalleVentas
                    {
                        Producto = "Mouse",
                        Cantidad = 2,
                        PrecioUnitario = 10000m
                    },
                    new DetalleVentas
                    {
                        Producto = "Teclado",
                        Cantidad = 1,
                        PrecioUnitario = 5000m
                    }
                }
            };

            var resultado = servicio.ValidarVenta(venta);

            Assert.True(resultado.EsValida);
            Assert.Empty(resultado.Errores);
        }

        [Fact]
        public void ValidarVenta_CuandoImporteTotalEsIncorrecto_RetornaResultadoInvalido()
        {
            var servicio = new VentaValidationService();

            var venta = new Venta
            {
                ImporteTotal = 30000m,
                Detalles = new List<DetalleVentas>
                {
                    new DetalleVentas
                    {
                        Producto = "Mouse",
                        Cantidad = 2,
                        PrecioUnitario = 10000m
                    },
                    new DetalleVentas
                    {
                        Producto = "Teclado",
                        Cantidad = 1,
                        PrecioUnitario = 5000m
                    }
                }
            };

            var resultado = servicio.ValidarVenta(venta);

            Assert.False(resultado.EsValida);

            Assert.Contains(
                "El importe total de la venta no coincide con la suma de sus detalles.",
                resultado.Errores
             );
        }

        [Fact]
        public void ValidarCuenta_CuandoNoTieneDetalles_RetornaResultadoInvalido()
        {
            var servicio = new VentaValidationService();

            var venta = new Venta
            {
                ImporteTotal = 0m,
                Detalles = new List<DetalleVentas>()
            };

            var resultado = servicio.ValidarVenta(venta);

            Assert.False(resultado.EsValida);

            Assert.Contains(
                "La venta no contiene detalles.",
                resultado.Errores
            );
        }

        [Fact]
        public void ValidarVenta_CuandoCantidadEsCero_RetornaResultadoInvalido()
        {
            var servicio = new VentaValidationService();

            var venta = new Venta
            {
                ImporteTotal = 0m,
                Detalles = new List<DetalleVentas>
                {
                    new DetalleVentas
                    {
                        IdDetalleVenta = 1,
                        Producto = "Mouse",
                        Cantidad = 0,
                        PrecioUnitario = 10000m
                    }
                }
            };

            var resultado = servicio.ValidarVenta(venta);

            Assert.False(resultado.EsValida);

            Assert.Contains(
                "La cantidad del detalle 1 debe ser mayor a cero.",
                resultado.Errores
             );
        }

        [Fact]
        public void ValidarVenta_CuandoPrecioUnitarioEsCero_RetornaResultadoInvalido()
        {
            var servicio = new VentaValidationService();

            var venta = new Venta
            {
                ImporteTotal = 0m,
                Detalles = new List<DetalleVentas>
                {
                    new DetalleVentas
                    {
                        IdDetalleVenta = 1,
                        Producto = "Mouse",
                        Cantidad = 1,
                        PrecioUnitario = 0m
                    }
                }
            };

            var resultado = servicio.ValidarVenta(venta);

            Assert.False(resultado.EsValida);

            Assert.Contains(
                "El precio unitario del detalle 1 debe ser mayor a cero.",
                resultado.Errores
             );
        }

        [Fact]
        public void ValidarVenta_CuandoTieneMultiplesErrores_RetornaTodosLosErrores()
        {
            var servicio = new VentaValidationService();

            var venta = new Venta
            {
                ImporteTotal = 0m,
                Detalles = new List<DetalleVentas>
                {
                    new DetalleVentas
                    {
                        IdDetalleVenta = 1,
                        Producto = "Mouse",
                        Cantidad = 0,
                        PrecioUnitario = 0m
                    }
                }
            };

            var resultado = servicio.ValidarVenta(venta);

            Assert.False(resultado.EsValida);
            Assert.Equal(2, resultado.Errores.Count);

            Assert.Contains(
                    "La cantidad del detalle 1 debe ser mayor a cero.",
                    resultado.Errores
            );

            Assert.Contains(
                    "El precio unitario del detalle 1 debe ser mayor a cero.",
                    resultado.Errores
             );
        }
    }
}