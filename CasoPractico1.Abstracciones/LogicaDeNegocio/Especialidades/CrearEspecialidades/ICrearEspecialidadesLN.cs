using System.Threading.Tasks;
using CasoPractico1.Abstracciones.ModelosParaUI;

namespace CasoPractico1.Abstracciones.LogicaNegocio.Especialidades.CrearEspecialidades
{
	public interface ICrearEspecialidadesLN
	{
		Task<int> Guardar(EspecialidadesDTO laEspecialidad);
	}
}