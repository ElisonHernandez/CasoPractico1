using System.Collections.Generic;
using CasoPractico1.Abstracciones.ModelosParaUI;

namespace CasoPractico1.Abstracciones.AccesoADatos.Citas.ObtenerCitasPorIdentificacion
{
	public interface IObtenerCitasPorIdentificacionAD
	{
		List<BuscarCitaDTO> Obtener(string identificacion);
	}
}