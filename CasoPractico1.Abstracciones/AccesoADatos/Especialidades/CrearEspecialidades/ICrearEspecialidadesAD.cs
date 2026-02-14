using System.Threading.Tasks;
using CasoPractico1.Abstracciones.ModelosParaUI;

namespace CasoPractico1.Abstracciones.AccesoADatos.Especialidades.CrearEspecialidades
{
	public interface ICrearEspecialidadesAD
	{
		Task<int> Guardar(EspecialidadesDTO laEspecialidad);
	}
}