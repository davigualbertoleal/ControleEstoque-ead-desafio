using System;

namespace ControleEstoque
{
    public abstract class Produto
    {
        // Atributos
        private string nome;
        private decimal preco;
        private int quantidade;

        // Propriedades
        public string Nome { get => nome; set => nome = value; }
        public decimal Preco { get => preco; set => preco = value; }
        public int Quantidade { get => quantidade; set => quantidade = value; }

        // Propriedade extra para facilitar o a vida do DataGrid
        public string Tipo { get; protected set; }

        // Método Polimórfico
        public abstract decimal CalcularDepreciacao();
    }
}