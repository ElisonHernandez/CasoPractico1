using CasoPractico1.Abstracciones.ModelosParaUI;

namespace CasoPractico1.Abstracciones.LogicaNegocio.Especialidades.ObtenerEspecialidadesPorId
{
	public interface IObtenerEspecialidadesPorIdLN
	{
		EspecialidadesDTO Obtener(int id);
	}
}