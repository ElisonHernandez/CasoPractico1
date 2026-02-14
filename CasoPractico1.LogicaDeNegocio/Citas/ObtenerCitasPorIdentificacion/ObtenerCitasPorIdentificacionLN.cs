using System.Collections.Generic;
using CasoPractico1.Abstracciones.AccesoADatos.Citas.ObtenerCitasPorIdentificacion;
using CasoPractico1.Abstracciones.ModelosParaUI;
using CasoPractico1.AccesoADatos.Citas.ObtenerCitasPorIdentificacion;

namespace CasoPractico1.LogicaDeNegocio.Citas.ObtenerCitasPorIdentificacion
{
	public class ObtenerCitasPorIdentificacionLN : IObtenerCitasPorIdentificacionLN
	{
		private IObtenerCitasPorIdentificacionAD _obtenerCitasPorIdentificacion;

		public ObtenerCitasPorIdentificacionLN()
		{
			_obtenerCitasPorIdentificacion = new ObtenerCitasPorIdentificacionAD();
		}

		public List<BuscarCitaDTO> Obtener(string identificacion)
		{
			return _obtenerCitasPorIdentificacion.Obtener(identificacion);
		}
	}
}