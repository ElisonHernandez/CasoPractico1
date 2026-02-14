using System.Linq;
using CasoPractico1.Abstracciones.AccesoADatos.Especialidades.ObtenerEspecialidadesPorId;
using CasoPractico1.Abstracciones.ModelosParaUI;
using Inventario.AccesoADatos;

namespace CasoPractico1.AccesoADatos.Especialidades.ObtenerEspecialidadesPorId
{
	public class ObtenerEspecialidadesPorIdAD : IObtenerEspecialidadesPorIdAD
	{
		private Contexto _contexto;

		public ObtenerEspecialidadesPorIdAD()
		{
			_contexto = new Contexto();
		}

		public EspecialidadesDTO Obtener(int id)
		{
			EspecialidadesDTO especialidad = (from e in _contexto.Especialidades
											  where e.Id == id
											  select new EspecialidadesDTO
											  {
												  Id = e.Id,
												  Nombre = e.Nombre
											  }).FirstOrDefault();
			return especialidad;
		}
	}
}