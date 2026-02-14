using System.Collections.Generic;
using System.Linq;
using CasoPractico1.Abstracciones.AccesoADatos.Citas.ObtenerCitasPorIdentificacion;
using CasoPractico1.Abstracciones.ModelosParaUI;
using Inventario.AccesoADatos;

namespace CasoPractico1.AccesoADatos.Citas.ObtenerCitasPorIdentificacion
{
	public class ObtenerCitasPorIdentificacionAD : IObtenerCitasPorIdentificacionAD
	{
		private Contexto _elContexto;

		public ObtenerCitasPorIdentificacionAD()
		{
			_elContexto = new Contexto();
		}

		public List<BuscarCitaDTO> Obtener(string identificacion)
		{
			List<BuscarCitaDTO> laListaARetornar = (from citas in _elContexto.Citas
													join servicio in _elContexto.Servicios
													on citas.IdServicio equals servicio.Id
													where citas.Identificacion == identificacion
													select new BuscarCitaDTO
													{
														IdCita = citas.Id,
														NombreDeLaPersona = citas.NombreDeLaPersona,
														Telefono = citas.Telefono,
														Correo = citas.Correo,
														Identificacion = citas.Identificacion,
														FechaNacimiento = citas.FechaNacimiento,
														Direccion = citas.Direccion,
														Nombre = servicio.Nombre,
														Especialidad = servicio.Especialidad,
														Especialista = servicio.Especialista,
														Clinica = servicio.Clinica,
														MontoTotal = citas.MontoTotal,
														FechaDeLaCita = citas.FechaDeLaCita,
														FechaDeRegistroCita = citas.FechaDeRegistro,
														IdServicio = servicio.Id
													}).ToList();
			return laListaARetornar;
		}
	}
}