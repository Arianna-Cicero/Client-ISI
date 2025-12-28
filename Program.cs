using Client;

string? token = null;

while (true)
{
    Console.WriteLine("\nSMART AIRPORT CLIENT");
    Console.WriteLine("1 - Login");
    Console.WriteLine("2 - Listar voos (requer login)");
    Console.WriteLine("0 - Sair");
    Console.Write("Opção: ");

    var option = Console.ReadLine();

    switch (option)
    {
        case "1":
            token = await AuthClient.Login();
            break;

        case "2":
            if (token == null)
            {
                Console.WriteLine("É necessário login primeiro.");
            }
            else
            {
                await FlightClient.ListFlights(token);
            }
            break;

        case "0":
            return;
    }
}
