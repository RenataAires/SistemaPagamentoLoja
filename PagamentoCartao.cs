namespace SistemaPagamentoLoja
{
    public class PagamentoCartao : FormaPagamento
    {
        public override decimal CalcularValorFinal(decimal valorCompra)
        {
            decimal ValorcomJuros = valorCompra * 1.03m; // Aplicando juros de 3%
            return ValorcomJuros;
        }
    }
}