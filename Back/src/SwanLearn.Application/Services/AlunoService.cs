using SwanLearn.Application.DTOs;
using SwanLearn.Domain.Entities;
using SwanLearn.Domain.Interfaces;

namespace SwanLearn.Application.Services
{
    public class AlunoService : IAlunoService
    {
        private readonly IAlunoRepository _repo;
        public AlunoService(IAlunoRepository repo) => _repo = repo;

        public async Task<AlunoDto> CreateAsync(AlunoDto dto)
        {
            var entity = new Aluno
            {
                Nome = dto.Nome,
                Idade = dto.Idade,
                Curso = dto.Curso
            };

            var saved = await _repo.AddAsync(entity);

            return new AlunoDto
            {
                Id = saved.Id,
                Nome = saved.Nome,
                Idade = saved.Idade,
                Curso = saved.Curso
            };
        }

        public async Task<List<AlunoDto>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync();
            return list.Select(a => new AlunoDto
            {
                Id = a.Id,
                Nome = a.Nome,
                Idade = a.Idade,
                Curso = a.Curso
            }).ToList();
        }
    }
}