using System.Data.Entity;
using System.Linq;
using CasoPractico1.Abstracciones.AccesoADatos.Clinicas.EliminarClinicas;
using CasoPractico1.AccesoADatos.Modelos;
using Inventario.AccesoADatos;

namespace CasoPractico1.AccesoADatos.Clinicas.EliminarClinicas
{
	public class EliminarClinicasAD : IEliminarClinicasAD
	{
		private Contexto _contexto;

		public EliminarClinicasAD()
		{
			_contexto = new Contexto();
		}

		public int Eliminar(int id)
		{
			ClinicasAD clinica = _contexto.Clinicas
				.Where(c => c.Id == id)
				.FirstOrDefault();

			if (clinica != null)
			{
				_contexto.Clinicas.Remove(clinica);
				_contexto.Entry(clinica).State = EntityState.Deleted;
				int resultado = _contexto.SaveChanges();
				return resultado;
			}
			return 0;
		}
	}
}