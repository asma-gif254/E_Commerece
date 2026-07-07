using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerece_Application.Common;
using E_Commerece_Application.DTOS;

namespace E_Commerece_Application.Contracts
{
    public interface IProductService
    {
        Task<Result<IReadOnlyList<ProductDto>>> GetProductsbyAsyncid(CancellationToken ct = default);
        
        Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken ct = default);

        Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync(CancellationToken ct = default);
       
        Task<Result<ProductDto>> GetProductsByIdAsync(int id, CancellationToken ct = default);
    }
}
