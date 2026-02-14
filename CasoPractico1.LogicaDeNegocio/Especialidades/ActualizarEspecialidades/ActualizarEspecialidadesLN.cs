using CasoPractico1.Abstracciones.AccesoADatos.Especialidades.ActualizarEspecialidades;
using CasoPractico1.Abstracciones.LogicaNegocio.Especialidades.ActualizarEspecialidades;
using CasoPractico1.Abstracciones.ModelosParaUI;
using CasoPractico1.AccesoADatos.Especialidades.ActualizarEspecialidades;

namespace CasoPractico1.LogicaDeNegocio.Especialidades.ActualizarEspecialidades
{
	public class ActualizarEspecialidadesLN : IActualizarEspecialidadesLN
	{
		private IActualizarEspecialidadesAD _actualizar;

		public ActualizarEspecialidadesLN()
		{
			_actualizar = new ActualizarEspecialidadesAD();
		}

		public int Actualizar(EspecialidadesDTO laEspecialidad)
		{
			return _actualizar.Actualizar(laEspecialidad);
		}
	}
}