namespace CampusLab;

public class Solicitante : Usuario
{
    public string Curso { get; private set; }
    public Solicitante(string nome, string matricula, string email, string curso) : base(nome, matricula, email)
    {
        Curso = string.IsNullOrWhiteSpace(curso) ? "Não informado" : curso;
    }
    public override string ObterPerfil() => "Solicitante";
}
