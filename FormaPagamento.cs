namespace SistemaPagamentoLoja
{
    public abstract class FormaPagamento
    {
        public abstract decimal CalcularValorFinal(decimal valorCompra);
    }

}