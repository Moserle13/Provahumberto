using LanchesApi.Models;

namespace LanchesApi.Repositories
{
    public interface ILancheRepository
    {
        IEnumerable<Lanche> GetAll();
        IEnumerable<Lanche> GetNaoPagos();
        Lanche? GetById(int id);
        void Add(Lanche lanche);
        void Update(Lanche lanche);
    }
}
