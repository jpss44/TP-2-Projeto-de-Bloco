namespace CampusLab;

public class CampusLabService
{
    private readonly List<Usuario> usuarios = new();
    private readonly List<Equipamento> equipamentos = new();
    private readonly List<Emprestimo> emprestimos = new();
    private int proximoId = 1;

    public void CadastrarUsuario(Usuario usuario)
    {
        if (usuarios.Any(u => u.Matricula == usuario.Matricula)) throw new InvalidOperationException("Matrícula já cadastrada.");
        usuarios.Add(usuario);
    }
    public void CadastrarEquipamento(Equipamento equipamento)
    {
        if (equipamentos.Any(e => e.Patrimonio == equipamento.Patrimonio)) throw new InvalidOperationException("Patrimônio já cadastrado.");
        equipamentos.Add(equipamento);
    }
    public List<Equipamento> ConsultarEquipamentos(string? categoria = null) => equipamentos
        .Where(e => e.Situacao == SituacaoEquipamento.Disponivel && (string.IsNullOrWhiteSpace(categoria) || e.Categoria.Equals(categoria, StringComparison.OrdinalIgnoreCase))).ToList();

    public Emprestimo SolicitarEmprestimo(Solicitante solicitante, string patrimonio)
    {
        if (!solicitante.Ativo) throw new InvalidOperationException("Solicitante inativo.");
        if (!usuarios.Contains(solicitante)) throw new InvalidOperationException("Solicitante não cadastrado.");
        if (emprestimos.Count(e => e.Solicitante == solicitante && (e.Situacao == SituacaoEmprestimo.AguardandoAnalise || e.Situacao == SituacaoEmprestimo.Autorizado || e.Situacao == SituacaoEmprestimo.Ativo)) >= 2)
            throw new InvalidOperationException("Limite de dois empréstimos por solicitante atingido.");
        if (emprestimos.Any(e => e.Solicitante == solicitante && e.EstaAtrasado())) throw new InvalidOperationException("Solicitante possui empréstimo em atraso.");
        var equipamento = equipamentos.FirstOrDefault(e => e.Patrimonio == patrimonio) ?? throw new InvalidOperationException("Equipamento não encontrado.");
        equipamento.Reservar();
        var emprestimo = new Emprestimo(proximoId++, solicitante, equipamento); emprestimos.Add(emprestimo); return emprestimo;
    }
    public void AutorizarSolicitacao(ResponsavelLaboratorio responsavel, int id)
    {
        ValidarResponsavel(responsavel); ObterEmprestimo(id).Autorizar();
    }
    public void RejeitarSolicitacao(ResponsavelLaboratorio responsavel, int id)
    {
        ValidarResponsavel(responsavel); ObterEmprestimo(id).Rejeitar();
    }
    public void CancelarSolicitacao(Solicitante solicitante, int id)
    {
        var e = ObterEmprestimo(id);
        if (e.Solicitante != solicitante) throw new InvalidOperationException("Solicitação não pertence ao solicitante.");
        e.Cancelar();
    }
    public void ConfirmarRetirada(ResponsavelLaboratorio responsavel, int id)
    {
        ValidarResponsavel(responsavel); ObterEmprestimo(id).ConfirmarRetirada();
    }
    public void RegistrarDevolucao(ResponsavelLaboratorio responsavel, int id)
    {
        ValidarResponsavel(responsavel); ObterEmprestimo(id).RegistrarDevolucao();
    }
    public void EnviarParaManutencao(ResponsavelLaboratorio responsavel, string patrimonio)
    {
        ValidarResponsavel(responsavel); ObterEquipamento(patrimonio).EnviarParaManutencao();
    }
    public void ConcluirManutencao(ResponsavelLaboratorio responsavel, string patrimonio)
    {
        ValidarResponsavel(responsavel); ObterEquipamento(patrimonio).ConcluirManutencao();
    }
    public List<Emprestimo> ConsultarHistorico(Solicitante solicitante) => emprestimos.Where(e => e.Solicitante == solicitante).OrderBy(e => e.Id).ToList();
    public List<Emprestimo> ListarEmprestimos() => emprestimos.OrderBy(e => e.Id).ToList();
    private Emprestimo ObterEmprestimo(int id) => emprestimos.FirstOrDefault(e => e.Id == id) ?? throw new InvalidOperationException("Empréstimo não encontrado.");
    private Equipamento ObterEquipamento(string patrimonio) => equipamentos.FirstOrDefault(e => e.Patrimonio == patrimonio) ?? throw new InvalidOperationException("Equipamento não encontrado.");
    private void ValidarResponsavel(ResponsavelLaboratorio r)
    {
        if (!r.Ativo || !usuarios.Contains(r)) throw new InvalidOperationException("Responsável inválido ou inativo.");
    }
}
