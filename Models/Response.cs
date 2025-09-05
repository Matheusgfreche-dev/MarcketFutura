using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PIMVIII_MarcketFutura.Models
{
        public class Response 
    {
        public int StatusCode {get ; set;}

        public string StatusMessage {get ; set;}
        
        public Cliente Cliente  {get ; set;}

        public List<Cliente> ListaCliente {get ; set;}

        public List<Carrinho> ListaCarrinho {get ; set;}

        public Carrinho Carrinho  {get ; set;}


    }
}