using FitTrack.Database;
using FitTrack.Database.Models.Utilizadores;
using Microsoft.AspNetCore.Identity;

namespace FitTrack.Server
{
    public class DbSeeder
    {
        public static async Task SeedAsync(FitTrackDbContext db, IPasswordHasher<Utilizador> hasher)
        {
            // Só semeia se a BD ainda estiver vazia
            if (db.Clientes.Any() || db.PersonalTrainers.Any() || db.GestoresSistema.Any()) return;

            // 1. Roles
            var roles = new[] { "Cliente", "PersonalTrainer", "GestorSistema" }
                .Select(n => new IdentityRole<int> { Name = n, NormalizedName = n.ToUpperInvariant() })
                .ToList();
            db.Roles.AddRange(roles);

            // 2. Utilizadores
            var cliente = CriarUser<Cliente>("cliente@fittrack.com", "Cliente#123", hasher);
            db.Clientes.Add(cliente);
            var pt = CriarUser<PersonalTrainer>("pt@fittrack.com", "Trainer#123", hasher);
            db.PersonalTrainers.Add(pt);
            var gestor = CriarUser<GestorSistema>("gestor@fittrack.com", "Gestor#123", hasher);
            db.GestoresSistema.Add(gestor);

            //db.Users.AddRange(gestor, pt, cliente);

            await db.SaveChangesAsync(); // gera os ids

            // 3. Ligar utilizadores às roles
            db.UserRoles.AddRange(
                new IdentityUserRole<int> { UserId = gestor.Id, RoleId = roles.First(r => r.Name == "GestorSistema").Id },
                new IdentityUserRole<int> { UserId = pt.Id, RoleId = roles.First(r => r.Name == "PersonalTrainer").Id },
                new IdentityUserRole<int> { UserId = cliente.Id, RoleId = roles.First(r => r.Name == "Cliente").Id });

            await db.SaveChangesAsync();
        }

        private static T CriarUser<T>(string email, string password, IPasswordHasher<Utilizador> hasher)
        where T : Utilizador, new()
        {
            var user = new T
            {
                UserName = email,
                NormalizedUserName = email.ToUpperInvariant(),
                Email = email,
                NormalizedEmail = email.ToUpperInvariant(),
                EmailConfirmed = true,
                SecurityStamp = Guid.NewGuid().ToString()
            };
            user.PasswordHash = hasher.HashPassword(user, password);
            return user;
        }
    }
}
