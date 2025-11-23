using TemploFilhosDaLuzDevelopment.Infrastructure.Models;

namespace TemploFilhosDaLuzDevelopment.Infrastructure.Interfaces
{
    public interface IMovimentacaoRepository
    {
        // Define methods for managing MovimentacaoModel entities
        public Task<IEnumerable<MovimentacaoModel>> GetAllAsync();
        public Task<MovimentacaoModel> GetByIdAsync(int id);
        public Task<MovimentacaoModel> AddAsync(MovimentacaoModel movimentacaoModel);
        public Task UpdateAsync(MovimentacaoModel movimentacaoModel);
        public void DeleteAsync(int id);
    }
}
