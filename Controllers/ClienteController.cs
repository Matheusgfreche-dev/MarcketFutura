using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using PIMVIII_MarcketFutura.Models;
using PIMVIII_MarcketFutura.Repository;

namespace PIMVIII_MarketFutura.Controllers
{
    [Route("api/Cliente")]
    [ApiController]

    public class ClienteController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IClienteRepository _ClienteRepository;


        public ClienteController(IConfiguration configuration, IClienteRepository clienteRepository)
        {
            _configuration = configuration;
            _ClienteRepository = clienteRepository;
        }
        [HttpGet]
        [Route("GetAllClientes")]
        public Response GetAllClientes()
        {
            //  SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("CrudConnection").ToString());
            string constr = @"Data Source=DESKTOP-R7EMV1R\MSSQLSERVER01-GP8F496;Initial Catalog=Demodb;User ID=Admin;Password=1234";
            SqlConnection connection = new SqlConnection(constr);
            Response response = new Response();
            //DAL dal = new DAL();
            response = _ClienteRepository.GetAllCliente(connection);

            return response;
        }
        [HttpGet]
        [Route("GetClienteById/{id}")]
        public Response GetClienteById(int id)
        {
            SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("CrudConnection").ToString());
            Response response = new Response();
            //DAL dal = new DAL();
            response = _ClienteRepository.GetClienteById(connection, id);

            return response;
        }
        [HttpPost]
        [Route("AddCliente")]
        public Response AddCliente(Cliente cliente)
        {
            SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("CrudConnection").ToString());
            Response response = new Response();
           // DAL dal = new DAL();
            response = _ClienteRepository.AddCliente(connection, cliente);

            return response;
        }
        [HttpPut]
        [Route("UpdateCliente")]
        public Response UpdateCliente(Cliente cliente)
        {
            SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("CrudConnection").ToString());
            Response response = new Response();
           // DAL dal = new DAL();
            response = _ClienteRepository.UpdateCliente(connection, cliente);

            return response;
        }
        [HttpDelete]
        [Route("DeleteCliente/{id}")]
        public Response DeleteCliente(int id)
        {
            SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("CrudConnection").ToString());
            Response response = new Response();
           // DAL dal = new DAL();
            response = _ClienteRepository.DeleteCliente(connection, id);

            return response;
        }


    }
}