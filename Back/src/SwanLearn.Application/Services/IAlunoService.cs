using SwanLearn.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SwanLearn.Application.Services
{
    public interface IAlunoService
    {
        Task<AlunoDto> CreateAsync(AlunoDto dto);
        Task<List<AlunoDto>> GetAllAsync();
    }
}