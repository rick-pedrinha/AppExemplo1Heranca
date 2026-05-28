using AppExemplo1Heranca.Model;

PessoaFisica pessoaFisica = new PessoaFisica();

Console.WriteLine("Informe o nome da pessoa fisica");
pessoaFisica.Nome = Console.ReadLine();
Console.WriteLine("Informe o cpf da pessoa fisica");
pessoaFisica.Cpf = Console.ReadLine();
Console.WriteLine("Infodrme o telefone da pessoa fisica");
pessoaFisica.Telefone = Console.ReadLine();

Console.WriteLine($"A pessoa fisica: {pessoaFisica.Nome}\r\n " +
                  $"possui o CPF: {pessoaFisica.Cpf}\r\n " +
                  $"e o telefone {pessoaFisica.Telefone}");
Console.ReadKey();
