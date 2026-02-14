using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using CasoPractico1.Abstracciones.AccesoADatos.Citas.ListarCitas;
using CasoPractico1.Abstracciones.LogicaDeNegocio.Citas.ListarCitas;
using CasoPractico1.Abstracciones.LogicaDeNegocio.Servicios.ActualizarServicios;
using CasoPractico1.Abstracciones.LogicaDeNegocio.Servicios.CrearServicios;
using CasoPractico1.Abstracciones.LogicaDeNegocio.Servicios.ListarServicios;
using CasoPractico1.Abstracciones.LogicaDeNegocio.Servicios.ObtenerServiciosPorId;

using CasoPractico1.Abstracciones.ModelosParaUI;
using CasoPractico1.LogicaDeNegocio.Citas.ListarCitas;
using CasoPractico1.LogicaDeNegocio.Servicios;
using CasoPractico1.LogicaDeNegocio.Servicios.ActualizarServicios;
using CasoPractico1.LogicaDeNegocio.Servicios.ListarServicios;
using CasoPractico1.LogicaDeNegocio.Servicios.ObtenerServiciosPorId;
using CasoPractico1.LogicaDeNegocio.Especialidades.ListarEspecialidades;
using CasoPractico1.Abstracciones.LogicaNegocio.Clinicas.ListarClinicas;
using CasoPractico1.LogicaNegocio.Clinicas.ListarClinicas;

namespace CasoPractico1.Controllers
{


	public class ServiciosController : Controller
	{



		private IListarServiciosLN _listarServicios;
		private ICrearServiciosLN _crearServicios;
		IObtenerServiciosPorIdLN _obtenerServiciosPorId;
		IActualizarServiciosLN _actualizarServicios;
		IListarCitasLN _listarCitas;
		IListarEspecialidadesLN _listarEspecialidades;
		IListarClinicasLN _listarClinicas;



		public ServiciosController()
		{
			_listarServicios = new ListarServiciosLN();
			_crearServicios = new CrearServiciosLN();
			_obtenerServiciosPorId = new ObtenerServiciosPorIdLN();
			_actualizarServicios = new ActualizarServiciosLN();
			_listarCitas = new ListarCitasLN();
			_listarEspecialidades = new ListarEspecialidadesLN();
			_listarClinicas = new ListarClinicasLN();

		}





		public ActionResult ListarCitas(int id)
		{
			List<CitasDTO> laListaDeCitas = _listarCitas.Obtener(id);
			return View(laListaDeCitas);


		}

		
		public ActionResult ListarServicios()
		{
			List<ServiciosDTO> laListaDeServicios = _listarServicios.Obtener();

		
			List<EspecialidadesDTO> especialidades = _listarEspecialidades.Obtener();
			ViewBag.Especialidades = especialidades;

			List<ClinicasDTO> clinicas = _listarClinicas.Obtener();
			ViewBag.Clinicas = clinicas;

			return View(laListaDeServicios);
		}

		public ActionResult DetallesServicios(int id)
		{
			ServiciosDTO elServicios = _obtenerServiciosPorId.Obtener(id);
			return View(elServicios);
		}


	
		public ActionResult CrearServicios()
		{
			List<SelectListItem> especialidadesHardcodeadas = new List<SelectListItem>
			{
				new SelectListItem { Value = "1", Text = "Medicina general" },
				new SelectListItem { Value = "2", Text = "Imagenología" },
				new SelectListItem { Value = "3", Text = "Microbiología" }
			};

			List<EspecialidadesDTO> especialidades = _listarEspecialidades.Obtener();
			List<SelectListItem> especialidadesDesdeBD = especialidades.Select(e => new SelectListItem
			{
				Value = e.Id.ToString(),
				Text = e.Nombre
			}).ToList();

			List<SelectListItem> todasLasEspecialidades = especialidadesHardcodeadas.Concat(especialidadesDesdeBD).ToList();
			ViewBag.Especialidades = todasLasEspecialidades;

			List<ClinicasDTO> clinicas = _listarClinicas.Obtener();
			List<SelectListItem> clinicasDesdeBD = clinicas.Select(c => new SelectListItem
			{
				Value = c.Id.ToString(),
				Text = c.Nombre
			}).ToList();
			ViewBag.Clinicas = clinicasDesdeBD;

			return View();
		}

