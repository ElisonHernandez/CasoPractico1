using System.Data.Entity;
using System.Linq;
using CasoPractico1.Abstracciones.AccesoADatos.Especialidades.ActualizarEspecialidades;
using CasoPractico1.Abstracciones.ModelosParaUI;
using CasoPractico1.AccesoADatos.Modelos;
using Inventario.AccesoADatos;

namespace CasoPractico1.AccesoADatos.Especialidades.ActualizarEspecialidades
{
	public class ActualizarEspecialidadesAD : IActualizarEspecialidadesAD
	{
		private Contexto _contexto;

		public ActualizarEspecialidadesAD()
		{
			_contexto = new Contexto();
		}

		public int Actualizar(EspecialidadesDTO laEspecialidad)
		{
			EspecialidadesAD especialidadExistente = _contexto.Especialidades
				.Where(e => e.Id == laEspecialidad.Id)
				.FirstOrDefault();

			if (especialidadExistente != null)
			{
				especialidadExistente.Nombre = laEspecialidad.Nombre;
				_contexto.Entry(especialidadExistente).State = EntityState.Modified;
				int resultado = _contexto.SaveChanges();
				return resultado;
			}
			return 0;
		}
	}
}