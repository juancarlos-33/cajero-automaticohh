
        double saldo = 1000; 
        int opcion = 0;

while (opcion != 4)
{
    Console.WriteLine("hola bro");
    Console.WriteLine("caejro automatico bro");
    Console.WriteLine("1. Consultar saldo");
    Console.WriteLine("2. Depositar dinero");
    Console.WriteLine("3. Retirar dinero");
    Console.WriteLine("4. Salir");
    Console.Write("Seleccione una opción: ");

    opcion = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine();

    switch (opcion)
    {
        case 1:
            Console.WriteLine("Su saldo actual es: $" + saldo);
            break;

        case 2:
            Console.Write("Ingrese la cantidad a depositar: ");
            double deposito = Convert.ToDouble(Console.ReadLine());

            if (deposito > 0)
            {
                saldo += deposito;
                Console.WriteLine("Depósito realizado con éxito.");
            }
            else
            {
                Console.WriteLine("Cantidad inválida.");
            }
            break;

        case 3:
            Console.Write("Ingrese la cantidad a retirar: ");
            double retiro = Convert.ToDouble(Console.ReadLine());

            if (retiro > saldo)
            {
                Console.WriteLine("Error: Saldo insuficiente.");
            }
            else if (retiro <= 0)
            {
                Console.WriteLine("Cantidad inválida.");
            }
            else
            {
                saldo -= retiro;
                Console.WriteLine("Retiro realizado con éxito.");
            }
            break;

        case 4:
            Console.WriteLine("Gracias por usar el cajero.");
            break;

        default:
            Console.WriteLine("Opción inválida. Intente nuevamente.");
            break;
    }
}

