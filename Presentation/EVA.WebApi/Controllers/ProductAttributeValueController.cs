using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using EVA.Application.DTOClasses;
using EVA.Application.ManagerInterfaces;
using EVA.WebApi.RequestModels.Attributes;
using EVA.WebApi.ResponseModels.Attributes;

namespace EVA.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductAttributeValueController : ControllerBase
    {
        private readonly IProductAttributeValueManager _productAttributeValueManager;
        private readonly IMapper _mapper;

        public ProductAttributeValueController(IProductAttributeValueManager productAttributeValueManager, IMapper mapper)
        {
            _productAttributeValueManager = productAttributeValueManager;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            List<ProductAttributeValueDto> values = await _productAttributeValueManager.GetAllAsync();
            return Ok(_mapper.Map<List<ProductAttributeValueResponseModel>>(values));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            ProductAttributeValueDto value = await _productAttributeValueManager.GetByIdAsync(id);
            return Ok(_mapper.Map<ProductAttributeValueResponseModel>(value));
        }

        [HttpGet("product/{productId}")]
        public async Task<IActionResult> GetByProductId(int productId)
        {
            List<ProductAttributeValueDto> values = await _productAttributeValueManager.GetByProductIdAsync(productId);
            return Ok(_mapper.Map<List<ProductAttributeValueResponseModel>>(values));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProductAttributeValueRequestModel model)
        {
            ProductAttributeValueDto productAttributeValue = _mapper.Map<ProductAttributeValueDto>(model);
            await _productAttributeValueManager.CreateAsync(productAttributeValue);
            return Ok("Ürün özellik değeri başarıyla eklendi");
        }

        [HttpDelete("soft/{id}")]
        public async Task<IActionResult> SoftDelete(int id)
        {
            string result = await _productAttributeValueManager.SoftDeleteAsync(id);
            return Ok(result);
        }

        [HttpDelete("hard/{id}")]
        public async Task<IActionResult> HardDelete(int id)
        {
            string result = await _productAttributeValueManager.HardDeleteAsync(id);
            return Ok(result);
        }
    }
}

