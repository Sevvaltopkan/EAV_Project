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
    public class AttributeController : ControllerBase
    {
        private readonly IAttributeManager _attributeManager;
        private readonly IMapper _mapper;

        public AttributeController(IAttributeManager attributeManager, IMapper mapper)
        {
            _attributeManager = attributeManager;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            List<AttributeDto> values = await _attributeManager.GetAllAsync();
            return Ok(_mapper.Map<List<AttributeResponseModel>>(values));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            AttributeDto value = await _attributeManager.GetByIdAsync(id);
            return Ok(_mapper.Map<AttributeResponseModel>(value));
        }

        [HttpGet("category/{categoryId}")]
        public async Task<IActionResult> GetByCategoryId(int categoryId)
        {
            List<AttributeDto> values = await _attributeManager.GetByCategoryIdAsync(categoryId);
            return Ok(_mapper.Map<List<AttributeResponseModel>>(values));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateAttributeRequestModel model)
        {
            AttributeDto attribute = _mapper.Map<AttributeDto>(model);
            await _attributeManager.CreateAsync(attribute);
            return Ok("Özellik başarıyla eklendi");
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateAttributeRequestModel model)
        {
            AttributeDto attribute = _mapper.Map<AttributeDto>(model);
            await _attributeManager.UpdateAsync(attribute);
            return Ok("Özellik başarıyla güncellendi");
        }

        [HttpDelete("soft/{id}")]
        public async Task<IActionResult> SoftDelete(int id)
        {
            string result = await _attributeManager.SoftDeleteAsync(id);
            return Ok(result);
        }

        [HttpDelete("hard/{id}")]
        public async Task<IActionResult> HardDelete(int id)
        {
            string result = await _attributeManager.HardDeleteAsync(id);
            return Ok(result);
        }
    }
}

