using CampusLab;

var sistema = new CampusLabService();
var solicitante = new Solicitante("Ana Souza", "2026001", "ana@faculdade.edu", "ADS");
var responsavel = new ResponsavelLaboratorio("Carlos Lima", "FUNC01", "carlos@faculdade.edu", "Laboratório de Informática");
sistema.CadastrarUsuario(solicitante);
sistema.CadastrarUsuario(responsavel);

string[] categorias = { "Informática", "Audiovisual" };
sistema.CadastrarEquipamento(new Equipamento("PAT001", "Notebook Dell", "Notebook para atividades acadêmicas", categorias[0]));
sistema.CadastrarEquipamento(new Equipamento("PAT002", "Projetor Epson", "Projetor multimídia", categorias[1]));
sistema.CadastrarEquipamento(new Equipamento("PAT003", "Câmera Canon", "Câmera para gravações", categorias[1]));

Console.WriteLine("=== CAMPUSLAB ===");
Console.WriteLine("Equipamentos disponíveis:");
foreach (var equipamento in sistema.ConsultarEquipamentos()) Console.WriteLine(equipamento);

try
{
    var emprestimo = sistema.SolicitarEmprestimo(solicitante, "PAT001");
    Console.WriteLine($"\nSolicitação criada: {emprestimo}");
    sistema.AutorizarSolicitacao(responsavel, emprestimo.Id);
    sistema.ConfirmarRetirada(responsavel, emprestimo.Id);
    Console.WriteLine($"Após retirada: {emprestimo}");
    sistema.RegistrarDevolucao(responsavel, emprestimo.Id);
    Console.WriteLine($"Após devolução: {emprestimo}");
    sistema.EnviarParaManutencao(responsavel, "PAT001");
    Console.WriteLine("Equipamento enviado para manutenção.");
    sistema.ConcluirManutencao(responsavel, "PAT001");
    Console.WriteLine("Manutenção concluída.");
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Operação não permitida: {ex.Message}");
}

Console.WriteLine("\nHistórico do solicitante:");
foreach (var item in sistema.ConsultarHistorico(solicitante)) Console.WriteLine(item);

Console.WriteLine("\nPerfis cadastrados:");
foreach (var usuario in new Usuario[] { solicitante, responsavel }) Console.WriteLine(usuario);