		[HttpPost]
		public async Task<ActionResult> CrearServicios(ServiciosDTO elServiciosCreado)
		{
			try
			{

				int cantidadDeRegistros = await _crearServicios.Guardar(elServiciosCreado);



				return RedirectToAction("ListarServicios");
			}
			catch
			{
				List<SelectListItem> especialidadesHardcodeadas = new List<SelectListItem>
				{
					new SelectListItem { Value = "1", Text = "Medicina general" },
					new SelectListItem { Value = "2", Text = "Imagenología" },
					new SelectListItem { Value = "3", Text = "Microbiología" }
				};

				List<EspecialidadesDTO> especialidades = _listarEspecialidades.Obtener();
				List<SelectListItem> especialidadesDesdeBD = especialidades.Select(e => new SelectListItem
				{
					Value = e.Id.ToString(),
					Text = e.Nombre
				}).ToList();

				List<SelectListItem> todasLasEspecialidades = especialidadesHardcodeadas.Concat(especialidadesDesdeBD).ToList();
				ViewBag.Especialidades = todasLasEspecialidades;

				List<ClinicasDTO> clinicas = _listarClinicas.Obtener();
				List<SelectListItem> clinicasDesdeBD = clinicas.Select(c => new SelectListItem
				{
					Value = c.Id.ToString(),
					Text = c.Nombre
				}).ToList();
				ViewBag.Clinicas = clinicasDesdeBD;

				return View();
			}
		}

		
		public ActionResult EditarServicios(int id)
		{
			ServiciosDTO elServicios = _obtenerServiciosPorId.Obtener(id);

			List<SelectListItem> especialidadesHardcodeadas = new List<SelectListItem>
			{
				new SelectListItem { Value = "1", Text = "Medicina general" },
				new SelectListItem { Value = "2", Text = "Imagenología" },
				new SelectListItem { Value = "3", Text = "Microbiología" }
			};

			List<EspecialidadesDTO> especialidades = _listarEspecialidades.Obtener();
			List<SelectListItem> especialidadesDesdeBD = especialidades.Select(e => new SelectListItem
			{
				Value = e.Id.ToString(),
				Text = e.Nombre
			}).ToList();

			List<SelectListItem> todasLasEspecialidades = especialidadesHardcodeadas.Concat(especialidadesDesdeBD).ToList();
			ViewBag.Especialidades = todasLasEspecialidades;

			List<ClinicasDTO> clinicas = _listarClinicas.Obtener();
			List<SelectListItem> clinicasDesdeBD = clinicas.Select(c => new SelectListItem
			{
				Value = c.Id.ToString(),
				Text = c.Nombre
			}).ToList();
			ViewBag.Clinicas = clinicasDesdeBD;

			return View(elServicios);
		}

		
		[HttpPost]
		public ActionResult EditarServicios(ServiciosDTO elServiciosCreado)
		{
			try
			{
				int cantidadDeRegistros = _actualizarServicios.Actualizar(elServiciosCreado);
				return RedirectToAction("ListarServicios");
			}
			catch
			{
				List<SelectListItem> especialidadesHardcodeadas = new List<SelectListItem>
				{
					new SelectListItem { Value = "1", Text = "Medicina general" },
					new SelectListItem { Value = "2", Text = "Imagenología" },
					new SelectListItem { Value = "3", Text = "Microbiología" }
				};

				List<EspecialidadesDTO> especialidades = _listarEspecialidades.Obtener();
				List<SelectListItem> especialidadesDesdeBD = especialidades.Select(e => new SelectListItem
				{
					Value = e.Id.ToString(),
					Text = e.Nombre
				}).ToList();

				List<SelectListItem> todasLasEspecialidades = especialidadesHardcodeadas.Concat(especialidadesDesdeBD).ToList();
				ViewBag.Especialidades = todasLasEspecialidades;

				List<ClinicasDTO> clinicas = _listarClinicas.Obtener();
				List<SelectListItem> clinicasDesdeBD = clinicas.Select(c => new SelectListItem
				{
					Value = c.Id.ToString(),
					Text = c.Nombre
				}).ToList();
				ViewBag.Clinicas = clinicasDesdeBD;

				return View(elServiciosCreado);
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