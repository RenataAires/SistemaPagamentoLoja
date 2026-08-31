namespace SistemaPagamentoLoja
{
    public class PagamentoDinheiro : FormaPagamento
    {
        public override decimal CalcularValorFinal(decimal valorCompra)
        {
            decimal ValorReal = valorCompra; // Valor sem desconto e sem juros.
            return ValorReal;
        }
    }
}