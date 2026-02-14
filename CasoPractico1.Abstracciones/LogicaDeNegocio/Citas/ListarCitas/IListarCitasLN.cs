using System.Collections.Generic;
using CasoPractico1.Abstracciones.ModelosParaUI;

namespace CasoPractico1.Abstracciones.LogicaDeNegocio.Citas.ListarCitas
{
	public interface IListarCitasLN
	{
		List<CitasDTO> Obtener(int id);
	}
}