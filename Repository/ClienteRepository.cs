using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using PIMVIII_MarcketFutura.Models;


namespace PIMVIII_MarcketFutura.Repository
    
{

    public class ClienteRepoeitory : IClienteRepository
    {
        //Clientes
        public Response GetAllCliente(SqlConnection connection)
        {
            Response response = new Response();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM TBL_CLIENTE", connection);
            DataTable dt = new DataTable();
            List<Cliente> listaCliente = new List<Cliente>();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    Cliente cliente = new Cliente();
                    cliente.Id = Convert.ToInt32(dt.Rows[i]["Id"]);

                    cliente.Nome = Convert.ToString(dt.Rows[i]["Nome"]);

                    cliente.CPF = Convert.ToInt64(dt.Rows[i]["CPF"]);

                    cliente.Email = Convert.ToString(dt.Rows[i]["Email"]);

                    cliente.Senha = Convert.ToString(dt.Rows[i]["Senha"]);
                    listaCliente.Add(cliente);
                }
            }
            if (listaCliente.Count > 0)
            {
                response.StatusCode = 200;
                response.StatusMessage = "Clientes resgatados";
                response.ListaCliente = listaCliente;

            }
            else
            {
                response.StatusCode = 100;
                response.StatusMessage = "Clientes perdidos";
                response.ListaCliente = null;
            }
            return response;
        }

        public Response GetClienteById(SqlConnection connection, int id)
        {
            Response response = new Response();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM TBL_CLIENTE WHERE ID = '" + id + "'", connection);
            DataTable dt = new DataTable();
            Cliente clientes = new Cliente();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                Cliente cliente = new Cliente();
                cliente.Id = Convert.ToInt32(dt.Rows[0]["Id"]);

                cliente.Nome = Convert.ToString(dt.Rows[0]["Nome"]);

                cliente.CPF = Convert.ToInt64(dt.Rows[0]["CPF"]);

                cliente.Email = Convert.ToString(dt.Rows[0]["Email"]);

                cliente.Senha = Convert.ToString(dt.Rows[0]["Senha"]);

                response.StatusCode = 200;
                response.StatusMessage = "Clientes resgatados";
                response.Cliente = cliente;
            }
            else
            {
                response.StatusCode = 100;
                response.StatusMessage = "Clientes perdidos";
                response.Cliente = null;
            }
            return response;
        }
        public Response AddCliente(SqlConnection connection, Cliente cliente)

        {
            Response response = new Response();
            SqlCommand cmd = new SqlCommand("INSERT INTO TBL_CLIENTE (ID, NOME, CPF, EMAIL, SENHA) VALUES(" + cliente.Id + ", '" + cliente.Nome + "', " + cliente.CPF + ",  '" + cliente.Email + "', '" + cliente.Senha + "')", connection);
            connection.Open();
            int i = cmd.ExecuteNonQuery();
            connection.Close();
            if (i > 0)

            {

                response.StatusCode = 200;
                response.StatusMessage = "Cliente adicionado";
            }
            else
            {
                response.StatusCode = 100;
                response.StatusMessage = "Cliente não foi cadastrado!";
            }
            return response;

        }
        public Response UpdateCliente(SqlConnection connection, Cliente cliente)

        {
            Response response = new Response();
            SqlCommand cmd = new SqlCommand("UPDATE TBL_CLIENTE SET NOME='" + cliente.Nome + "', CPF= " + cliente.CPF + ", EMAIL='" + cliente.Email + "', SENHA='" + cliente.Senha + "' WHERE ID=" + cliente.Id + "", connection);
            connection.Open();
            int i = cmd.ExecuteNonQuery();
            connection.Close();
            if (i > 0)

            {

                response.StatusCode = 200;
                response.StatusMessage = "Cliente atualizado";
            }
            else
            {
                response.StatusCode = 100;
                response.StatusMessage = "Cliente não foi atualizado!";
            }
            return response;

        }
        public Response DeleteCliente(SqlConnection connection,int id)

        {
            Response response = new Response();
            SqlCommand cmd = new SqlCommand("DELETE FROM TBL_CLIENTE WHERE ID="+id+"", connection);
            connection.Open();
            int i = cmd.ExecuteNonQuery();
            connection.Close();
            if (i > 0)

            {

                response.StatusCode = 200;
                response.StatusMessage = "Cliente deletado";
            }
            else
            {
                response.StatusCode = 100;
                response.StatusMessage = "Cliente não foi deletado!";
            }
            return response;

        }


    }
}