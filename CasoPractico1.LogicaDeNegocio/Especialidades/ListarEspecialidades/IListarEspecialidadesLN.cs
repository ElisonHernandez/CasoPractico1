using System.Collections.Generic;
using CasoPractico1.Abstracciones.ModelosParaUI;

namespace CasoPractico1.LogicaDeNegocio.Especialidades.ListarEspecialidades
{
	public interface IListarEspecialidadesLN
	{
		List<EspecialidadesDTO> Obtener();
	}
}