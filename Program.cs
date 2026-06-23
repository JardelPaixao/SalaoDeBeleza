while (true)
{
    Console.WriteLine("===Sistema de salão de beleza===");

    Console.WriteLine("1 - Cadastrar clientes");
    Console.WriteLine("2 - Listar clientes");
    Console.WriteLine("3 - Alterar cliente");
    Console.WriteLine("4 - Remover cliente");
    Console.WriteLine("5 - Sair");

    string opcao = (Console.ReadLine())!;

    switch (opcao)
    {
        case "1":
            Console.Write("Digite o código: ");
            string codigo = Console.ReadLine()!;
            int codigoConvertido = int.Parse(codigo);

            Console.Write("Digite o nome: ");
            string nome = Console.ReadLine()!;

            Console.Write("Digite o número: ");
            string numero = Console.ReadLine()!;

            Cliente cliente = new Cliente();
            cliente.Codigo = codigoConvertido;
            cliente.Nome = nome;
            cliente.Contato = numero;
            Armazenamento.Clientes.Add(cliente);
            Console.WriteLine("");
            Console.WriteLine("Cliente cadastrado com sucesso!");
            break;

        case "2":
            Console.WriteLine("==Lista de Clientes==");
            Console.WriteLine("");

            for (int i = 0; i < Armazenamento.Clientes.Count; i++)
            {
                Console.WriteLine($"Código: {Armazenamento.Clientes[i].Codigo}");
                Console.WriteLine($"Nome: {Armazenamento.Clientes[i].Nome}");
                Console.WriteLine($"Contato: {Armazenamento.Clientes[i].Contato}");
                Console.WriteLine("");
                Console.WriteLine("============");
                Console.WriteLine("");

            }

            break;

        case "3":
            Console.WriteLine("Insira o código do cliente que você quer alterar");
            int codigoProcurado = int.Parse(Console.ReadLine()!);

            foreach (Cliente clienteAtual in Armazenamento.Clientes)
            {
                if (clienteAtual.Codigo == codigoProcurado)
                {
                    Console.WriteLine("Informe o novo código: ");
                    int codigoNovo = int.Parse(Console.ReadLine()!);
                    clienteAtual.Codigo = codigoNovo;

                    Console.WriteLine("Informe o novo Nome: ");
                    string nomeNovo = Console.ReadLine()!;
                    clienteAtual.Nome = nomeNovo;

                    Console.WriteLine("Informe o novo número: ");
                    string numeroNovo = Console.ReadLine()!;
                    clienteAtual.Contato = numeroNovo;
                }
            }

            break;

        case "4":
            Console.WriteLine("Insira o código cliente para removê-lo.");
            codigoProcurado = int.Parse(Console.ReadLine()!);

            Cliente? clienteProcurado = null;

            foreach (Cliente clienteAtual in Armazenamento.Clientes)
            {
                if (clienteAtual.Codigo == codigoProcurado)
                {
                    clienteProcurado = clienteAtual;
                    break;
                }
            }
            if (clienteProcurado != null)
            {
                Armazenamento.Clientes.Remove(clienteProcurado);
                Console.WriteLine("Cliente removido com sucesso!");
            }

            else
            {
                Console.WriteLine("Cliente não encontrado.");
            }
            break;

        case "5":
            Console.WriteLine("Saindo...");
            return;

        default:
            Console.WriteLine("Opção Inválida");
            break;

    }
}