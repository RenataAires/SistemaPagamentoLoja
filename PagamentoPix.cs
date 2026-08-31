namespace SistemaPagamentoLoja
{
    public class PagamentoPix : FormaPagamento
    {
        public override decimal CalcularValorFinal(decimal valorCompra)
        {
            decimal valorComDesconto = valorCompra * 0.95m; // Aplicando desconto de 5%
            return valorComDesconto;
        }
    }
}