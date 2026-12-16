using Microsoft.AspNetCore.Identity;

namespace FitTrack.Database.Models;

public sealed class Utilizador : IdentityUser<int> //int indentifica o tipo do id
{
    //ver "IdentityUser"
    public string State { get; set; } = "ativa";
    //public int bloqueado_ate { get; set; }
    //public int eliminar_ate { get; set; }
    //public int TentativasFalhadas { get; set; };

    //(possivel) lista de exercicios para o personal trainer
}
