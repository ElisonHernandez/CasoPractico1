using System.Collections.Generic;
using CasoPractico1.Abstracciones.ModelosParaUI;

namespace CasoPractico1.LogicaDeNegocio.Citas.ObtenerCitasPorIdentificacion
{
	public interface IObtenerCitasPorIdentificacionLN
	{
		List<BuscarCitaDTO> Obtener(string identificacion);
	}
}