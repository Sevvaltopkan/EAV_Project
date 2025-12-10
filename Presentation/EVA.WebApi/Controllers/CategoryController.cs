using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using EVA.Application.DTOClasses;
using EVA.Application.ManagerInterfaces;
using EVA.WebApi.RequestModels.Categories;
using EVA.WebApi.ResponseModels.Categories;

namespace EVA.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryManager _categoryManager;
        private readonly IMapper _mapper;

        public CategoryController(ICategoryManager categoryManager, IMapper mapper)
        {
            _categoryManager = categoryManager;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            List<CategoryDto> values = await _categoryManager.GetAllAsync();
            return Ok(_mapper.Map<List<CategoryResponseModel>>(values));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            CategoryDto value = await _categoryManager.GetByIdAsync(id);
            return Ok(_mapper.Map<CategoryResponseModel>(value));
        }

        [HttpGet("actives")]
        public IActionResult GetActives()
        {
            List<CategoryDto> values = _categoryManager.GetActives();
            return Ok(_mapper.Map<List<CategoryResponseModel>>(values));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCategoryRequestModel model)
        {
            CategoryDto category = _mapper.Map<CategoryDto>(model);
            await _categoryManager.CreateAsync(category);
            return Ok("Kategori başarıyla eklendi");
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateCategoryRequestModel model)
        {
            CategoryDto category = _mapper.Map<CategoryDto>(model);
            await _categoryManager.UpdateAsync(category);
            return Ok("Kategori başarıyla güncellendi");
        }

        [HttpDelete("soft/{id}")]
        public async Task<IActionResult> SoftDelete(int id)
        {
            string result = await _categoryManager.SoftDeleteAsync(id);
            return Ok(result);
        }

        [HttpDelete("hard/{id}")]
        public async Task<IActionResult> HardDelete(int id)
        {
            string result = await _categoryManager.HardDeleteAsync(id);
            return Ok(result);
        }
    }
}

