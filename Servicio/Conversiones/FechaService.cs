namespace Servicio.Conversiones
{
    /// <summary>
    /// Servicio para convertir fechas a distintos formatos
    /// </summary>
    public class FechaService
    {
        /// <summary>
        /// Obtiene la fecha actual en formato corto (dd/MM/yyyy)
        /// </summary>
        /// <returns>Fecha en formato corto</returns>
        public string ObtenerFechaCorta()
        {
            return DateTime.Now.ToString("dd/MM/yyyy");
        }

        /// <summary>
        /// Obtiene la fecha actual en formato largo
        /// </summary>
        /// <returns>Fecha en formato largo</returns>
        public string ObtenerFechaLarga()
        {
            return DateTime.Now.ToString("dddd, dd 'de' MMMM 'de' yyyy", new System.Globalization.CultureInfo("es-ES"));
        }

        /// <summary>
        /// Obtiene la fecha actual en formato ISO (yyyy-MM-dd)
        /// </summary>
        /// <returns>Fecha en formato ISO</returns>
        public string ObtenerFechaISO()
        {
            return DateTime.Now.ToString("yyyy-MM-dd");
        }

        /// <summary>
        /// Obtiene la fecha actual en formato completo con hora
        /// </summary>
        /// <returns>Fecha y hora completa</returns>
        public string ObtenerFechaCompleta()
        {
            return DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        /// <summary>
        /// Obtiene la fecha actual en formato RFC 1123
        /// </summary>
        /// <returns>Fecha en formato RFC 1123</returns>
        public string ObtenerFechaRFC1123()
        {
            return DateTime.Now.ToString("R");
        }

        /// <summary>
        /// Obtiene la fecha actual en formato Unix timestamp
        /// </summary>
        /// <returns>Timestamp Unix</returns>
        public long ObtenerFechaUnix()
        {
            return ((DateTimeOffset)DateTime.Now).ToUnixTimeSeconds();
        }

        /// <summary>
        /// Obtiene todas las fechas en distintos formatos
        /// </summary>
        /// <returns>Objeto con todas las fechas formateadas</returns>
        public object ObtenerTodasLasFechas()
        {
            return new
            {
                fechaCorta = ObtenerFechaCorta(),
                fechaLarga = ObtenerFechaLarga(),
                fechaISO = ObtenerFechaISO(),
                fechaCompleta = ObtenerFechaCompleta(),
                fechaRFC1123 = ObtenerFechaRFC1123(),
                fechaUnix = ObtenerFechaUnix()
            };
        }

        /// <summary>
        /// Convierte una fecha específica a distintos formatos
        /// </summary>
        /// <param name="fecha">Fecha a convertir</param>
        /// <returns>Objeto con la fecha en distintos formatos</returns>
        public object ConvertirFecha(DateTime fecha)
        {
            return new
            {
                fechaCorta = fecha.ToString("dd/MM/yyyy"),
                fechaLarga = fecha.ToString("dddd, dd 'de' MMMM 'de' yyyy", new System.Globalization.CultureInfo("es-ES")),
                fechaISO = fecha.ToString("yyyy-MM-dd"),
                fechaCompleta = fecha.ToString("dd/MM/yyyy HH:mm:ss"),
                fechaRFC1123 = fecha.ToString("R"),
                fechaUnix = ((DateTimeOffset)fecha).ToUnixTimeSeconds()
            };
        }
    }
}

