using AutomaticStock.Data;
using AutomaticStock.Models;
using Microsoft.EntityFrameworkCore;

namespace AutomaticStock.Services
{
    public class AutenticacaoService
    {
        private readonly AppDbContext _context;

        // CONSTRUTOR CORRETO
        public AutenticacaoService(AppDbContext context)
        {
            _context = context;
        }

        public Usuario Login(string usuario, string senha)
        {
            return _context.Usuarios
                .FirstOrDefault(u => u.IdUsuario == usuario && u.Senha == senha);
        }
    }
}