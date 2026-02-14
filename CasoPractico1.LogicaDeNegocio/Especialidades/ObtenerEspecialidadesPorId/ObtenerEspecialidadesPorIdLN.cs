using CasoPractico1.Abstracciones.AccesoADatos.Especialidades.ObtenerEspecialidadesPorId;

using CasoPractico1.Abstracciones.LogicaNegocio.Especialidades.ObtenerEspecialidadesPorId;
using CasoPractico1.Abstracciones.ModelosParaUI;
using CasoPractico1.AccesoADatos.Especialidades.ObtenerEspecialidadesPorId;

namespace CasoPractico1.LogicaDeNegocio.Especialidades.ObtenerEspecialidadesPorId
{
	public class ObtenerEspecialidadesPorIdLN : IObtenerEspecialidadesPorIdLN
	{
		private IObtenerEspecialidadesPorIdAD _obtener;

		public ObtenerEspecialidadesPorIdLN()
		{
			_obtener = new ObtenerEspecialidadesPorIdAD();
		}

		public EspecialidadesDTO Obtener(int id)
		{
			return _obtener.Obtener(id);
		}
	}
}