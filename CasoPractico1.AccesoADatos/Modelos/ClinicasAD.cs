using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CasoPractico1.AccesoADatos.Modelos
{
	[Table("Clinicas")]
	public class ClinicasAD
	{
		[Column("Id")]
		public int Id { get; set; }

		[Required]
		[MaxLength(100)]
		[Column("Nombre")]
		public string Nombre { get; set; }

		[MaxLength(200)]
		[Column("Direccion")]
		public string Direccion { get; set; }
	}
}