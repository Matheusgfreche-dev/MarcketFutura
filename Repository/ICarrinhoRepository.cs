using System.Data.SqlClient;
using PIMVIII_MarcketFutura.Models;



namespace PIMVIII_MarcketFutura.Repository
{
    public interface ICarrinhoRepository
    {

        Response? GetAllCarrinho(SqlConnection connection);
        Response? GetCarrinhoById(SqlConnection connection, int id);
        Response? AddCarrinho(SqlConnection connection, Carrinho carrinho);
        Response? UpdateCarrinho(SqlConnection connection, Carrinho carrinho);
        Response? DeleteCarrinho(SqlConnection connection, int id);


    }






}