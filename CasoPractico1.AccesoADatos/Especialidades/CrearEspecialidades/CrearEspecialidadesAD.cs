using System.Data.Entity;
using System.Threading.Tasks;
using CasoPractico1.Abstracciones.AccesoADatos.Especialidades.CrearEspecialidades;
using CasoPractico1.Abstracciones.ModelosParaUI;
using CasoPractico1.AccesoADatos.Modelos;
using Inventario.AccesoADatos;

namespace CasoPractico1.AccesoADatos.Especialidades.CrearEspecialidades
{
	public class CrearEspecialidadesAD : ICrearEspecialidadesAD
	{
		private Contexto _contexto;

		public CrearEspecialidadesAD()
		{
			_contexto = new Contexto();
		}

		public async Task<int> Guardar(EspecialidadesDTO laEspecialidad)
		{
			EspecialidadesAD especialidadAGuardar = new EspecialidadesAD
			{
				Nombre = laEspecialidad.Nombre
			};

			_contexto.Especialidades.Add(especialidadAGuardar);
			_contexto.Entry(especialidadAGuardar).State = EntityState.Added;
			int resultado = await _contexto.SaveChangesAsync();
			return resultado;
		}
	}
}