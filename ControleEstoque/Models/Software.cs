namespace ControleEstoque
{
    public class Software : Produto
    {
        public int LicencaMeses { get; set; }

        public Software()
        {
            Tipo = "Software";
        }

        // método do software (Software perde 50% do valor rápido)
        public override decimal CalcularDepreciacao()
        {
            return Preco * 0.50m;
        }
    }
}