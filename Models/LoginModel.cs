
namespace PIMVIII_MarcketFutura.Models{ 

internal class requiredAttribute : Attribute
{
    public string ErrorMessage { get; set; }
}
public class LoginModel
{
    [required(ErrorMessage = "Digite o login ")]
    public string Login { get; set; }
    [required(ErrorMessage = "Digite a senha ")]

    public string Senha { get; set; }
    public bool InvalidLogin { get; set; }
}

}