using Microsoft.EntityFrameworkCore;

namespace GestionDePersonas.DA
{
    public class DBContexto: DbContext
    {
        public DBContexto(DbContextOptions<DBContexto> options) : base(options)
        {
        }

        public DbSet<Model.Vehiculo> Vehiculos { get; set; }

        public DbSet<Model.Carro> Carros { get; set; }


    }

}
