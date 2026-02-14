using System.Collections.Generic;
using CasoPractico1.Abstracciones.AccesoADatos.Clinicas.ListarClinicas;
using CasoPractico1.Abstracciones.LogicaNegocio.Clinicas.ListarClinicas;
using CasoPractico1.Abstracciones.ModelosParaUI;
using CasoPractico1.AccesoADatos.Clinicas.ListarClinicas;

namespace CasoPractico1.LogicaNegocio.Clinicas.ListarClinicas
{
	public class ListarClinicasLN : IListarClinicasLN
	{
		private IListarClinicasAD _listar;

		public ListarClinicasLN()
		{
			_listar = new ListarClinicasAD();
		}

		public List<ClinicasDTO> Obtener()
		{
			return _listar.Obtener();
		}
	}
}