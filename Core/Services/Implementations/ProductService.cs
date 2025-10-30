using AutoMapper;
using Domain.Contracts;
using Domain.Entities.ProductModule;
using Domain.Exceptions;
using Services.Abstraction.Contracts;
using Services.Specifications;
using Shared;
using Shared.Dtos;
using Shared.Enums;

namespace Services.Implementations
{
    public class ProductService(IUnitOfWork _unitOfWork,IMapper _mapper) : IProductService
    {
        // IUnitOfWork ==> GenericRepo ==> GetAllBrands() ==> IEnumerable <ProductBrand>
        // Mapping [ IEnumerable <ProductBrand> ==> IEnumerable <BrandResultDto> ] [ AutoMapper ] 
        public async Task<IEnumerable<BrandResultDto>> GetAllBrandsAsync()
        {
            
            var brands = await _unitOfWork.GetRepository<ProductBrand,int>().GetAllAsync();
            var brandsResult = _mapper.Map<IEnumerable<BrandResultDto>>(brands);
            return brandsResult;
        }

        public async Task<PaginatedResult<ProductResultDto>> GetAllProductAsync(ProductSpecificationParameters parameters)
        {
            var ProductRepo = _unitOfWork.GetRepository<Product, int>();
            var specifications = new ProductWithBrandAndTypeSpecifications(parameters);
            var products =  await ProductRepo.GetAllAsync(specifications);
            var productsResult = _mapper.Map<IEnumerable<ProductResultDto>>(products);
            var pageSize = productsResult.Count();
            var CountSpecifications = new ProductCountSpecifications(parameters);
            var totalCount = await ProductRepo.CountAsync(CountSpecifications);
            return new PaginatedResult<ProductResultDto>
                (parameters.PageIndex,pageSize, totalCount, productsResult);

        }
        public async Task<IEnumerable<TypeResultDto>> GetAllTypeAsync()
        {
            var types = await _unitOfWork.GetRepository<ProductType, int>().GetAllAsync();
            var typesResult = _mapper.Map<IEnumerable<TypeResultDto>>(types);
            return typesResult;
        }


        public async Task<ProductResultDto> GetProductByIdAsync(int id)
        {
            var specifications = new ProductWithBrandAndTypeSpecifications(id);
            var product =  await _unitOfWork.GetRepository<Product,int>().GetByIdAsync(specifications);
            //var productResult = _mapper.Map<ProductResultDto>(product);
            //return productResult;
            return product is null ? throw new ProductNotFoundException(id) : _mapper.Map<ProductResultDto>(product);
        }

       
    }
}
