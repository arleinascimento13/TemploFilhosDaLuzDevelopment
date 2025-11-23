using AutoMapper;
using TemploFilhosDaLuzDevelopment.Infrastructure.Interfaces;
using TemploFilhosDaLuzDevelopment.Infrastructure.Models;

namespace TemploFilhosDaLuzDevelopment.Infrastructure.Repositories
{
    public class MovimentacaoRepository : IMovimentacaoRepository
    {
        private readonly AppDbContext _context;

        public MovimentacaoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<MovimentacaoModel> AddAsync(MovimentacaoModel movimentacaoModel)
        {
            _context.Movimentacoes.Add(movimentacaoModel);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(movimentacaoModel.Id);
        }

        public async void DeleteAsync(int id)
        {
            var value = await GetByIdAsync(id);
            _context.Movimentacoes.Remove(value);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<MovimentacaoModel>> GetAllAsync()
        {
            return _context.Movimentacoes.ToList();
        }

        public async Task<MovimentacaoModel> GetByIdAsync(int id)
        {
            var value = _context.Movimentacoes.FirstOrDefault(m => m.Id == id);
            if (value == null)
            {
                throw new Exception("Movimentação não encontrada.");
            }
            
            return value;
        }

        public Task UpdateAsync(MovimentacaoModel movimentacaoModel)
        {
            throw new NotImplementedException();
        }
    }
}
