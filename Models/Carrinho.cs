namespace PIMVIII_MarcketFutura.Models
{
    public class Carrinho
    {
        public int Id { get; set; }
        public DateTime DataPedido { get; set; }

        public Decimal ValorTotal { get; set; }

        public int StatusPedido { get; set; }

        public Cliente Cliente { get; set; }

        public List<Produto> Produto { get; set; } = new List<Produto>();

        public Carrinho(){}
        public Carrinho(int id, DateTime datapedido, Decimal valortotal, int statuspedido, Cliente cliente)

        {
            Id = id;
            DataPedido = datapedido;
            ValorTotal = valortotal;
            StatusPedido = statuspedido;
            Cliente = cliente;

        }

    }
}