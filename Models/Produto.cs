namespace PIMVIII_MarcketFutura.Models
{
    public class Produto
    {
        public int Id { get; set; }
        public string Descricao { get; set; }

        public decimal Preco { get; set; }

        public string Imagem { get; set; }

        public string Status { get; set; }

        public Vendedor Vendedor { get; set; }

        public string Categoria { get; set; }

        
        public Produto(int id, string descricao, decimal preco, string imagem, string status,  Vendedor vendedor, string categoria)

        {
            Id = id;
            Descricao = descricao;
            Preco = preco;
            Imagem = imagem;
            Status = status;
            Vendedor = vendedor;
            Categoria = categoria;



        }


    }
}