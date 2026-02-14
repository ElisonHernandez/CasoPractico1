using System.Data.Entity;
using System.Threading.Tasks;
using CasoPractico1.Abstracciones.AccesoADatos.Clinicas.CrearClinicas;
using CasoPractico1.Abstracciones.ModelosParaUI;
using CasoPractico1.AccesoADatos.Modelos;
using Inventario.AccesoADatos;

namespace CasoPractico1.AccesoADatos.Clinicas.CrearClinicas
{
	public class CrearClinicasAD : ICrearClinicasAD
	{
		private Contexto _contexto;

		public CrearClinicasAD()
		{
			_contexto = new Contexto();
		}

		public async Task<int> Guardar(ClinicasDTO laClinica)
		{
			ClinicasAD clinicaAGuardar = new ClinicasAD
			{
				Nombre = laClinica.Nombre,
				Direccion = laClinica.Direccion
			};

			_contexto.Clinicas.Add(clinicaAGuardar);
			_contexto.Entry(clinicaAGuardar).State = EntityState.Added;
			int resultado = await _contexto.SaveChangesAsync();
			return resultado;
		}
	}
}