using valoracion.Models;
using Microsoft.AspNetCore.Mvc;

namespace valoracion.Controllers
{
    public class SolicitudesController : Controller
    {
        // Lista estática para guardar las solicitudes en memoria mientras el programa está abierto
        private static List<SolicitudCredito> listaSolicitudes = new List<SolicitudCredito>
        {
            new SolicitudCredito
            {
                Id = 1,
                Socio = "Rosa Elena Mamani",
                CedulaIdentidad = "4829103",
                IngresoMensual = 4200.00m,
                TipoCredito = "Consumo",
                MontoSolicitado = 12000.00m,
                Plazo = 12,
                Garante = "",
                AceptaCondiciones = true
            },
            new SolicitudCredito
            {
                Id = 2,
                Socio = "Mario Alberto Quispe",
                CedulaIdentidad = "3951204",
                IngresoMensual = 6500.00m,
                TipoCredito = "Vivienda",
                MontoSolicitado = 45000.00m,
                Plazo = 36,
                Garante = "Lucía Quispe Condori",
                AceptaCondiciones = true
            },
            new SolicitudCredito
            {
                Id = 3,
                Socio = "Carmen Flores Rojas",
                CedulaIdentidad = "5120488",
                IngresoMensual = 3000.00m,
                TipoCredito = "Microcrédito",
                MontoSolicitado = 9000.00m,
                Plazo = 18,
                Garante = "",
                AceptaCondiciones = true
            }
        };

        private static int siguienteId = 4;

        // Pantalla 2: El listado (con filtro por tipo de crédito y total solicitado al pie)
        public IActionResult Index(string? tipo)
        {
            List<SolicitudCredito> listaFiltrada = new List<SolicitudCredito>();

            foreach (SolicitudCredito item in listaSolicitudes)
            {
                if (string.IsNullOrEmpty(tipo) || item.TipoCredito == tipo)
                {
                    listaFiltrada.Add(item);
                }
            }

            decimal totalSolicitado = 0;
            foreach (SolicitudCredito item in listaFiltrada)
            {
                if (item.MontoSolicitado != null)
                {
                    totalSolicitado = totalSolicitado + item.MontoSolicitado.Value;
                }
            }

            ViewBag.TipoSeleccionado = tipo;
            ViewBag.TotalSolicitado = totalSolicitado;

            return View(listaFiltrada);
        }

        // Pantalla 1: Mostrar el formulario vacío
        public IActionResult Crear()
        {
            SolicitudCredito nuevaSolicitud = new SolicitudCredito();
            return View(nuevaSolicitud);
        }

