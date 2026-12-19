namespace CampusLab;

public class ResponsavelLaboratorio : Usuario
{
    public string Setor { get; private set; }
    public ResponsavelLaboratorio(string nome, string matricula, string email, string setor) : base(nome, matricula, email)
    {
        Setor = string.IsNullOrWhiteSpace(setor) ? "Laboratório" : setor;
    }
    public override string ObterPerfil() => "Responsável pelo laboratório";
}
