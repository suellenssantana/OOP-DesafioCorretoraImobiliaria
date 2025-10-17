using System;
using System.Linq;
using System.Collections.Generic;
using AppImobiliaria.Models;
using AppImobiliaria.Services;

var imoveisService = new ImoveisService();
var inqService = new InquilinosService();

while (true)
{
    Console.WriteLine("\n=== CORRETORA IMOBILIÁRIA ===\n");
    Console.WriteLine("--------------------------------");
    Console.WriteLine("1) Cadastrar imóvel");
    Console.WriteLine("2) Listar todos");
    Console.WriteLine("3) Listar disponíveis");
    Console.WriteLine("4) Listar alugados");
    Console.WriteLine("5) Buscar por bairro");
    Console.WriteLine("6) Calcular total por período");
    Console.WriteLine("7) Remover imóvel");
    Console.WriteLine("8) Cadastrar inquilino");
    Console.WriteLine("9) Listar inquilinos");
    Console.WriteLine("0) Sair");
    Console.Write("\nEscolha uma opção: ");
    var opt = Console.ReadLine();

    try
    {
        switch (opt)
        {
            case "1": CadastrarImovel(); break;
            case "2": ListarTodos(); break;
            case "3": ListarDisponiveis(); break;
            case "4": ListarAlugados(); break;
            case "5": BuscarPorBairro(); break;
            case "6": CalcularTotalPorPeriodo(); break;
            case "7": RemoverImovel(); break;
            case "8": CadastrarInquilino(); break;
            case "9": ListarInquilinos(); break;
            case "0": return;
            default: Console.WriteLine("Opção inválida."); break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Erro: {ex.Message}");
    }
}

void CadastrarImovel()
{
    Console.WriteLine("\nTipo do imóvel:");
    Console.WriteLine("1) Casa");
    Console.WriteLine("2) Apartamento");
    Console.Write("Escolha: ");
    var tipo = Console.ReadLine();

    var proprietario = LerProprietario();
    var endereco = LerEnderecoSemNumero("Endereço (sem número): ");
    int numero = LerInteiro("Número da unidade (ex.: 123): ");
    Console.Write("Bairro: "); var bairro = Console.ReadLine()!.Trim();
    Console.Write("Cidade: "); var cidade = Console.ReadLine()!.Trim();
    decimal valorMensal = LerDecimal("Valor mensal (ex.: 2500,75): ");

    Imovel imovel = tipo switch
    {
        "1" => new Casa(endereco, numero, bairro, cidade, proprietario, valorMensal, false),
        "2" => new Apartamento(endereco, numero, bairro, cidade, proprietario, valorMensal, false),
        _ => null!
    };

    if (imovel == null)
    {
        Console.WriteLine("Tipo inválido.");
        return;
    }

    Console.Write("O imóvel já está alugado? (s/n): ");
    var alugado = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
    if (alugado is "s" or "sim")
    {
        imovel.AlterarStatusAluguel(true);
        var inquilino = LerInquilino();
        inqService.Vincular(imovel.ObterId(), inquilino);
    }

    imoveisService.AdicionarImovel(imovel);
    Console.WriteLine("Imóvel cadastrado!");
}

void ListarTodos()
{
    Console.WriteLine("\n--- TODOS ---");
    var itens = imoveisService.ListarImoveis();
    if (itens.Count == 0) { Console.WriteLine("Não há imóveis cadastrados."); return; }
    ExibirListaComInquilino(itens);
}

void ListarDisponiveis()
{
    Console.WriteLine("\n--- DISPONÍVEIS ---");
    var itens = imoveisService.ListarImoveisDisponiveis();
    if (itens.Count == 0) { Console.WriteLine("Não há imóveis disponíveis."); return; }
    ExibirListaComInquilino(itens);
}

void ListarAlugados()
{
    Console.WriteLine("\n--- ALUGADOS ---");
    var itens = imoveisService.ListarImoveisAlugados();
    if (itens.Count == 0) { Console.WriteLine("Não há imóveis alugados."); return; }
    ExibirListaComInquilino(itens);
}

void BuscarPorBairro()
{
    var bairros = imoveisService.ListarBairros();
    if (bairros.Count == 0) { Console.WriteLine("Nenhum bairro cadastrado."); return; }

    Console.WriteLine("\nBairros cadastrados:");
    for (int i = 0; i < bairros.Count; i++)
        Console.WriteLine($"{i + 1}) {bairros[i]}");

    int idx = LerIndice("Escolha um bairro: ", 1, bairros.Count) - 1;
    var bairro = bairros[idx];

    var filtrados = imoveisService.BuscarPorBairro(bairro);
    Console.WriteLine($"\nImóveis no bairro \"{bairro}\":");
    if (filtrados.Count == 0) { Console.WriteLine("(nenhum)"); return; }
    ExibirListaComInquilino(filtrados);
}

void CalcularTotalPorPeriodo()
{
    var imovel = SelecionarImovelPorIndice(imoveisService.ListarImoveis(), "Selecione o imóvel para cálculo:");
    if (imovel is null) return;

    int meses = LerInteiro("Meses (>=1): ");
    var total = imovel.CalcularAluguel(meses);
    Console.WriteLine($"Total para {meses} meses: {total:C2}");
}

void RemoverImovel()
{
    Console.WriteLine("\nRemover por:");
    Console.WriteLine("1) Bairro");
    Console.WriteLine("2) Nome do proprietário");
    Console.Write("Escolha: ");
    var modo = Console.ReadLine();

    var all = imoveisService.ListarImoveis();
    List<Imovel> candidatos;

    switch (modo)
    {
        case "1":
            var bairros = imoveisService.ListarBairros();
            if (bairros.Count == 0) { Console.WriteLine("Nenhum bairro cadastrado."); return; }

            for (int i = 0; i < bairros.Count; i++)
                Console.WriteLine($"{i + 1}) {bairros[i]}");
            int idxB = LerIndice("Escolha um bairro: ", 1, bairros.Count) - 1;
            var bairro = bairros[idxB];
            candidatos = imoveisService.BuscarPorBairro(bairro).ToList();
            break;

        case "2":
            var proprietarios = all.Select(i => i.ObterProprietario().Nome)
                                   .Distinct(StringComparer.OrdinalIgnoreCase)
                                   .OrderBy(n => n)
                                   .ToList();
            if (proprietarios.Count == 0) { Console.WriteLine("Nenhum proprietário cadastrado."); return; }

            for (int i = 0; i < proprietarios.Count; i++)
                Console.WriteLine($"{i + 1}) {proprietarios[i]}");
            int idxP = LerIndice("Escolha um proprietário: ", 1, proprietarios.Count) - 1;
            var nomeProp = proprietarios[idxP];
            candidatos = imoveisService.BuscarPorProprietario(nomeProp).ToList();
            break;

        default:
            Console.WriteLine("Opção inválida.");
            return;
    }

    if (candidatos.Count == 0) { Console.WriteLine("Nenhum imóvel encontrado."); return; }

    var imovelEscolhido = SelecionarImovelPorIndice(candidatos, "Selecione o imóvel para remover:");
    if (imovelEscolhido is null) return;

    Console.Write("Confirmar remoção? (s/n): ");
    var conf = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
    if (conf is not ("s" or "sim")) { Console.WriteLine("Cancelado."); return; }

    inqService.DesvincularPorImovel(imovelEscolhido.ObterId());
    var ok = imoveisService.RemoverImovel(imovelEscolhido);
    Console.WriteLine(ok ? "Imóvel removido." : "Não foi possível remover.");
}

void CadastrarInquilino()
{
    var imoveis = imoveisService.ListarImoveisDisponiveis();
    if (imoveis.Count == 0)
    {
        Console.WriteLine("Não há imóveis disponíveis. Cadastre um imóvel antes de cadastrar um inquilino.");
        return;
    }

    var inquilino = LerInquilino();
    var imovel = SelecionarImovelPorIndice(imoveis, "Selecione o imóvel que será alugado");
    if (imovel is null) return;

    imovel.AlterarStatusAluguel(true);
    inqService.Vincular(imovel.ObterId(), inquilino);
    Console.WriteLine("Inquilino cadastrado e vinculado ao imóvel!");
}

void ListarInquilinos()
{
    Console.WriteLine("\n--- INQUILINOS ---");
    var todos = inqService.ListarTodos();
    if (todos.Count == 0) { Console.WriteLine("Nenhum inquilino cadastrado."); return; }

    foreach (var reg in todos)
    {
        var imovel = imoveisService.ListarImoveis().FirstOrDefault(i => i.ObterId() == reg.ImovelId);
        var inq = reg.Inquilino;

        if (imovel is null)
        {
            Console.WriteLine($"- {inq.Nome} | {inq.Telefone} | {inq.Cpf} | Imóvel removido");
        }
        else
        {
            Console.WriteLine($"- {inq.Nome} | {inq.Telefone} | {inq.Cpf} | " +
                              $"Imóvel: {imovel.ObterEndereco()}, nº {imovel.ObterNumero()} - {imovel.ObterBairro()}, {imovel.ObterCidade()} | " +
                              $"Valor: {imovel.ObterValorMensal():C2}");
        }
    }
}

void ExibirListaComInquilino(IReadOnlyList<Imovel> itens)
{
    for (int i = 0; i < itens.Count; i++)
    {
        var im = itens[i];
        var inq = inqService.ObterPorImovel(im.ObterId());
        var inqInfo = (inq is null) ? "" : $" | Inquilino: {inq.Nome} ({inq.Telefone})";
        Console.WriteLine($"{i + 1}) {im} {inqInfo}");
    }
}

Imovel? SelecionarImovelPorIndice(IReadOnlyList<Imovel> itens, string titulo)
{
    if (itens.Count == 0) { Console.WriteLine("Nenhum imóvel disponível."); return null; }
    Console.WriteLine($"\n{titulo}:");
    for (int i = 0; i < itens.Count; i++)
        Console.WriteLine($"{i + 1}) {itens[i]}");
    int idx = LerIndice("Escolha: ", 1, itens.Count) - 1;
    return itens[idx];
}

Proprietario LerProprietario()
{
    Console.WriteLine("\n--- Proprietário ---");
    Console.Write("Nome: "); var nome = Console.ReadLine()!;
    var telefone = LerSomenteDigitosComTamanho("Telefone (DDD+9 dígitos, somente números): ", 11);
    var cpf = LerSomenteDigitosComTamanho("CPF (somente números): ", 11);
    return new Proprietario(nome, telefone, cpf);
}

Inquilino LerInquilino()
{
    Console.WriteLine("\n--- Inquilino ---");
    Console.Write("Nome: "); var nome = Console.ReadLine()!.Trim();
    var telefone = LerSomenteDigitosComTamanho("Telefone (DDD+9 dígitos, somente números): ", 11);
    var cpf = LerSomenteDigitosComTamanho("CPF (somente números): ", 11);
    return new Inquilino(nome, telefone, cpf);
}

string LerSomenteDigitosComTamanho(string rotulo, int tamanho)
{
    while (true)
    {
        Console.Write(rotulo);
        var s = Console.ReadLine() ?? "";
        var digitos = new string(s.Where(char.IsDigit).ToArray());
        if (digitos.Length == tamanho) return digitos;
        Console.WriteLine($"Valor deve conter exatamente {tamanho} dígitos numéricos.");
    }
}

int LerInteiro(string rotulo)
{
    while (true)
    {
        Console.Write(rotulo);
        var s = Console.ReadLine();
        if (int.TryParse(s, out var n) && n > 0) return n;
        Console.WriteLine("Valor inválido. Tente novamente (inteiro > 0).");
    }
}

decimal LerDecimal(string rotulo)
{
    while (true)
    {
        Console.Write(rotulo);
        var s = Console.ReadLine();
        if (decimal.TryParse(s, out var n) && n > 0) return Math.Round(n, 2);
        Console.WriteLine("Valor inválido. Digite um valor válido, ex.: 2500,75.");
    }
}

int LerIndice(string rotulo, int min, int max)
{
    while (true)
    {
        Console.Write(rotulo);
        var s = Console.ReadLine();
        if (int.TryParse(s, out var n) && n >= min && n <= max) return n;
        Console.WriteLine($"Escolha um número entre {min} e {max}.");
    }
}

string LerEnderecoSemNumero(string rotulo)
{
    while (true)
    {
        Console.Write(rotulo);
        var endereco = (Console.ReadLine() ?? "").Trim();
        if (string.IsNullOrWhiteSpace(endereco))
        {
            Console.WriteLine("Digite um endereço válido.");
            continue;
        }
        if (endereco.Any(char.IsDigit))
        {
            Console.WriteLine("Endereço não deve conter número.");
            continue;
        }
        return endereco;
    }
}