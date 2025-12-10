using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using EVA.Application.DTOClasses;
using EVA.Application.ManagerInterfaces;
using EVA.WebApi.RequestModels.Products;
using EVA.WebApi.ResponseModels.Products;

namespace EVA.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductManager _productManager;
        private readonly IMapper _mapper;

        public ProductController(IProductManager productManager, IMapper mapper)
        {
            _productManager = productManager;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            List<ProductDto> values = await _productManager.GetAllAsync();
            return Ok(_mapper.Map<List<ProductResponseModel>>(values));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            ProductDto value = await _productManager.GetByIdAsync(id);
            return Ok(_mapper.Map<ProductResponseModel>(value));
        }

        [HttpGet("actives")]
        public IActionResult GetActives()
        {
            List<ProductDto> values = _productManager.GetActives();
            return Ok(_mapper.Map<List<ProductResponseModel>>(values));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProductRequestModel model)
        {
            ProductDto product = _mapper.Map<ProductDto>(model);
            await _productManager.CreateAsync(product);
            return Ok("Ürün başarıyla eklendi");
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateProductRequestModel model)
        {
            ProductDto product = _mapper.Map<ProductDto>(model);
            await _productManager.UpdateAsync(product);
            return Ok("Ürün başarıyla güncellendi");
        }

        [HttpDelete("soft/{id}")]
        public async Task<IActionResult> SoftDelete(int id)
        {
            string result = await _productManager.SoftDeleteAsync(id);
            return Ok(result);
        }

        [HttpDelete("hard/{id}")]
        public async Task<IActionResult> HardDelete(int id)
        {
            string result = await _productManager.HardDeleteAsync(id);
            return Ok(result);
        }
    }
}

