using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Data.SqlClient;
namespace PIMVIII_MarcketFutura.Models
{



class Program
{
    static void Main()
    {
        // Substitua "seuConnectionString" pela sua string de conexão real
        string connectionString = "Data Source=DESKTOP-R7EMV1R\\MSSQLSERVER01;Initial Catalog=banco_de_dadosPIMVIII;User ID=Admin;Password=1234";

        string query = "SELECT ID, NOME FROM TBL_CLIENTE";

        // Criar uma conexão usando a string de conexão
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            try
            {
                // Abrir a conexão
                connection.Open();

                // Criar um comando para executar a consulta
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Executar a consulta e obter um leitor de dados
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        // Iterar pelos resultados
                        while (reader.Read())
                        {
                            // Exemplo: imprimir os valores das colunas Nome e Sobrenome
                            Console.WriteLine($"ID: {reader["ID"]}, NOME: {reader["NOME"]}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ocorreu um erro: {ex.Message}");
            }
        }
    }
}
}