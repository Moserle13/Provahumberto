using LanchesApi.Models;

namespace LanchesApi.Repositories
{
    public class LancheRepository : ILancheRepository
    {
        private readonly List<Lanche> _lanches = new();
        private int _nextId = 1;

        public IEnumerable<Lanche> GetAll() => _lanches;

        public IEnumerable<Lanche> GetNaoPagos() => _lanches.Where(l => !l.LanchePago);

        public Lanche? GetById(int id) => _lanches.FirstOrDefault(l => l.Id == id);

        public void Add(Lanche lanche)
        {
            lanche.Id = _nextId++;
            _lanches.Add(lanche);
        }

        public void Update(Lanche lanche)
        {
            var existing = GetById(lanche.Id);
            if (existing != null)
            {
                existing.NomeProfessor = lanche.NomeProfessor;
                existing.Email = lanche.Email;
                existing.Curso = lanche.Curso;
                existing.DataLanche = lanche.DataLanche;
                existing.Descricao = lanche.Descricao;
                existing.LanchePago = lanche.LanchePago;
            }
        }
    }
}
