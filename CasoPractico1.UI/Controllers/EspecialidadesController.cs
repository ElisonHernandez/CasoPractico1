using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Mvc;
using CasoPractico1.Abstracciones.AccesoADatos.Especialidades.ListarEspecialidades;

using CasoPractico1.Abstracciones.LogicaNegocio.Especialidades.ActualizarEspecialidades;
using CasoPractico1.Abstracciones.LogicaNegocio.Especialidades.CrearEspecialidades;
using CasoPractico1.Abstracciones.LogicaNegocio.Especialidades.EliminarEspecialidades;
using CasoPractico1.Abstracciones.LogicaNegocio.Especialidades.ObtenerEspecialidadesPorId;
using CasoPractico1.Abstracciones.ModelosParaUI;
using CasoPractico1.LogicaDeNegocio.Especialidades.ActualizarEspecialidades;
using CasoPractico1.LogicaDeNegocio.Especialidades.EliminarEspecialidades;
using CasoPractico1.LogicaDeNegocio.Especialidades.ListarEspecialidades;
using CasoPractico1.LogicaDeNegocio.Especialidades.ObtenerEspecialidadesPorId;
using CasoPractico1.LogicaNegocio.Especialidades.CrearEspecialidades;

namespace CasoPractico1.UI.Controllers
{
	public class EspecialidadesController : Controller
	{
		private ListarEspecialidadesLN _listarEspecialidades;
		private ICrearEspecialidadesLN _crearEspecialidades;
		private IObtenerEspecialidadesPorIdLN _obtenerEspecialidadesPorId;
		private IActualizarEspecialidadesLN _actualizarEspecialidades;
		private IEliminarEspecialidadesLN _eliminarEspecialidades;

		public EspecialidadesController()
		{
			_listarEspecialidades = new ListarEspecialidadesLN();
			_crearEspecialidades = new CrearEspecialidadesLN();
			_obtenerEspecialidadesPorId = new ObtenerEspecialidadesPorIdLN();
			_actualizarEspecialidades = new ActualizarEspecialidadesLN();
			_eliminarEspecialidades = new EliminarEspecialidadesLN();
		}

	
		public ActionResult ListarEspecialidades()
		{
			List<EspecialidadesDTO> laListaDeEspecialidades = _listarEspecialidades.Obtener();
			return View(laListaDeEspecialidades);
		}

		
		public ActionResult DetallesEspecialidades(int id)
		{
			EspecialidadesDTO laEspecialidad = _obtenerEspecialidadesPorId.Obtener(id);
			return View(laEspecialidad);
		}

		
		public ActionResult CrearEspecialidades()
		{
			return View();
		}

	
		[HttpPost]
		public async Task<ActionResult> CrearEspecialidades(EspecialidadesDTO laEspecialidadCreada)
		{
			try
			{
				int cantidadDeRegistros = await _crearEspecialidades.Guardar(laEspecialidadCreada);
				return RedirectToAction("ListarEspecialidades");
			}
			catch
			{
				return View();
			}
		}

	
		public ActionResult EditarEspecialidades(int id)
		{
			EspecialidadesDTO laEspecialidad = _obtenerEspecialidadesPorId.Obtener(id);
			return View(laEspecialidad);
		}

		
		[HttpPost]
		public ActionResult EditarEspecialidades(EspecialidadesDTO laEspecialidadEditada)
		{
			try
			{
				int cantidadDeRegistros = _actualizarEspecialidades.Actualizar(laEspecialidadEditada);
				return RedirectToAction("ListarEspecialidades");
			}
			catch
			{
				return View(laEspecialidadEditada);
			}
		}

		
		public ActionResult EliminarEspecialidades(int id)
		{
			EspecialidadesDTO laEspecialidad = _obtenerEspecialidadesPorId.Obtener(id);
			return View(laEspecialidad);
		}

		
		[HttpPost]
		public ActionResult EliminarEspecialidadesConfirmado(int id)
		{
			try
			{
				int cantidadDeRegistros = _eliminarEspecialidades.Eliminar(id);
				return RedirectToAction("ListarEspecialidades");
			}
			catch
			{
				return View();
			}
		}
	}
}