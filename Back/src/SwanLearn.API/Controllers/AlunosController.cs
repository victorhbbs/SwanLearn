using Microsoft.AspNetCore.Mvc;
using SwanLearn.Application;
using SwanLearn.Application.DTOs;
using SwanLearn.Application.Services;
using SwanLearn.Domain.Entities;

namespace SwanLearn.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlunosController : ControllerBase
    {
        private readonly IAlunoService _service;
        public AlunosController(IAlunoService service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> Get() =>
            Ok(await _service.GetAllAsync());

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] AlunoDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var created = await _service.CreateAsync(dto);
            return Created($"api/alunos/{created.Id}", created);
        }
    }
}