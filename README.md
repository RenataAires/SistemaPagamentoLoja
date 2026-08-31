# Sistema de Pagamentos de Loja

Aplicação Console em C# desenvolvida para gerenciar vendas e pagamentos, aplicando de forma prática e estruturada os quatro pilares da Orientação a Objetos. O foco do projeto é manter um código limpo, de fácil compreensão e com responsabilidades bem definidas.

## 🎯 O Projeto
O sistema simula o fluxo de caixa de uma pequena loja. Ele permite o cadastro de clientes e vendas, além do processamento de pagamentos utilizando diferentes métodos (PIX, Cartão de Crédito e Dinheiro), cada um com sua própria regra de cálculo matemático (descontos ou taxas).

## 🏗️ Estrutura e Raciocínio Arquitetural
A arquitetura foi desenhada para garantir baixo acoplamento. A separação lógica facilita a manutenção e permite a adição de novas formas de pagamento no futuro sem a necessidade de alterar o código já existente.

### Os Quatro Pilares da POO Aplicados:
* **Encapsulamento:** As propriedades de negócio, como o `CPF` do cliente e a `Situacao` da venda, possuem acesso restrito (`private set`). Isso protege a integridade dos dados, impedindo alterações diretas externas e garantindo que o status da venda só mude através da operação oficial de pagamento.
* **Abstração:** A classe base `FormaPagamento` funciona como um contrato. Ela define a exigência do método `CalcularValorFinal`, mas delega a implementação da lógica para as classes específicas.
* **Herança:** As classes `PagamentoPix`, `PagamentoCartao` e `PagamentoDinheiro` herdam a estrutura da abstração `FormaPagamento`, padronizando o comportamento do sistema.
* **Polimorfismo:** O método `RealizarPagamento` na classe `Venda` recebe de forma dinâmica qualquer objeto que seja uma `FormaPagamento`. O sistema executa automaticamente a regra correta sem a necessidade de blocos condicionais (`if` ou `switch`) para verificar o tipo de pagamento.

## 💻 Tecnologias
* C# / .NET
* Paradigma de Orientação a Objetos

## 🚀 Como Executar
1. Clone este repositório em sua máquina local.
2. Abra o terminal na pasta raiz do projeto.
3. Execute o comando de compilação para verificar a estrutura:
   ```bash
   dotnet build

### Inicie a aplicação com o comando:
```
dotnet run
```
### Utilize o menu numérico interativo no terminal para navegar.