namespace PIMVIII_MarcketFutura.Models
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Nome { get; set; }

        public long CPF { get; set; }

        public string Email { get; set; }

        public string Senha { get; set; }


        public Cliente() { }
        public Cliente(int id, string nome, long cpf, string email, string senha)

        {
            Id = id;
            Nome = nome;
            CPF = cpf;
            Email = email;
            Senha = senha;

        }


    }
}