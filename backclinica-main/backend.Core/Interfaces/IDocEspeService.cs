using backend.Core.CustomEntities;
using backend.Core.Entities;
using backend.Core.QueryFilters;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace backend.Core.Interfaces
{
    public interface IDocEspeService
    {
        IEnumerable<DocEspe> GetByEspecialidad(int idEspecialidad);
        IEnumerable<DocEspe> GetByDoctor(int idDoctor);
        Task<bool> EliminarPorDoctor(int idDoctor);

        Task Asignar(List<DocEspe> lista);
        PagedList<DocEspe> Gets(PostQueryFilter filters);
        Task<DocEspe> Get(int id);
        Task Add(DocEspe obj);
        bool Update(DocEspe obj);
        Task<bool> Delete(int id);
    }
}
