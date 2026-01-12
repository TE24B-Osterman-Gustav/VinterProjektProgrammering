// Starta spelet
// Sätt i startvärden

// While-loop medans spelarn lever:
// Visar status
// Visar val
// Tar emot val
// Kör en viss kod baserat på val
// Uppdatera värden
// Se till att spelaren lever så att loopen fortsätter

// Om spelaren är död visas "Game Over"

StartSpel();
static void StartSpel()
{
    int hälsa = 100;
    int hunger = 0;
    int värme = 100;
    int runda = 1;

    Console.WriteLine("Vinteröverlevnad");
    Console.WriteLine("Du är vilse i kylan. Överlev så länge du kan!");

    while (hälsa > 0)
    {
        Console.WriteLine($"---Runda {runda}---\n");

        Console.WriteLine($"Hälsa: {hälsa}");
        Console.WriteLine($"Hunger: {hunger}");
        Console.WriteLine($"Värme: {värme}\n");

        int val = LäsVal();
        UtförVal(val, ref hälsa, ref hunger, ref värme);
        UppdateraStatus(ref hälsa, ref hunger, ref värme);

        runda++;
        Console.WriteLine("Tryck på valfri tangent för nästa runda!\n");
        Console.ReadKey();
    }

    Console.WriteLine("---GAME OVER---\n");
    Console.WriteLine($"Du överlevde {runda - 1} rundor.");
    Console.ReadLine();
}

static int LäsVal()
{
    Console.WriteLine("Vad vill du göra?");
    Console.WriteLine("1. Leta efter mat (minska hunger)");
    Console.WriteLine("2. Samla ved (öka värme)");
    Console.WriteLine("3. Val (öka hälsa)");
    Console.Write("Val: ");

    string? input = Console.ReadLine();

    if (input is null)
    {
        Console.WriteLine("Ingen input mottogs.");
        return 0;
    }

    if (int.TryParse(input, out int val))
    {
        return val;
    }

    Console.WriteLine("Ogilitig input. Ange en siffra.");
    return 0;
}

static void UtförVal(int val, ref int hälsa, ref int hunger, ref int värme)
{
    if (val == 1)
    {
        Console.WriteLine("Du letar efter mat... \n");
        hunger -= 15;
        if (hunger < 0) hunger = 0;
        {
            värme -= 10;
        }
    }
    else if (val == 2)
    {
        Console.WriteLine("Du samlar ved och gör upp eld...\n");
        värme += 20;
    }

    else if (val == 3)
    {
        Console.WriteLine("Du vilar en stund...\n");
        hälsa += 5;
    }
    else
    {
        Console.WriteLine("Du gör inget den här rundan...\n");
    }
}

static void UppdateraStatus(ref int hälsa, ref int hunger, ref int värme)
{
    hunger += 10;
    värme -= 10;

    if(hunger >= 100)
    {
        Console.WriteLine("Du svälter!\n");
        hälsa -= 20;
    }

    if(värme <= 0)
    {
        Console.WriteLine("Du fryser!\n");
        hälsa -= 20;
    }
    if(hälsa > 100)
    {
       hälsa = 100;

    }
}
