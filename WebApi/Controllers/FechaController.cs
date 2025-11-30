using Microsoft.AspNetCore.Mvc;
using Servicio.Conversiones;

namespace WebApi.Controllers
{
    /// <summary>
    /// Controlador para obtener fechas en distintos formatos
    /// Autor: [Tu Nombre Aquí]
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class FechaController : ControllerBase
    {
        private readonly FechaService _fechaService;

        /// <summary>
        /// Constructor que recibe el servicio FechaService mediante inyección de dependencias
        /// </summary>
        /// <param name="fechaService">Instancia del servicio FechaService</param>
        public FechaController(FechaService fechaService)
        {
            _fechaService = fechaService;
        }

        /// <summary>
        /// Obtiene todas las fechas en distintos formatos
        /// Método: ObtenerTodasLasFechas()
        /// Parámetros: Ninguno
        /// </summary>
        /// <returns>Objeto con fechas en distintos formatos</returns>
        [HttpGet]
        public IActionResult ObtenerTodasLasFechas()
        {
            var resultado = _fechaService.ObtenerTodasLasFechas();
            return Ok(resultado);
        }

        /// <summary>
        /// Obtiene la fecha en formato corto (dd/MM/yyyy)
        /// Método: ObtenerFechaCorta()
        /// Parámetros: Ninguno
        /// </summary>
        /// <returns>Fecha en formato corto</returns>
        [HttpGet("corta")]
        public IActionResult ObtenerFechaCorta()
        {
            var resultado = _fechaService.ObtenerFechaCorta();
            return Ok(new { fechaCorta = resultado });
        }

        /// <summary>
        /// Obtiene la fecha en formato largo
        /// Método: ObtenerFechaLarga()
        /// Parámetros: Ninguno
        /// </summary>
        /// <returns>Fecha en formato largo</returns>
        [HttpGet("larga")]
        public IActionResult ObtenerFechaLarga()
        {
            var resultado = _fechaService.ObtenerFechaLarga();
            return Ok(new { fechaLarga = resultado });
        }

        /// <summary>
        /// Obtiene la fecha en formato ISO (yyyy-MM-dd)
        /// Método: ObtenerFechaISO()
        /// Parámetros: Ninguno
        /// </summary>
        /// <returns>Fecha en formato ISO</returns>
        [HttpGet("iso")]
        public IActionResult ObtenerFechaISO()
        {
            var resultado = _fechaService.ObtenerFechaISO();
            return Ok(new { fechaISO = resultado });
        }

        /// <summary>
        /// Obtiene la fecha completa con hora
        /// Método: ObtenerFechaCompleta()
        /// Parámetros: Ninguno
        /// </summary>
        /// <returns>Fecha y hora completa</returns>
        [HttpGet("completa")]
        public IActionResult ObtenerFechaCompleta()
        {
            var resultado = _fechaService.ObtenerFechaCompleta();
            return Ok(new { fechaCompleta = resultado });
        }

        /// <summary>
        /// Obtiene la fecha en formato RFC 1123
        /// Método: ObtenerFechaRFC1123()
        /// Parámetros: Ninguno
        /// </summary>
        /// <returns>Fecha en formato RFC 1123</returns>
        [HttpGet("rfc1123")]
        public IActionResult ObtenerFechaRFC1123()
        {
            var resultado = _fechaService.ObtenerFechaRFC1123();
            return Ok(new { fechaRFC1123 = resultado });
        }

        /// <summary>
        /// Obtiene la fecha en formato Unix timestamp
        /// Método: ObtenerFechaUnix()
        /// Parámetros: Ninguno
        /// </summary>
        /// <returns>Timestamp Unix</returns>
        [HttpGet("unix")]
        public IActionResult ObtenerFechaUnix()
        {
            var resultado = _fechaService.ObtenerFechaUnix();
            return Ok(new { fechaUnix = resultado });
        }

        /// <summary>
        /// Convierte una fecha específica a distintos formatos
        /// Método: ConvertirFecha(DateTime fecha)
        /// Parámetros: fecha (DateTime) - Fecha a convertir
        /// </summary>
        /// <param name="fecha">Fecha a convertir en formato yyyy-MM-dd</param>
        /// <returns>Objeto con la fecha en distintos formatos</returns>
        [HttpPost("convertir")]
        public IActionResult ConvertirFecha([FromBody] DateTime fecha)
        {
            var resultado = _fechaService.ConvertirFecha(fecha);
            return Ok(resultado);
        }
    }
}

