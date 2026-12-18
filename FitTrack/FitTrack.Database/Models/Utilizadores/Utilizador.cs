using Microsoft.AspNetCore.Identity;

namespace FitTrack.Database.Models.Utilizadores;

public enum AccountState
{
    ativada, desativada, bloqueada, eliminada
}

public class Utilizador : IdentityUser<int> //int indentifica o tipo do id
{
    //ver "IdentityUser" ele
    //implementa id/email/password_hash/bloqueado_ate/tentativas_falhadas
    public AccountState State { get; set; } = AccountState.ativada;
    public DateTime? EliminarEm { get; set; }
}
