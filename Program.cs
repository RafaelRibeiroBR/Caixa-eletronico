decimal saldo = 1000.00m;
bool continuar = true;
do
{
    Console.WriteLine("Bem-Vindo ao ~ WoodBank ~.");
    Console.WriteLine("Digite -1- para ler o saldo.");
    Console.WriteLine("Digite -2- para depositar dinheiro.");
    Console.WriteLine("Digite -3- para sacar dinheiro.");
    Console.WriteLine("Digite [sair].");

    string? opcao = Console.ReadLine();

    switch (opcao)
    {
        case "1":
            Console.WriteLine($"Seu saldo é: R${saldo}");
            break;
        case "2":
            Console.WriteLine("Digite o valor que deseja depositar:");
            int deposito = Convert.ToInt32(Console.ReadLine());
            saldo += deposito;
            if (deposito < 0)
            {
                Console.WriteLine("Você não pode depositar valores negativos.");
            }
            else
            {
                Console.WriteLine($"Seu novo saldo é: R${saldo}");
            }
            break;
        case "3":
            Console.WriteLine("Digite o valor que deseja sacar:");
            int saque = Convert.ToInt32(Console.ReadLine());
            if (saque <= saldo)
            {
                saldo -= saque;
                Console.WriteLine($"Seu novo saldo é: {saldo}");
            }
            else
            {
                Console.WriteLine("Você não tem dinheiro suficiente.");
            }
            break;
        case "sair":
            continuar = false;
            break;
    }

} while (continuar);