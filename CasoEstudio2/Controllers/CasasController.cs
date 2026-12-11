using CasoEstudio2.Models;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CasoEstudio2.Controllers
{
    public class CasasController : Controller
    {
        private readonly IConfiguration _configuration;

        public CasasController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet]
        public IActionResult ConsultarCasas()
        {
            using (var context = new SqlConnection(
                _configuration.GetConnectionString("CasoEstudioJN")))
            {
                var resultado = context.Query<CasasModel>(
                    "dbo.ConsultarCasas",
                    commandType: CommandType.StoredProcedure
                ).ToList();

                return View(resultado);
            }
        }
    }
}