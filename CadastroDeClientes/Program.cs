using CadastroDeClientes.Entidades;
using CadastroDeClientes.Servicos;
using CadastroDeClientes.Validadores;

Console.WriteLine("\n *** CADASTRO DE CLIENTES *** \n");

//criando um objeto da classe Cliente
var cliente = new Cliente();

//preenchendo os dados do cliente

Console.Write("INFORME O NOME DO CLIENTE....: ");
cliente.Nome = Console.ReadLine() ?? string.Empty;

Console.Write("INFORME A DATA DE NASCIMENTO.: ");
cliente.DataNascimento = DateTime.Parse(Console.ReadLine() ?? string.Empty);

Console.Write("INFORME O TELEFONE...........: ");
cliente.Telefone = Console.ReadLine() ?? string.Empty;

Console.Write("INFORME O CPF................: ");
cliente.Cpf = Console.ReadLine() ?? string.Empty;

Console.Write("INFORME O EMAIL..............: ");
cliente.Email = Console.ReadLine() ?? string.Empty;

//Criando um objeto da classe de validação
var validador = new ValidadorCliente();

//Executar as validações no objeto cliente
var resultado = validador.Validate(cliente);

//Verificar se todos os campos estão corretos
if(resultado.IsValid)
{
    //criando um objeto da classe de serviço
    var servico = new ServicoCliente();

    //exportar os dados
    servico.ExportarDados(cliente);

    //imprimindo os dados do cliente
    Console.WriteLine("\nDADOS DO CLIENTE GRAVADOS COM SUCESSO!");
    Console.WriteLine($"\tID...........: {cliente.Id}");
    Console.WriteLine($"\tNOME.........: {cliente.Nome}");
    Console.WriteLine($"\tDATA DE NASC.: {cliente.DataNascimento.ToString("dd/MM/yyyy")}");
    Console.WriteLine($"\tTELEFONE.....: {cliente.Telefone}");
    Console.WriteLine($"\tEMAIL........: {cliente.Email}");
    Console.WriteLine($"\tCPF..........: {cliente.Cpf}");
    Console.WriteLine($"\tDATA CADASTRO: {cliente.DataHoraCadastro.ToString("dd/MM/yyyy HH:mm")}");
}
else
{
    Console.WriteLine("\nOCORRERAM ERROS DE PREENCHIMENTO:\n");
    foreach (var item in resultado.Errors)
    {
        Console.WriteLine($"\tERRO: {item.ErrorMessage}");
    }
}

//Pausar o prompt
Console.ReadKey();