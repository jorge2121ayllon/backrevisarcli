using backend.Core.Entities;
using backend.Core.Interfaces;
using backend.Infraestructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Infraestructure.Repositories
{
    public class BaseRepository<T> : IRepository<T> where T : BaseEntity
    {
        private readonly InversionContext _context;
        protected readonly DbSet<T> _entities;

        public BaseRepository(InversionContext context)
        {
            _context = context;
            _entities = context.Set<T>();
        }

        // 🔹 Devuelve IQueryable para que se pueda filtrar y usar async en otros métodos
        public IQueryable<T> GetAll()
        {
            return _entities
                .AsNoTracking()
                .Where(x => x.Erased == false)
                .OrderByDescending(x => x.Id);
        }

        // 🔹 Alternativa si necesitas IQueryable explícito
        public IQueryable<T> GetAllEnumerable()
        {
            return _entities
                .AsNoTracking()
                .Where(x => x.Erased == false)
                .OrderByDescending(x => x.Id);
        }

        public async Task<T> GetById(int id)
        {
            return await _entities
                .AsNoTracking()
                .Where(x => x.Erased == false && x.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task Add(T entity)
        {
            entity.Erased = false;
            entity.Date = DateTime.Now;
            await _entities.AddAsync(entity);
        }

        public void Update(T entity)
        {
            _entities.Update(entity);
        }

        public async Task Delete(int id)
        {
            var entity = await GetById(id);
            if (entity == null) return;

            entity.Erased = true;
            _entities.Update(entity);
        }

        public async Task Eliminar(int id)
        {
            var entity = await GetById(id);
            if (entity == null) return;

            _entities.Remove(entity);
        }


        public void DeleteRange(IEnumerable<T> entities)
        {
            if (entities == null || !entities.Any()) return;
            _entities.RemoveRange(entities);
        }

    }
}
