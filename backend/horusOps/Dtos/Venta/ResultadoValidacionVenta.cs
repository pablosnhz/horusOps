namespace horusOps.Dtos.Venta
{
    public class ResultadoValidacionVenta
    {
        public bool EsValida {  get; set;  }
        public List<String> Errores { get; set; } = new();
    }
}
