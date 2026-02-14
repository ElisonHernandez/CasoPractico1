using System.Threading.Tasks;
using CasoPractico1.Abstracciones.AccesoADatos.Clinicas.CrearClinicas;
using CasoPractico1.Abstracciones.LogicaNegocio.Clinicas.CrearClinicas;
using CasoPractico1.Abstracciones.ModelosParaUI;
using CasoPractico1.AccesoADatos.Clinicas.CrearClinicas;

namespace CasoPractico1.LogicaNegocio.Clinicas.CrearClinicas
{
	public class CrearClinicasLN : ICrearClinicasLN
	{
		private ICrearClinicasAD _crear;

		public CrearClinicasLN()
		{
			_crear = new CrearClinicasAD();
		}

		public async Task<int> Guardar(ClinicasDTO laClinica)
		{
			return await _crear.Guardar(laClinica);
		}
	}
}