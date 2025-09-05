using System.Data.SqlClient;
using PIMVIII_MarcketFutura.Models;



namespace PIMVIII_MarcketFutura.Repository
{
    public interface IClienteRepository
    {

        Response? GetAllCliente(SqlConnection connection);
        Response? GetClienteById(SqlConnection connection, int id);
        Response? AddCliente(SqlConnection connection, Cliente cliente);
        Response? UpdateCliente(SqlConnection connection, Cliente cliente);
        Response? DeleteCliente(SqlConnection connection, int id);


    }






}
