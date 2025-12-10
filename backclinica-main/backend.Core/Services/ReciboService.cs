using backend.Core.CustomEntities;
using backend.Core.Entities;
using backend.Core.Interfaces;
using backend.Core.QueryFilters;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.Core.Services
{
    public class ReciboService : IReciboService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly PaginationOptions _paginationOptions;
        public ReciboService(IUnitOfWork unitOfWork, IOptions<PaginationOptions> options)
        {
            _unitOfWork = unitOfWork;
            this._paginationOptions = options.Value;
        }
        public async Task Add(Recibo recibo)
        {



            await _unitOfWork.ReciboRepository.Add(recibo);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<bool> Delete(int id)
        {
            await _unitOfWork.ReciboRepository.Delete(id);
            _unitOfWork.SaveChanges();
            return true;
        }

        public async Task<Recibo> Get(int id)
        {
            return await _unitOfWork.ReciboRepository.GetById(id);
        }

        public PagedList<Recibo> Gets(PostQueryFilter filters)
        {
            filters.PageNumber = filters.PageNumber == 0 ? _paginationOptions.DefaultPageNumber : filters.PageNumber;
            filters.PageSize = filters.PageSize == 0 ? _paginationOptions.DefaultPageSize : filters.PageSize;

            var objs = _unitOfWork.ReciboRepository.GetAll().ToList();

            if (filters.filter != null)
            {
                objs = objs.Where(x => x.Cliente.ToLower().Contains(filters.filter.ToLower())
                || x.Descripcion.ToLower().Contains(filters.filter.ToLower())).ToList();
            }

            var pageobjs = PagedList<Recibo>.Create(objs, filters.PageNumber, filters.PageSize);

            return pageobjs;
        }

        public PagedList<Recibo> GetsAllDepenSales(PostQueryFilter filters, int idVenta)
        {
            filters.PageNumber = filters.PageNumber == 0 ? _paginationOptions.DefaultPageNumber : filters.PageNumber;
            filters.PageSize = filters.PageSize == 0 ? _paginationOptions.DefaultPageSize : filters.PageSize;

            var objs = _unitOfWork.ReciboRepository.GetAllDepenSales(idVenta).ToList();

            if (filters.filter != null)
            {
                objs = objs.Where(x => x.Cliente.ToLower().Contains(filters.filter.ToLower())
                || x.Descripcion.ToLower().Contains(filters.filter.ToLower())).ToList();
            }

            var pageobjs = PagedList<Recibo>.Create(objs, filters.PageNumber, filters.PageSize);

            return pageobjs;
        }

        public bool Update(Recibo recibo)
        {
            _unitOfWork.ReciboRepository.Update(recibo);
            _unitOfWork.SaveChanges();
            return true;
        }
    }
}
