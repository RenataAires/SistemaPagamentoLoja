using System;

namespace SistemaPagamentoLoja
{
    public class Venda
    {
        public int Numero { get; private set; }
        public Cliente Cliente { get; private set; }
        public decimal ValorCompra { get; private set; }
        public string Situacao { get; private set; }
        
        public FormaPagamento? FormaPagamento { get; private set; }
        public decimal ValorFinal { get; private set; }

        public Venda(int numero, Cliente cliente, decimal valorCompra)
        {
            if (valorCompra <= 0)
            {
                throw new ArgumentException("O valor da venda deve ser maior que zero.");
            }

            Numero = numero;
            Cliente = cliente;
            ValorCompra = valorCompra;
            Situacao = "Pendente"; 
        }

        public void RealizarPagamento(FormaPagamento formaPagamento)
        {
            if (Situacao == "Pago")
            {
                Console.WriteLine("Esta venda já foi paga!");
                return;
            }

            ValorFinal = formaPagamento.CalcularValorFinal(ValorCompra);
            FormaPagamento = formaPagamento;
            Situacao = "Pago";
        }
    }
}