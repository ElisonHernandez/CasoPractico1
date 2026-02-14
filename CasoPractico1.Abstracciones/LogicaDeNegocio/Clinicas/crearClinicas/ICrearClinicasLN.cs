using System.Threading.Tasks;
using CasoPractico1.Abstracciones.ModelosParaUI;

namespace CasoPractico1.Abstracciones.LogicaNegocio.Clinicas.CrearClinicas
{
	public interface ICrearClinicasLN
	{
		Task<int> Guardar(ClinicasDTO laClinica);
	}
}