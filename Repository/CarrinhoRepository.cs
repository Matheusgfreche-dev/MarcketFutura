using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using PIMVIII_MarcketFutura.Models;


namespace PIMVIII_MarcketFutura.Repository

{

    public class CarrinhoRepoeitory : ICarrinhoRepository
    {

        //Clientes
        public Response GetAllCarrinho(SqlConnection connection)
        {
            Response response = new Response();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM TBL_CARRINHO", connection);
            DataTable dt = new DataTable();
            List<Carrinho> listaCarrinho = new List<Carrinho>();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    Carrinho carrinho = new Carrinho();
                    carrinho.Id = Convert.ToInt32(dt.Rows[i]["Id"]);

                    carrinho.DataPedido = Convert.ToDateTime(dt.Rows[i]["DataPedido"]);

                    carrinho.StatusPedido = Convert.ToInt16(dt.Rows[i]["StatusPedido"]);

                    listaCarrinho.Add(carrinho);
                }
            }
            if (listaCarrinho.Count > 0)
            {
                response.StatusCode = 200;
                response.StatusMessage = "Carrinho resgatados";
                response.ListaCarrinho = listaCarrinho;

            }
            else
            {
                response.StatusCode = 100;
                response.StatusMessage = "Carrinho perdidos";
                response.ListaCarrinho = null;
            }
            return response;
        }

        public Response GetCarrinhoById(SqlConnection connection, int id)
        {
            Response response = new Response();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM TBL_CARRINHO WHERE ID = '" + id + "'", connection);
            DataTable dt = new DataTable();
            Carrinho carrinho = new Carrinho();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                
                carrinho.Id = Convert.ToInt32(dt.Rows[0]["Id"]);

                carrinho.DataPedido = Convert.ToDateTime(dt.Rows[0]["DataPedido"]);

                carrinho.StatusPedido = Convert.ToInt16(dt.Rows[0]["StatusPedido"]);


                response.StatusCode = 200;
                response.StatusMessage = "Carrinho resgatados";
                response.Carrinho = carrinho;
            }
            else
            {
                response.StatusCode = 100;
                response.StatusMessage = "Carrinho perdidos";
                response.Carrinho = null;
            }
            return response;
        }
        public Response AddCarrinho(SqlConnection connection, Carrinho carrinho)

        {
            Response response = new Response();
            SqlCommand cmd = new SqlCommand("INSERT INTO TBL_CARRINHO (ID, DATA_PEDIDO, STATUS_PEDIDO) VALUES(" + carrinho.Id + ", '" + carrinho.DataPedido + "', " + carrinho.StatusPedido + ")", connection);
            connection.Open();
            int i = cmd.ExecuteNonQuery();
            connection.Close();
            if (i > 0)

            {

                response.StatusCode = 200;
                response.StatusMessage = "Carrinho adicionado";
            }
            else
            {
                response.StatusCode = 100;
                response.StatusMessage = "Carrinho não foi criado!";
            }
            return response;

        }
        public Response UpdateCarrinho(SqlConnection connection, Carrinho carrinho)

        {
            Response response = new Response();
            SqlCommand cmd = new SqlCommand("UPDATE TBL_CARRINHO SET ID='" + carrinho.Id + "', DATA_PEDIDO= " + carrinho.DataPedido + ", STATUS_PEDIDO='" + carrinho.StatusPedido
            , connection);
            connection.Open();
            int i = cmd.ExecuteNonQuery();
            connection.Close();
            if (i > 0)

            {

                response.StatusCode = 200;
                response.StatusMessage = "Carrinho atualizado";
            }
            else
            {
                response.StatusCode = 100;
                response.StatusMessage = "Carrinho não foi atualizado!";
            }
            return response;

        }
        public Response DeleteCarrinho(SqlConnection connection, int id)

        {
            Response response = new Response();
            SqlCommand cmd = new SqlCommand("DELETE FROM TBL_CARRINHO WHERE ID=" + id + "", connection);
            connection.Open();
            int i = cmd.ExecuteNonQuery();
            connection.Close();
            if (i > 0)

            {

                response.StatusCode = 200;
                response.StatusMessage = "Carrinho deletado";
            }
            else
            {
                response.StatusCode = 100;
                response.StatusMessage = "Carrinho não foi deletado!";
            }
            return response;

        }


    }
}