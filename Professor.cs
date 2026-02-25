using Microsoft.VisualBasic;

namespace escola;
public class Professor
{
    public string? nome;
    public string? dataNascimento;
    protected string? bairro;
    protected string? estado;
    protected string? pais;
    private string? login;
    private string? senha;

    public Professor CadastrarProfessor(Professor professorCadastro)
    {
    Console.WriteLine("Digite o nome do Professor: ");
    professorCadastro.nome = Console.ReadLine() ?? "";
    Console.WriteLine("Digite a data de nascimento: ");
    professorCadastro.dataNascimento = Console.ReadLine() ?? "";
    Console.WriteLine("Digite o nome do bairro: ");
    professorCadastro.bairro = Console.ReadLine() ?? "";
    Console.WriteLine("Digite o nome do estado: ");
    professorCadastro.estado = Console.ReadLine() ?? "";
    Console.WriteLine("Digite o nome do país: ");
    professorCadastro.pais = Console.ReadLine() ?? "";
    Console.WriteLine("Digite o login: ");
    professorCadastro.login = Console.ReadLine() ?? "";
    Console.WriteLine("Digite a senha: ");
    professorCadastro.senha = Console.ReadLine() ?? "";
    return professorCadastro;

    }


    public void Menu(){
        
    }
    public bool Login(List <Professor> listaProfessores)
    {
        int tentativas = 3;
        do{
     Console.WriteLine("=======TELA DE LOGIN=======");
    Console.WriteLine("Digite seu login");
    string? loginAtual = Console.ReadLine();
    Console.WriteLine("Digite sua senha");
    string? senhaAtual = Console.ReadLine();


    foreach(var professor in listaProfessores)
        {
    if(loginAtual==professor.login && senhaAtual==professor.senha)
    {
     Console.WriteLine("Login Realizado com Sucesso");
     return true;
    }
 }
    tentativas = tentativas-1;

    Console.WriteLine("Login/Senha incorretos");
    Console.WriteLine($"Voçê ainda tem {tentativas} tentativas");

}while(tentativas!=0);

return false;
    }

} 




