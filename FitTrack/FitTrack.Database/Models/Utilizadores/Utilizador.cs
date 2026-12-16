using Microsoft.AspNetCore.Identity;

namespace FitTrack.Database.Models.Utilizadores;

public abstract class Utilizador : IdentityUser<int> //int indentifica o tipo do id
{
    //ver "IdentityUser"
    //implementa email/password_hash/bloqueado_ate/tentativas_falhadas
    public string State { get; set; } = "ativa";
    public DateTime? EliminarEm { get; set; }
}
