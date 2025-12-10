using backend.Core.Entities;
using backend.Core.Interfaces;
using backend.Infraestructure.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.Infraestructure.Repositories
{
    public class CategoriaRepository : BaseRepository<Categoria>, ICategoriaRepository
    {
        public CategoriaRepository(InversionContext context) : base(context){}

        public async Task<List<Categoria>> GetCategoriasHijasIdPadre(int idPadre)
        {
            return await _entities.Where(x => x.Erased == false && x.Padre== false).ToListAsync();
        }

        public async Task<List<Categoria>> GetCategoriasPadres(bool padre)
        {
            return  await _entities.Where(x => x.Padre == padre && x.Erased == false).ToListAsync();
        }
    }
}
