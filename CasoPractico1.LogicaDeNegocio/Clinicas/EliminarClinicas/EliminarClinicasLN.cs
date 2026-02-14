using CasoPractico1.Abstracciones.AccesoADatos.Clinicas.EliminarClinicas;
using CasoPractico1.Abstracciones.LogicaNegocio.Clinicas.EliminarClinicas;
using CasoPractico1.AccesoADatos.Clinicas.EliminarClinicas;

namespace CasoPractico1.LogicaNegocio.Clinicas.EliminarClinicas
{
	public class EliminarClinicasLN : IEliminarClinicasLN
	{
		private IEliminarClinicasAD _eliminar;

		public EliminarClinicasLN()
		{
			_eliminar = new EliminarClinicasAD();
		}

		public int Eliminar(int id)
		{
			return _eliminar.Eliminar(id);
		}
	}
}