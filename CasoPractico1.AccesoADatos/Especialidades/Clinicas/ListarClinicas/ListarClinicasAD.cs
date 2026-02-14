using System.Collections.Generic;
using System.Linq;
using CasoPractico1.Abstracciones.AccesoADatos.Clinicas.ListarClinicas;
using CasoPractico1.Abstracciones.ModelosParaUI;
using Inventario.AccesoADatos;

namespace CasoPractico1.AccesoADatos.Clinicas.ListarClinicas
{
	public class ListarClinicasAD : IListarClinicasAD
	{
		private Contexto _contexto;

		public ListarClinicasAD()
		{
			_contexto = new Contexto();
		}

		public List<ClinicasDTO> Obtener()
		{
			List<ClinicasDTO> lista = (from c in _contexto.Clinicas
									   select new ClinicasDTO
									   {
										   Id = c.Id,
										   Nombre = c.Nombre,
										   Direccion = c.Direccion
									   }).ToList();
			return lista;
		}
	}
}