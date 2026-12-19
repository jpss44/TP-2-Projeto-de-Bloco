namespace CampusLab;

public enum SituacaoEmprestimo { AguardandoAnalise, Autorizado, Rejeitado, Ativo, Concluido, Cancelado }

public class Emprestimo
{
    public int Id { get; private set; }
    public Solicitante Solicitante { get; private set; }
    public Equipamento Equipamento { get; private set; }
    public DateTime DataSolicitacao { get; private set; }
    public DateTime? DataRetirada { get; private set; }
    public DateTime? PrazoDevolucao { get; private set; }
    public DateTime? DataDevolucao { get; private set; }
    public SituacaoEmprestimo Situacao { get; private set; }

    public Emprestimo(int id, Solicitante solicitante, Equipamento equipamento)
    {
        Id = id; Solicitante = solicitante; Equipamento = equipamento;
        DataSolicitacao = DateTime.Today; Situacao = SituacaoEmprestimo.AguardandoAnalise;
    }
    public void Autorizar()
    {
        if (Situacao != SituacaoEmprestimo.AguardandoAnalise) throw new InvalidOperationException("Solicitação não está aguardando análise.");
        Situacao = SituacaoEmprestimo.Autorizado;
    }
    public void Rejeitar()
    {
        if (Situacao != SituacaoEmprestimo.AguardandoAnalise) throw new InvalidOperationException("Solicitação não está aguardando análise.");
        Situacao = SituacaoEmprestimo.Rejeitado; Equipamento.Liberar();
    }
    public void Cancelar()
    {
        if (Situacao != SituacaoEmprestimo.AguardandoAnalise && Situacao != SituacaoEmprestimo.Autorizado) throw new InvalidOperationException("Solicitação não pode ser cancelada.");
        Situacao = SituacaoEmprestimo.Cancelado; Equipamento.Liberar();
    }
    public void ConfirmarRetirada()
    {
        if (Situacao != SituacaoEmprestimo.Autorizado) throw new InvalidOperationException("Empréstimo ainda não autorizado.");
        Equipamento.MarcarComoEmprestado(); DataRetirada = DateTime.Today;
        PrazoDevolucao = DataRetirada.Value.AddDays(7); Situacao = SituacaoEmprestimo.Ativo;
    }
    public void RegistrarDevolucao()
    {
        if (Situacao != SituacaoEmprestimo.Ativo) throw new InvalidOperationException("Não há empréstimo ativo para devolução.");
        DataDevolucao = DateTime.Today; Situacao = SituacaoEmprestimo.Concluido; Equipamento.Liberar();
    }
    public bool EstaAtrasado(DateTime? hoje = null) => Situacao == SituacaoEmprestimo.Ativo && PrazoDevolucao.HasValue && (hoje ?? DateTime.Today).Date > PrazoDevolucao.Value.Date;
    public override string ToString() => $"Empréstimo {Id} | {Solicitante.Nome} | {Equipamento.Nome} | {Situacao} | Prazo: {(PrazoDevolucao?.ToString("dd/MM/yyyy") ?? "-")}";
}
