using backend.Core.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Core.Interfaces
{
    public interface IRepository<T> where T : BaseEntity
    {
        // Devuelve IQueryable para aplicar filtros, joins y operaciones async
        IQueryable<T> GetAll();

        // Devuelve IEnumerable para recorrer todos los elementos en memoria
        IQueryable<T> GetAllEnumerable();

        // Obtener un registro por Id de forma async
        Task<T> GetById(int id);

        // Agregar un registro
        Task Add(T entity);

        // Actualizar un registro
        void Update(T entity);

        // Borrado lógico (marca Erased = true)
        Task Delete(int id);

        // Borrado físico
        Task Eliminar(int id);


        void DeleteRange(IEnumerable<T> entities);
        // Nuevo método para eliminar varios
      
    }
}
