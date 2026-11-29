namespace CodeMastersBank;

public class Menu
{
    public void ShowLogo()
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(@"
                                _
  ____    _    _   _ _  __     | |
 | |_))  / \  | \ | | |/ /    / __)
 |  _ \ / _ \ |  \| | ' /     \__ \
 | |_) / ___ \| |\  |   \     (   /
 |____/_/   \_\_| \_|_|\_\     |_|
wwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwww

");
        Console.ResetColor();
    }

    public void ShowMainMenu(User user)
    {
        if (user is Admin)
        {
            ShowMessage($"\n=== ADMINMENY ({user.Username}) ===", ConsoleColor.Magenta);
            Console.WriteLine("1. Skapa ny kund");
            Console.WriteLine("2. Ta bort kund");
            Console.WriteLine("3. Uppdatera växelkurser");
        }
        else
        {
            ShowMessage($"\n=== KUNDMENY ({user.Username}) ===", ConsoleColor.Green);
            Console.WriteLine("1. Visa alla konton");
            Console.WriteLine("2. Visa ett konto");
            Console.WriteLine("3. Öppna nytt konto");
            Console.WriteLine("4. Öppna sparkonto");
            Console.WriteLine("5. Gör en överföring");
            Console.WriteLine("6. Ta ett lån");
            Console.WriteLine("7. Visa transaktionshistorik");
        }

        ShowMessage("0. Logga ut", ConsoleColor.Yellow);
    }

    public string ReadChoice()
    {
        Console.Write("> ");
        return Console.ReadLine()?.Trim() ?? "";
    }

    public void ShowMessage(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ResetColor();
    }

    public void Pause()
    {
        Console.WriteLine("\nTryck ENTER för att fortsätta...");
        Console.ReadLine();
        Console.Clear();
    }
}