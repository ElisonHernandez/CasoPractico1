using CasoPractico1.Abstracciones.ModelosParaUI;

namespace CasoPractico1.Abstracciones.AccesoADatos.Clinicas.ObtenerClinicasPorId
{
	public interface IObtenerClinicasPorIdAD
	{
		ClinicasDTO Obtener(int id);
	}
}