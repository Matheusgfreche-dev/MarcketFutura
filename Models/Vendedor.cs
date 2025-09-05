namespace PIMVIII_MarcketFutura.Models
{
    public class Vendedor
    {
        public int Id { get; set; }
        public string RazaoSocial { get; set; }

        public string NomeFantasia { get; set; }

        public string CNPJ { get; set; }

        public string Email { get; set; }

        public string Senha { get; set; }

        public decimal Comissao { get; set; }




        public Vendedor(int id, string razaoSocial, string nomeFantasia, string cnpj, string email, string senha, decimal comissao)

        {
            Id = id;
            RazaoSocial = razaoSocial;
            NomeFantasia = nomeFantasia;
            CNPJ = cnpj;
            Email = email;
            Senha = senha;
            Comissao = comissao;



        }


    }
}