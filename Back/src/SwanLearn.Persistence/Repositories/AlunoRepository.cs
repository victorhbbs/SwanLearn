using Microsoft.EntityFrameworkCore;
using SwanLearn.Domain.Entities;
using SwanLearn.Domain.Interfaces;

namespace SwanLearn.Persistence.Repositories
{
    public class AlunoRepository : IAlunoRepository
    {
        private readonly AppDbContext _ctx;
        public AlunoRepository(AppDbContext ctx) => _ctx = ctx;

        public async Task<Aluno> AddAsync(Aluno aluno)
        {
            _ctx.Alunos.Add(aluno);
            await _ctx.SaveChangesAsync();
            return aluno;
        }

        public Task<List<Aluno>> GetAllAsync() =>
            _ctx.Alunos.AsNoTracking().ToListAsync();
    }
}