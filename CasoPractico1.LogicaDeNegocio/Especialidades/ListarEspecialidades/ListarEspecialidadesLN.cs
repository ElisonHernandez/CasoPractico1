using System.Collections.Generic;
using CasoPractico1.Abstracciones.AccesoADatos.Especialidades.ListarEspecialidades;
using CasoPractico1.Abstracciones.ModelosParaUI;
using CasoPractico1.AccesoADatos.Especialidades.ListarEspecialidades;

namespace CasoPractico1.LogicaDeNegocio.Especialidades.ListarEspecialidades
{
	public class ListarEspecialidadesLN : IListarEspecialidadesLN
	{
		private IListarEspecialidadesAD _listar;

		public ListarEspecialidadesLN()
		{
			_listar = new ListarEspecialidadesAD();
		}

		public List<EspecialidadesDTO> Obtener()
		{
			return _listar.Obtener();
		}
	}
}