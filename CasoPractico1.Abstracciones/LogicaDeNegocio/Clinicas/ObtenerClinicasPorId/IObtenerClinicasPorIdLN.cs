using CasoPractico1.Abstracciones.ModelosParaUI;

namespace CasoPractico1.Abstracciones.LogicaNegocio.Clinicas.ObtenerClinicasPorId
{
	public interface IObtenerClinicasPorIdLN
	{
		ClinicasDTO Obtener(int id);
	}
}