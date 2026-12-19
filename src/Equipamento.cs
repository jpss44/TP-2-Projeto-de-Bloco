namespace CampusLab;

public enum SituacaoEquipamento { Disponivel, Reservado, Emprestado, Manutencao }

public class Equipamento
{
    public string Patrimonio { get; private set; }
    public string Nome { get; private set; }
    public string Descricao { get; private set; }
    public string Categoria { get; private set; }
    public SituacaoEquipamento Situacao { get; private set; }

    public Equipamento(string patrimonio, string nome, string descricao, string categoria)
    {
        if (string.IsNullOrWhiteSpace(patrimonio) || string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Patrimônio e nome são obrigatórios.");
        Patrimonio = patrimonio; Nome = nome; Descricao = descricao; Categoria = categoria;
        Situacao = SituacaoEquipamento.Disponivel;
    }

    public void Reservar()
    {
        if (Situacao != SituacaoEquipamento.Disponivel) throw new InvalidOperationException("Equipamento indisponível.");
        Situacao = SituacaoEquipamento.Reservado;
    }
    public void Liberar()
    {
        if (Situacao != SituacaoEquipamento.Reservado && Situacao != SituacaoEquipamento.Emprestado)
            throw new InvalidOperationException("Equipamento não está reservado ou emprestado.");
        Situacao = SituacaoEquipamento.Disponivel;
    }
    public void MarcarComoEmprestado()
    {
        if (Situacao != SituacaoEquipamento.Reservado) throw new InvalidOperationException("Equipamento não está reservado.");
        Situacao = SituacaoEquipamento.Emprestado;
    }
    public void EnviarParaManutencao()
    {
        if (Situacao != SituacaoEquipamento.Disponivel) throw new InvalidOperationException("Somente equipamentos disponíveis podem ir para manutenção.");
        Situacao = SituacaoEquipamento.Manutencao;
    }
    public void ConcluirManutencao()
    {
        if (Situacao != SituacaoEquipamento.Manutencao) throw new InvalidOperationException("Equipamento não está em manutenção.");
        Situacao = SituacaoEquipamento.Disponivel;
    }
    public override string ToString() => $"{Patrimonio} | {Nome} | {Categoria} | {Situacao}";
}
