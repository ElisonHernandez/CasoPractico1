using System.Collections.Generic;
using System.Linq;
using CasoPractico1.Abstracciones.AccesoADatos.Especialidades.ListarEspecialidades;
using CasoPractico1.Abstracciones.ModelosParaUI;
using Inventario.AccesoADatos;

namespace CasoPractico1.AccesoADatos.Especialidades.ListarEspecialidades
{
	public class ListarEspecialidadesAD : IListarEspecialidadesAD
	{
		private Contexto _contexto;

		public ListarEspecialidadesAD()
		{
			_contexto = new Contexto();
		}

		public List<EspecialidadesDTO> Obtener()
		{
			List<EspecialidadesDTO> lista = (from e in _contexto.Especialidades
											 select new EspecialidadesDTO
											 {
												 Id = e.Id,
											 Nombre = e.Nombre,
												
											 }).ToList();
			return lista;
		}
	}
}