using System.Linq;
using CasoPractico1.Abstracciones.AccesoADatos.Clinicas.ObtenerClinicasPorId;
using CasoPractico1.Abstracciones.ModelosParaUI;
using Inventario.AccesoADatos;

namespace CasoPractico1.AccesoADatos.Clinicas.ObtenerClinicasPorId
{
	public class ObtenerClinicasPorIdAD : IObtenerClinicasPorIdAD
	{
		private Contexto _contexto;

		public ObtenerClinicasPorIdAD()
		{
			_contexto = new Contexto();
		}

		public ClinicasDTO Obtener(int id)
		{
			ClinicasDTO clinica = (from c in _contexto.Clinicas
								   where c.Id == id
								   select new ClinicasDTO
								   {
									   Id = c.Id,
									   Nombre = c.Nombre,
									   Direccion = c.Direccion
								   }).FirstOrDefault();
			return clinica;
		}
	}
}