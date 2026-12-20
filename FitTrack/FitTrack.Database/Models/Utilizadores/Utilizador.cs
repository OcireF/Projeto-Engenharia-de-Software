using Microsoft.AspNetCore.Identity;

namespace FitTrack.Database.Models.Utilizadores;

public enum AccountState
{
    ativada, desativada, bloqueada, eliminada
}

// R6: State existe na base de dados, mas o login ainda não verifica a desativação.
// R7: faltam bloqueio ao fim de 3 falhas e desbloqueio automático após 15 minutos.
// R10/R29.1: EliminarEm permite marcar remoção futura, mas não existe eliminação permanente nem período de retenção automático.
public class Utilizador : IdentityUser<int> //int indentifica o tipo do id
{
    //ver "IdentityUser" ele
    //implementa id/email/password_hash/bloqueado_ate/tentativas_falhadas
    public AccountState State { get; set; } = AccountState.ativada;
    public DateTime? EliminarEm { get; set; }
}
