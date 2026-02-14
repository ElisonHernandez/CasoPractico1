using System.Collections.Generic;
using CasoPractico1.Abstracciones.ModelosParaUI;

namespace CasoPractico1.Abstracciones.AccesoADatos.Especialidades.ListarEspecialidades
{
	public interface IListarEspecialidadesAD
	{
		List<EspecialidadesDTO> Obtener();
	}
}