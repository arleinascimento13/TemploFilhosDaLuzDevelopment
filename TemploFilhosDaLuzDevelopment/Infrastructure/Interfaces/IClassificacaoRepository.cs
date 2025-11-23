using TemploFilhosDaLuzDevelopment.Infrastructure.Models;

namespace TemploFilhosDaLuzDevelopment.Infrastructure.Interfaces
{
    public interface IClassificacaoRepository
    {
        // Define methods for managing ClassificacaoModel entities
        public Task<IEnumerable<ClassificacaoModel>> GetAllAsync();
        public Task<ClassificacaoModel> GetByIdAsync(int id);
        public Task AddAsync(ClassificacaoModel classificacao);
        public Task UpdateAsync(ClassificacaoModel classificacao);
        public Task DeleteAsync(int id);
    }
}
