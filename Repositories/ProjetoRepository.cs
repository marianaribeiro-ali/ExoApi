using Exo.WebApi.Contexts;
using Exo.WebApi.Models;
using Exo.WebApi.Repository;
using System.Collections.Generic;
using System.Linq;

namespace Exo.WebApi.Repository
{
    public class ProjetoRepository
    {
        private readonly ExoContext _context;

        public ProjetoRepository(ExoContext context)
        {
            _context = context;
        }

        public List<Projeto> Listar()
        {
            return _context.Projetos.ToList();
        }
    }
}
