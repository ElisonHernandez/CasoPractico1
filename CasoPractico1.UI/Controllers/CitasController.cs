using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using CasoPractico1.Abstracciones.LogicaDeNegocio.Citas.CrearCitas;
using CasoPractico1.Abstracciones.LogicaDeNegocio.Citas.ListarCitas;
using CasoPractico1.Abstracciones.LogicaDeNegocio.Citas.ListarServiciosCitas;
using CasoPractico1.Abstracciones.LogicaDeNegocio.Citas.ObtenerCitasPorId;
using CasoPractico1.Abstracciones.LogicaDeNegocio.Servicios.ActualizarServicios;
using CasoPractico1.Abstracciones.LogicaDeNegocio.Servicios.ListarServicios;
using CasoPractico1.Abstracciones.LogicaDeNegocio.Servicios.ObtenerServiciosPorId;
using CasoPractico1.Abstracciones.ModelosParaUI;
using CasoPractico1.LogicaDeNegocio.Citas;
using CasoPractico1.LogicaDeNegocio.Citas.CrearCitas;
using CasoPractico1.LogicaDeNegocio.Citas.ListarCitas;
using CasoPractico1.LogicaDeNegocio.Citas.ListarServiciosCitas;
using CasoPractico1.LogicaDeNegocio.Servicios.ListarServicios;
using CasoPractico1.LogicaDeNegocio.Servicios.ObtenerServiciosPorId;
using CasoPractico1.LogicaDeNegocio.Especialidades.ListarEspecialidades;
using CasoPractico1.Abstracciones.LogicaNegocio.Clinicas.ListarClinicas;
using CasoPractico1.LogicaNegocio.Clinicas.ListarClinicas;

using CasoPractico1.LogicaDeNegocio.Citas.ObtenerCitasPorIdentificacion;

namespace CasoPractico1.Controllers
{
	public class CitasController : Controller
	{


		private IListarServiciosCitasLN _listarServiciosCitas;
		private ICrearCitasLN _crearCitas;
		private IObtenerServiciosPorIdLN _obtenerServiciosPorId;
		private IListarCitasLN _listarCitas;
		private IObtenerCitasPorIdLN _obtenerCitasPorId;
		private IListarEspecialidadesLN _listarEspecialidades;
		private IListarClinicasLN _listarClinicas;
		private IObtenerCitasPorIdentificacionLN _obtenerCitasPorIdentificacion;


		public CitasController()
		{
			_listarServiciosCitas = new ListarServiciosCitasLN();
			_crearCitas = new CrearCitasLN();
			_obtenerServiciosPorId = new ObtenerServiciosPorIdLN();
			_listarCitas = new ListarCitasLN();
			_obtenerCitasPorId = new ObtenerCitasPorIdLN();
			_listarEspecialidades = new ListarEspecialidadesLN();
			_listarClinicas = new ListarClinicasLN();
			_obtenerCitasPorIdentificacion = new ObtenerCitasPorIdentificacionLN();
		}


		public ActionResult DetallesCitas(string identificacion, string mensaje)
		{
			if (string.IsNullOrEmpty(identificacion))
			{
				return RedirectToAction("ListarServiciosCitas", new { mensaje = "Por favor ingrese una identificación válida" });
			}

			List<BuscarCitaDTO> lasCitas = _obtenerCitasPorIdentificacion.Obtener(identificacion);

			if (lasCitas == null || lasCitas.Count == 0)
			{
				return RedirectToAction("ListarServiciosCitas", new { mensaje = "No se encontraron citas para la identificación: " + identificacion });
			}

			ViewBag.NombreCliente = lasCitas[0].NombreDeLaPersona;
			ViewBag.Identificacion = identificacion;

			List<EspecialidadesDTO> especialidades = _listarEspecialidades.Obtener();
			ViewBag.Especialidades = especialidades;

			List<ClinicasDTO> clinicas = _listarClinicas.Obtener();
			ViewBag.Clinicas = clinicas;

			return View(lasCitas);
		}
		public ActionResult ListarServiciosCitas(string mensaje)
		{

			ViewBag.MensajeError = mensaje;

			List<ServiciosDTO> laListaDeServiciosCitas = _listarServiciosCitas.Obtener();

			List<EspecialidadesDTO> especialidades = _listarEspecialidades.Obtener();
			ViewBag.Especialidades = especialidades;

			List<ClinicasDTO> clinicas = _listarClinicas.Obtener();
			ViewBag.Clinicas = clinicas;

			return View(laListaDeServiciosCitas);
		}

		
		public ActionResult Details()
		{
			return View();
		}

		

		public ActionResult CrearCitas(int id)
		{
			ViewBag.IdServicio = id;
			return View();
		}




		
		[HttpPost]
		public async Task<ActionResult> CrearCitas(int id, CitasDTO lasCitasCreadas)
		{
			try
			{

				ServiciosDTO elServicio = _obtenerServiciosPorId.Obtener(id);
				lasCitasCreadas.IdServicio = id;
				lasCitasCreadas.MontoTotal = elServicio.Monto * (elServicio.IVA / 100) + elServicio.Monto;
				int cita = await _crearCitas.Guardar(lasCitasCreadas);
				return RedirectToAction("ListarServiciosCitas");
			}
			catch
			{
				return View();
			}
		}

		
		public ActionResult CitasPorCliente(string identificacion)
		{
			if (string.IsNullOrEmpty(identificacion))
			{
				ViewBag.Citas = new List<BuscarCitaDTO>();
				return View();
			}

			List<BuscarCitaDTO> lasCitas = _obtenerCitasPorIdentificacion.Obtener(identificacion);

			if (lasCitas.Count > 0)
			{
				ViewBag.NombreCliente = lasCitas[0].NombreDeLaPersona;
				ViewBag.Identificacion = identificacion;
			}

			ViewBag.Citas = lasCitas;

			List<EspecialidadesDTO> especialidades = _listarEspecialidades.Obtener();
			ViewBag.Especialidades = especialidades;

			List<ClinicasDTO> clinicas = _listarClinicas.Obtener();
			ViewBag.Clinicas = clinicas;

			return View();
		}

		
		public ActionResult Edit(int id)
		{
			return View();
		}

		
		[HttpPost]
		public ActionResult Edit(int id, FormCollection collection)
		{
			try
			{
				

				return RedirectToAction("Index");
			}
			catch
			{
				return View();
			}
		}

	
		public ActionResult Delete(int id)
		{
			return View();
		}

		
		[HttpPost]
		public ActionResult Delete(int id, FormCollection collection)
		{
			try
			{
			

				return RedirectToAction("Index");
			}
			catch
			{
				return View();
			}
		}
	}
}