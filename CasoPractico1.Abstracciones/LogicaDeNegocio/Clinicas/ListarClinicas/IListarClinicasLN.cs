using System.Collections.Generic;
using CasoPractico1.Abstracciones.ModelosParaUI;

namespace CasoPractico1.Abstracciones.LogicaNegocio.Clinicas.ListarClinicas
{
	public interface IListarClinicasLN
	{
		List<ClinicasDTO> Obtener();
	}
}