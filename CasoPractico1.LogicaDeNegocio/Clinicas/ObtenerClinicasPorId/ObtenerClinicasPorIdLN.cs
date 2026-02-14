using CasoPractico1.Abstracciones.AccesoADatos.Clinicas.ObtenerClinicasPorId;
using CasoPractico1.Abstracciones.LogicaNegocio.Clinicas.ObtenerClinicasPorId;
using CasoPractico1.Abstracciones.ModelosParaUI;
using CasoPractico1.AccesoADatos.Clinicas.ObtenerClinicasPorId;

namespace CasoPractico1.LogicaNegocio.Clinicas.ObtenerClinicasPorId
{
	public class ObtenerClinicasPorIdLN : IObtenerClinicasPorIdLN
	{
		private IObtenerClinicasPorIdAD _obtener;

		public ObtenerClinicasPorIdLN()
		{
			_obtener = new ObtenerClinicasPorIdAD();
		}

		public ClinicasDTO Obtener(int id)
		{
			return _obtener.Obtener(id);
		}
	}
}