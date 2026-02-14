using System.Data.Entity;
using System.Linq;
using CasoPractico1.Abstracciones.AccesoADatos.Clinicas.ActualizarClinicas;
using CasoPractico1.Abstracciones.ModelosParaUI;
using CasoPractico1.AccesoADatos.Modelos;
using Inventario.AccesoADatos;

namespace CasoPractico1.AccesoADatos.Clinicas.ActualizarClinicas
{
	public class ActualizarClinicasAD : IActualizarClinicasAD
	{
		private Contexto _contexto;

		public ActualizarClinicasAD()
		{
			_contexto = new Contexto();
		}

		public int Actualizar(ClinicasDTO laClinica)
		{
			ClinicasAD clinicaExistente = _contexto.Clinicas
				.Where(c => c.Id == laClinica.Id)
				.FirstOrDefault();

			if (clinicaExistente != null)
			{
				clinicaExistente.Nombre = laClinica.Nombre;
				clinicaExistente.Direccion = laClinica.Direccion;
				_contexto.Entry(clinicaExistente).State = EntityState.Modified;
				int resultado = _contexto.SaveChanges();
				return resultado;
			}
			return 0;
		}
	}
}