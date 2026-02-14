using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Mvc;
using CasoPractico1.Abstracciones.LogicaNegocio.Clinicas.ActualizarClinicas;
using CasoPractico1.Abstracciones.LogicaNegocio.Clinicas.CrearClinicas;
using CasoPractico1.Abstracciones.LogicaNegocio.Clinicas.EliminarClinicas;
using CasoPractico1.Abstracciones.LogicaNegocio.Clinicas.ListarClinicas;
using CasoPractico1.Abstracciones.LogicaNegocio.Clinicas.ObtenerClinicasPorId;
using CasoPractico1.Abstracciones.ModelosParaUI;
using CasoPractico1.LogicaNegocio.Clinicas.ActualizarClinicas;
using CasoPractico1.LogicaNegocio.Clinicas.CrearClinicas;
using CasoPractico1.LogicaNegocio.Clinicas.EliminarClinicas;
using CasoPractico1.LogicaNegocio.Clinicas.ListarClinicas;
using CasoPractico1.LogicaNegocio.Clinicas.ObtenerClinicasPorId;

namespace CasoPractico1.UI.Controllers
{
	public class ClinicasController : Controller
	{
		private IListarClinicasLN _listarClinicas;
		private ICrearClinicasLN _crearClinicas;
		private IObtenerClinicasPorIdLN _obtenerClinicasPorId;
		private IActualizarClinicasLN _actualizarClinicas;
		private IEliminarClinicasLN _eliminarClinicas;

		public ClinicasController()
		{
			_listarClinicas = new ListarClinicasLN();
			_crearClinicas = new CrearClinicasLN();
			_obtenerClinicasPorId = new ObtenerClinicasPorIdLN();
			_actualizarClinicas = new ActualizarClinicasLN();
			_eliminarClinicas = new EliminarClinicasLN();
		}

		
		public ActionResult ListarClinicas()
		{
			List<ClinicasDTO> laListaDeClinicas = _listarClinicas.Obtener();
			return View(laListaDeClinicas);
		}

		
		public ActionResult DetallesClinicas(int id)
		{
			ClinicasDTO laClinica = _obtenerClinicasPorId.Obtener(id);
			return View(laClinica);
		}

		public ActionResult CrearClinicas()
		{
			return View();
		}

		[HttpPost]
		public async Task<ActionResult> CrearClinicas(ClinicasDTO laClinicaCreada)
		{
			try
			{
				int cantidadDeRegistros = await _crearClinicas.Guardar(laClinicaCreada);
				return RedirectToAction("ListarClinicas");
			}
			catch
			{
				return View();
			}
		}

		
		public ActionResult EditarClinicas(int id)
		{
			ClinicasDTO laClinica = _obtenerClinicasPorId.Obtener(id);
			return View(laClinica);
		}

		[HttpPost]
		public ActionResult EditarClinicas(ClinicasDTO laClinicaEditada)
		{
			try
			{
				int cantidadDeRegistros = _actualizarClinicas.Actualizar(laClinicaEditada);
				return RedirectToAction("ListarClinicas");
			}
			catch
			{
				return View(laClinicaEditada);
			}
		}

		
		public ActionResult EliminarClinicas(int id)
		{
			ClinicasDTO laClinica = _obtenerClinicasPorId.Obtener(id);
			return View(laClinica);
		}

		
		[HttpPost]
		public ActionResult EliminarClinicasConfirmado(int id)
		{
			try
			{
				int cantidadDeRegistros = _eliminarClinicas.Eliminar(id);
				return RedirectToAction("ListarClinicas");
			}
			catch
			{
				return View();
			}
		}
	}
}