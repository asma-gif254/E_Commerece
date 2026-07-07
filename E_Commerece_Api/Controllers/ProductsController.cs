using E_Commerece_Application.Common;
using E_Commerece_Application.Contracts;
using E_Commerece_Application.DTOS;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerece_Api.Controllers
{
   
    public class ProductsController : ApiBaseController
    {
        private readonly IProductService productService;

        public ProductsController(IProductService _productService)
        {
            productService = _productService;
        }
        // GetallProduct
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<ProductDto>>> GetAllProducts(CancellationToken ct)
        {
            var result = await productService.GetProductsbyAsyncid(ct);
            return ToActionResult(result);
        }
        // getproductbyid
        [HttpGet("{id:int}")]
        public async Task<ActionResult<IReadOnlyList<ProductDto>>> GetProduct(int id,CancellationToken ct)
        {
            var result = await productService.GetProductsByIdAsync(id,ct);
            return Ok(result);
        }
        // get all brand
        [HttpGet("brands")]
        public async Task<ActionResult<IReadOnlyList<BrandDto>>> Brands( CancellationToken ct)
        {
            var result = await productService.GetAllBrandsAsync( ct);
            return ToActionResult(result);
        }

        // get all type
        [HttpGet("types")]
        public async Task<ActionResult<IReadOnlyList<TypeDto>>> GetAllTypes( CancellationToken ct)
        {
            var result = await productService.GetAllTypesAsync( ct);
            return ToActionResult(result);
        }

    }
}
