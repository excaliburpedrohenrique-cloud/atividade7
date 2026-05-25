    //Código sem utilização de métodos
    
    Console.WriteLine("Digite o primeiro número:");
    double numero1 = double.Parse(Console.ReadLine());

    Console.WriteLine("Digite o segundo número:");
    double numero2 = double.Parse(Console.ReadLine());

    Console.WriteLine("Escolha a operação:");
    Console.WriteLine("1 - Soma");
    Console.WriteLine("2 - Subtração");
    Console.WriteLine("3 - Multiplicação");
    Console.WriteLine("4 - Divisão");

    int opcao = int.Parse(Console.ReadLine());

    if (opcao == 1)
    {
        Console.WriteLine($"Resultado: {numero1 + numero2}");
    }
    else if (opcao == 2)
    {
        Console.WriteLine($"Resultado: {numero1 - numero2}");
    }
    else if (opcao == 3)
    {
        Console.WriteLine($"Resultado: {numero1 * numero2}");
    }
    else if (opcao == 4)
    {
        Console.WriteLine($"Resultado: {numero1 / numero2}");
    }