        // Pantalla 1: Recibir el formulario y validar todo en el servidor
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(SolicitudCredito solicitud)
        {
            // Quitar espacios al inicio y al final de los textos
            if (solicitud.Socio != null)
            {
                solicitud.Socio = solicitud.Socio.Trim();
            }
            if (solicitud.CedulaIdentidad != null)
            {
                solicitud.CedulaIdentidad = solicitud.CedulaIdentidad.Trim();
            }
            if (solicitud.Garante != null)
            {
                solicitud.Garante = solicitud.Garante.Trim();
            }

            // Revalidar el largo del nombre luego de quitar espacios
            if (!string.IsNullOrEmpty(solicitud.Socio))
            {
                if (solicitud.Socio.Length < 3 || solicitud.Socio.Length > 60)
                {
                    if (ModelState["Socio"] != null)
                    {
                        ModelState["Socio"]!.Errors.Clear();
                    }
                    ModelState.AddModelError("Socio", "El nombre del socio debe tener entre 3 y 60 caracteres.");
                }
            }

            // Si escribió algo no numérico en Ingreso mensual, mostrar mensaje claro en español
            if (!string.IsNullOrWhiteSpace(Request.Form["IngresoMensual"]) && solicitud.IngresoMensual == null)
            {
                if (ModelState["IngresoMensual"] != null)
                {
                    ModelState["IngresoMensual"]!.Errors.Clear();
                }
                ModelState.AddModelError("IngresoMensual", "Ingrese un monto válido (use punto para decimales, ej. 3500.50).");
            }

            // Validar Ingreso mensual: mayor que cero y hasta dos decimales
            if (solicitud.IngresoMensual != null)
            {
                if (solicitud.IngresoMensual <= 0)
                {
                    ModelState.AddModelError("IngresoMensual", "El ingreso mensual debe ser mayor que cero.");
                }
                else if (solicitud.IngresoMensual != Math.Round(solicitud.IngresoMensual.Value, 2))
                {
                    ModelState.AddModelError("IngresoMensual", "El ingreso mensual solo puede tener hasta dos decimales.");
                }
            }

            // Validar Tipo de crédito permitido
            if (!string.IsNullOrEmpty(solicitud.TipoCredito))
            {
                if (solicitud.TipoCredito != "Consumo" &&
                    solicitud.TipoCredito != "Vivienda" &&
                    solicitud.TipoCredito != "Microcrédito")
                {
                    ModelState.AddModelError("TipoCredito", "Seleccione un tipo de crédito válido (Consumo, Vivienda o Microcrédito).");
                }
            }

            // Si escribió algo no numérico en Monto solicitado, mostrar mensaje claro en español
            if (!string.IsNullOrWhiteSpace(Request.Form["MontoSolicitado"]) && solicitud.MontoSolicitado == null)
            {
                if (ModelState["MontoSolicitado"] != null)
                {
                    ModelState["MontoSolicitado"]!.Errors.Clear();
                }
                ModelState.AddModelError("MontoSolicitado", "Ingrese un número válido para el monto solicitado.");
            }

            // Validar Monto solicitado: hasta dos decimales y máximo 10 veces el ingreso mensual
            if (solicitud.MontoSolicitado != null)
            {
                if (solicitud.MontoSolicitado != Math.Round(solicitud.MontoSolicitado.Value, 2))
                {
                    ModelState.AddModelError("MontoSolicitado", "El monto solicitado solo puede tener hasta dos decimales.");
                }

                if (solicitud.IngresoMensual != null && solicitud.IngresoMensual > 0)
                {
                    decimal maximoPermitido = solicitud.IngresoMensual.Value * 10;
                    if (solicitud.MontoSolicitado.Value > maximoPermitido)
                    {
                        ModelState.AddModelError("MontoSolicitado",
                            "El monto solicitado no puede superar 10 veces su ingreso mensual (máximo Bs " + maximoPermitido.ToString("N2") + ").");
                    }
                }
            }

            // Si escribió decimales o letras en Plazo, mostrar mensaje claro en español
            if (!string.IsNullOrWhiteSpace(Request.Form["Plazo"]) && solicitud.Plazo == null)
            {
                if (ModelState["Plazo"] != null)
                {
                    ModelState["Plazo"]!.Errors.Clear();
                }
                ModelState.AddModelError("Plazo", "El plazo debe ser un número entero entre 6 y 36 meses (sin decimales).");
            }

            // Validar Garante: obligatorio solo si el monto supera Bs 20,000
            if (solicitud.MontoSolicitado != null && solicitud.MontoSolicitado > 20000)
            {
                if (string.IsNullOrWhiteSpace(solicitud.Garante))
                {
                    ModelState.AddModelError("Garante", "El garante es obligatorio cuando el monto supera Bs 20,000.");
                }
            }

            // Validar Acepta las condiciones: obligatorio para guardar
            if (solicitud.AceptaCondiciones == false)
            {
                ModelState.AddModelError("AceptaCondiciones", "Debe marcar que acepta las condiciones para guardar la solicitud.");
            }

            // Si hay algún error, volver al formulario manteniendo lo que el usuario escribió
            if (!ModelState.IsValid)
            {
                return View(solicitud);
            }

            // Si todo es correcto, guardar en la lista en memoria y volver al listado
            solicitud.Id = siguienteId;
            siguienteId = siguienteId + 1;
            listaSolicitudes.Add(solicitud);

            TempData["MensajeExito"] = "La solicitud de " + solicitud.Socio + " se guardó correctamente.";

            return RedirectToAction("Index");
        }
    }
}
