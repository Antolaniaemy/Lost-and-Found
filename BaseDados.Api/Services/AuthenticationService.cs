using BaseDados.Api.Data;
using BaseDados.Api.Models;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;


namespace BaseDados.Api.Services;

public class AuthenticationService
{
    private readonly AppDbContext _context;
        public AuthenticationService(AppDbContext context)
    {
        _context = context;
    }
    // Registro de usuário
    public async Task<User> RegisterAsync(string fullName, string email, string password)
    {
        // Verificar se o e-mail já existe
        var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (existingUser != null)
        {
            throw new Exception("Este e-mail já está em uso.");
        }

        // Criar o hash da senha
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(password);

        // Criar o novo usuário
        var user = new User
        {
            FullName = fullName,
            Email = email,
            PasswordHash = passwordHash,
        };

        // Adicionar ao banco de dados
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return user;
    }

    // Login do usuário
    public async Task<User> LoginAsync(string email, string password)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
        {
            throw new Exception("E-mail ou senha incorretos.");
        }

        return user;
    }
}
