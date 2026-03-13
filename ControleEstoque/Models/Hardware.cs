namespace ControleEstoque
{
    public class Hardware : Produto
    {
        public int GarantiaMeses { get; set; }

        public Hardware()
        {
            Tipo = "Hardware";
        }

        // método polimórfico do hardware (Hardware perde 20% do valor)
        public override decimal CalcularDepreciacao()
        {
            return Preco * 0.80m;
        }
    }
}