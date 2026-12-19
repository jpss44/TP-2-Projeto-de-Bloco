namespace CampusLab;

public abstract class Usuario
{
    public string Nome { get; private set; }
    public string Matricula { get; private set; }
    public string Email { get; private set; }
    public bool Ativo { get; private set; }

    protected Usuario(string nome, string matricula, string email)
    {
        if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(matricula) || string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Nome, matrícula e e-mail são obrigatórios.");
        Nome = nome; Matricula = matricula; Email = email; Ativo = true;
    }

    public void AlterarStatus(bool ativo) => Ativo = ativo;
    public abstract string ObterPerfil();
    public override string ToString() => $"{Nome} ({Matricula}) - {ObterPerfil()}";
}
