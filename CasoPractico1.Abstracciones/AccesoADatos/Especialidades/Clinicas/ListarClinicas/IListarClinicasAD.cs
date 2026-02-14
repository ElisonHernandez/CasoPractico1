using System.Collections.Generic;
using CasoPractico1.Abstracciones.ModelosParaUI;

namespace CasoPractico1.Abstracciones.AccesoADatos.Clinicas.ListarClinicas
{
	public interface IListarClinicasAD
	{
		List<ClinicasDTO> Obtener();
	}
}