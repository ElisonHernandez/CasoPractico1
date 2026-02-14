using System.Threading.Tasks;
using CasoPractico1.Abstracciones.AccesoADatos.Especialidades.CrearEspecialidades;
using CasoPractico1.Abstracciones.LogicaNegocio.Especialidades.CrearEspecialidades;
using CasoPractico1.Abstracciones.ModelosParaUI;
using CasoPractico1.AccesoADatos.Especialidades.CrearEspecialidades;

namespace CasoPractico1.LogicaNegocio.Especialidades.CrearEspecialidades
{
	public class CrearEspecialidadesLN : ICrearEspecialidadesLN
	{
		private ICrearEspecialidadesAD _crear;

		public CrearEspecialidadesLN()
		{
			_crear = new CrearEspecialidadesAD();
		}

		public async Task<int> Guardar(EspecialidadesDTO laEspecialidad)
		{
			return await _crear.Guardar(laEspecialidad);
		}
	}
}