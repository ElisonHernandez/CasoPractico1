using CasoPractico1.Abstracciones.AccesoADatos.Clinicas.ActualizarClinicas;
using CasoPractico1.Abstracciones.LogicaNegocio.Clinicas.ActualizarClinicas;
using CasoPractico1.Abstracciones.ModelosParaUI;
using CasoPractico1.AccesoADatos.Clinicas.ActualizarClinicas;

namespace CasoPractico1.LogicaNegocio.Clinicas.ActualizarClinicas
{
	public class ActualizarClinicasLN : IActualizarClinicasLN
	{
		private IActualizarClinicasAD _actualizar;

		public ActualizarClinicasLN()
		{
			_actualizar = new ActualizarClinicasAD();
		}

		public int Actualizar(ClinicasDTO laClinica)
		{
			return _actualizar.Actualizar(laClinica);
		}
	}
}