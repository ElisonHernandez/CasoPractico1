using System.Data.Entity;
using System.Linq;
using CasoPractico1.Abstracciones.AccesoADatos.Especialidades.EliminarEspecialidades;
using CasoPractico1.AccesoADatos.Modelos;
using Inventario.AccesoADatos;

namespace CasoPractico1.AccesoADatos.Especialidades.EliminarEspecialidades
{
	public class EliminarEspecialidadesAD : IEliminarEspecialidadesAD
	{
		private Contexto _contexto;

		public EliminarEspecialidadesAD()
		{
			_contexto = new Contexto();
		}

		public int Eliminar(int id)
		{
			EspecialidadesAD especialidad = _contexto.Especialidades
				.Where(e => e.Id == id)
				.FirstOrDefault();

			if (especialidad != null)
			{
				_contexto.Especialidades.Remove(especialidad);
				_contexto.Entry(especialidad).State = EntityState.Deleted;
				int resultado = _contexto.SaveChanges();
				return resultado;
			}
			return 0;
		}
	}
}