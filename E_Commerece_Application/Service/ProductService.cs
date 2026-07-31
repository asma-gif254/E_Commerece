using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using E_Commerece_Application.Common;
using E_Commerece_Application.Contracts;
using E_Commerece_Application.DTOS;
using E_Commerece_Domain.Contract;
using E_Commerece_Domain.Entities.Products;

namespace E_Commerece_Application.Service
{
    public class ProductService(IUnitOfWork unitOfWork, IMapper maapper) : IProductService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = maapper;

        public async Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken ct = default)
        {
            var brands = await _unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync(ct);
            var data = _mapper.Map<BrandDto>(brands);
            return (Result<IReadOnlyList<BrandDto>>)Result<IReadOnlyList<BrandDto>>.Ok(data);

        }

        public Task<Result<IReadOnlyList<ProductDto>>> GetProductsbyAsyncid(CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync(CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<Result<ProductDto>> GetProductsByIdAsync(CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<Result<ProductDto>> GetProductsByIdAsync(int id, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
    }
}

