using System.Collections.Generic;
using SwanLearn.Domain.Entities;

namespace SwanLearn.Domain.Interfaces
{
    public interface IAlunoRepository
    {
        Task<Aluno> AddAsync(Aluno aluno);
        Task<List<Aluno>> GetAllAsync();
    }
}