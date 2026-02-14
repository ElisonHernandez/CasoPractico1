using System;
using System.Collections.Generic;
using CasoPractico1.AccesoADatos.Modelos;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventario.AccesoADatos
{
    public class Contexto : DbContext
    {
        public Contexto() : base("name=Contexto")
        {

        }

        public DbSet<ServiciosAD> Servicios { get; set; }
        public DbSet<CitasAD> Citas { get; set; }
		public DbSet<EspecialidadesAD> Especialidades { get; set; }
		public DbSet<ClinicasAD> Clinicas { get; set; }
	}
}
