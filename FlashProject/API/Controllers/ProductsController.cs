using Application.Handlers;
using Application.Interfaces;
using AutoMapper;
using Domain.Constants;
using Domain.Entities;
using Application;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Data;
using Infrastructure.Specifications.ProductSpec;
using Application.DTOs.Product;
using Application.Interfaces.IValidators;

namespace API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IUnitOfWork _uof;
        private readonly IMapper _mapper;
        private readonly INumbersValidator _numbersValidator;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(IUnitOfWork uof,
            IMapper mapper,
            INumbersValidator numbersValidator,
            ILogger<ProductsController> logger)
        {
            _uof = uof;
            _mapper = mapper;
            _numbersValidator = numbersValidator;
            _logger = logger;
        }

        #region Get
        [HttpGet]
        public async Task<ActionResult<Pagination<ReadProductDto>>> GetAllProductsAsync(int pagesize = 6, int pageindex = 1, bool isPagingEnabled = true)
        {
            if (pagesize <= 0 || pageindex <= 0)
            {
                return BadRequest(new ApiResponse(400, AppMessages.INAVILD_PAGING));
            }
            var spec = new ProductSpec(pagesize, pageindex, isPagingEnabled);
            var totalProducts = await _uof.GetRepository<Product>().CountAsync(spec);
            var products = await _uof.GetRepository<Product>().FindAllSpec(spec);
            var mappedProducts = _mapper.Map<IReadOnlyList<ReadProductDto>>(products);
            if (mappedProducts == null && totalProducts == 0)
            {
                return NotFound(new ApiResponse(404, AppMessages.NULL_DATA));
            }
            var paginationData = new Pagination<ReadProductDto>(spec.Skip, spec.Take, totalProducts, mappedProducts);
            return Ok(paginationData);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetProductByIdAsync(string id)
        {
            if (await _uof.GetRepository<Product>().Exists(int.Parse(id)))
            {
                var product = await _uof.GetRepository<Product>().GetByIdAsync(int.Parse(id));

                return Ok(_mapper.Map<Product, ReadProductDto>(product));
            }
            return NotFound(new ApiResponse(404, AppMessages.INVALID_ID));
        }
        #endregion

        #region Post
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult> InsertProductAsync([FromForm] CreateProductDto createProductDto)
        {
            if (!_numbersValidator.IsValidDecimal(createProductDto.Price))
                return BadRequest(new ApiResponse(404, AppMessages.INVALID_PRICE));

            // Convert the image to a byte array
            byte[] imageData = null;
            if (createProductDto.Image != null && createProductDto.Image.Length > 0)
            {
                using (var ms = new MemoryStream())
                {
                    await createProductDto.Image.CopyToAsync(ms);
                    imageData = ms.ToArray();
                }
            }

            var product = _mapper.Map<CreateProductDto, Product>(createProductDto);
            product.ImageData = imageData; 

            _uof.GetRepository<Product>().InsertAsync(product);
            await _uof.Commit();

            return Ok(new ApiResponse(201, AppMessages.INSERTED));
        }
        #endregion

        #region Put
        [Authorize(Roles = "Admin")]
        [HttpPut]
        public async Task<ActionResult> UpdateProductAsync([FromForm] UpdateProductDto updateProductDto)
        {
            var product = await _uof.GetRepository<Product>().GetByIdAsync(updateProductDto.Id);
            if (product == null)
                return NotFound(new ApiResponse(404, AppMessages.INVALID_ID));

            if (!_numbersValidator.IsValidDecimal(updateProductDto.Price))
                return BadRequest(new ApiResponse(404, AppMessages.INVALID_PRICE));

            // Update the product fields
            _mapper.Map(updateProductDto, product);

            // If a new image is uploaded, update the image data
            if (updateProductDto.Image != null && updateProductDto.Image.Length > 0)
            {
                using (var ms = new MemoryStream())
                {
                    await updateProductDto.Image.CopyToAsync(ms);
                    product.ImageData = ms.ToArray(); // Update the image data
                }
            }

            _uof.GetRepository<Product>().UpdateAsync(product);
            await _uof.Commit();

            return Ok(AppMessages.UPDATED);
        }
        #endregion

        #region Delete
        [Authorize(Roles = "Admin")]
        [HttpDelete]
        public async Task<ActionResult> DeleteProductAsync(int id)
        {
            var productSpec = new ProductSpec(id);
            var product = _uof.GetRepository<Product>().FindSpec(productSpec).Result;
            if (product == null)
                return NotFound(new ApiResponse(404, AppMessages.INVALID_ID));
            _uof.GetRepository<Product>().DeleteAsync(product);
            await _uof.Commit();
            return Ok(new ApiResponse(201, AppMessages.DELETED));
        }
        #endregion

    }
}
