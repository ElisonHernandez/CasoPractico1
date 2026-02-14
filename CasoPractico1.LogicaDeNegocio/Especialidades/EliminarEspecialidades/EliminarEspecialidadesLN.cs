using CasoPractico1.Abstracciones.AccesoADatos.Especialidades.EliminarEspecialidades;
using CasoPractico1.Abstracciones.LogicaNegocio.Especialidades.EliminarEspecialidades;
using CasoPractico1.AccesoADatos.Especialidades.EliminarEspecialidades;

namespace CasoPractico1.LogicaDeNegocio.Especialidades.EliminarEspecialidades
{
	public class EliminarEspecialidadesLN : IEliminarEspecialidadesLN
	{
		private IEliminarEspecialidadesAD _eliminar;

		public EliminarEspecialidadesLN()
		{
			_eliminar = new EliminarEspecialidadesAD();
		}

		public int Eliminar(int id)
		{
			return _eliminar.Eliminar(id);
		}
	}
}