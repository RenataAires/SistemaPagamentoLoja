namespace SistemaPagamentoLoja
{
    public class Cliente
    {
        public string Nome { get; set; }
        public string CPF { get; private set; }
    
        public Cliente(string nome, string cpf)
        {
            Nome = nome;
            CPF = cpf;
        }
    }

}