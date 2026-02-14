using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CasoPractico1.AccesoADatos.Modelos
{
	[Table("Especialidades")]
	public class EspecialidadesAD
	{
		[Column("Id")]
		public int Id { get; set; }

		[Required]
		[MaxLength(100)]
		[Column("Nombre")]
		public string Nombre { get; set; }
	}
}