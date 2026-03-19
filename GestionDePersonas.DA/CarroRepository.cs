
using Microsoft.EntityFrameworkCore;
using GestionDePersonas.Model;
using GestionDePersonas.DA;
using GestionDePersonas.BL;

namespace GestionDePersonas.DA
{
    public class CarroRepository : ICarroRepository
    {
        private readonly DBContexto _context;

        public CarroRepository(DBContexto context)
        {
            _context = context;
        }

        public async Task<Carro?> ObtenerPorIdAsync(int id)
        {
            return await _context.Carros.FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Carro>> ObtenerAsync()
        {
            return await _context.Carros.ToListAsync();
        }

        public async Task AgregarAsync(Carro carro)
        {
            await _context.Carros.AddAsync(carro);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Carro carro)
        {
            _context.Carros.Update(carro);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(int id)
        {
            var carro = await ObtenerPorIdAsync(id);
            if (carro != null)
            {
                _context.Carros.Remove(carro);
                await _context.SaveChangesAsync();
            }
        }

        public async Task ActivarAsync(int id)
        {
            var carro = await ObtenerPorIdAsync(id);
            if (carro != null)
            {
                carro.Estado = Estado.Activo;
                _context.Carros.Update(carro);
                await _context.SaveChangesAsync();
            }
        }

        public async Task DesActivarAsync(int id)
        {
            var carro = await ObtenerPorIdAsync(id);
            if (carro != null)
            {
                carro.Estado = Estado.InActivo;
                _context.Carros.Update(carro);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Carro>> ObtenerActivosAsync()
        {
            return await _context.Carros.Where(p => p.Estado == Estado.Activo).ToListAsync();
        }

        public async Task<IEnumerable<Carro>> ObtenerInActivosAsync()
        {
            return await _context.Carros.Where(p => p.Estado == Estado.InActivo).ToListAsync();
        }

      
    }
}