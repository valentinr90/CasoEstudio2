using CasoEstudio2.Models;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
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

        // Cargar las casas disponibles
        private void CargarCasasDisponibles()
        {
            using (var context = new SqlConnection(
                _configuration.GetConnectionString("CasoEstudioJN")))
            {
                var casas = context.Query<CasasModel>(
                    "dbo.ConsultarCasasDisponibles",
                    commandType: CommandType.StoredProcedure
                ).ToList();

                ViewBag.Casas = new SelectList(
                    casas, "IdCasa", "DescripcionCasa");
            }
        }

        // Mostrar la vista de alquiler
        [HttpGet]
        public IActionResult AlquilarCasa()
        {
            CargarCasasDisponibles();

            return View(new CasasModel());
        }

        // Consultar el precio de la casa seleccionada
        [HttpGet]
        public IActionResult ConsultarPrecioCasa(long idCasa)
        {
            using (var context = new SqlConnection(
                _configuration.GetConnectionString("CasoEstudioJN")))
            {
                var parametros = new DynamicParameters();

                parametros.Add("@IdCasa", idCasa);

                var precio = context.QueryFirstOrDefault<decimal?>(
                    "dbo.ConsultarPrecioCasa",
                    parametros,
                    commandType: CommandType.StoredProcedure);

                return Json(precio);
            }
        }

        // Registrar el alquiler
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AlquilarCasa(CasasModel model)
        {
            if (!ModelState.IsValid)
            {
                CargarCasasDisponibles();
                return View(model);
            }

            using (var context = new SqlConnection(
                _configuration.GetConnectionString("CasoEstudioJN")))
            {
                var parametros = new DynamicParameters();

                parametros.Add("@IdCasa", model.IdCasa);
                parametros.Add("@UsuarioAlquiler",
                    model.UsuarioAlquiler!.Trim());

                var resultado = context.QuerySingle<int>(
                    "dbo.AlquilarCasa",
                    parametros,
                    commandType: CommandType.StoredProcedure);

                if (resultado > 0)
                {
                    return RedirectToAction("ConsultarCasas");
                }

                ViewBag.Mensaje = "La casa seleccionada ya no está disponible.";
            }

            CargarCasasDisponibles();

            return View(model);
        }
    }
}