namespace CodeMastersBank;

public class Menu
{
    //Customer logo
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

    //Admin logo
    public void ShowAdminLogo()
    {
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine(@"
                                           _
  ____    _    _   _ _  __      _         | |
 | |_))  / \  | \ | | |/ /     / \       / __)
 |  _ \ / _ \ |  \| | ' /     / _ \      \__ \
 | |_) / ___ \| |\  |   \    / ___ \     (   /
 |____/_/   \_\_| \_|_|\_\  /_/   \_\     |_|
wwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwww

");
        Console.ResetColor();
    }

    // Shows the correct menu depending on which type of user is logged in
    public void ShowMainMenu(User user)
    {
        if (user is Customer customer)
        {
            CustomerMenu(customer);
        }
        else if (user is Admin admin)
        {
            AdminMenu(admin);
        }

        ShowMessage("0. Logga ut", ConsoleColor.Yellow);
    }

    // Menu Customer
    private void CustomerMenu(Customer customer)
    {
        ShowLogo();
        ShowMessage($"\n=== KUNDMENY ({customer.Username}) ===", ConsoleColor.Green);
        Console.WriteLine("1. Visa alla konton");
        Console.WriteLine("2. Visa ett konto");
        Console.WriteLine("3. Öppna nytt konto");
        Console.WriteLine("4. Öppna sparkonto");
        Console.WriteLine("5. Gör en överföring");
        Console.WriteLine("6. Ta ett lån");
        Console.WriteLine("7. Visa transaktionshistorik");
        Console.WriteLine("8. Sätt in pengar");
        Console.WriteLine("9. Ta ut pengar");
    }

    // Menu Admin
    private void AdminMenu(Admin admin)
    {
        ShowAdminLogo();
        ShowMessage($"\n=== ADMINMENY ({admin.Username}) ===", ConsoleColor.Magenta);
        Console.WriteLine("1. Skapa ny kund");
        Console.WriteLine("2. Skapa ny admin");
        Console.WriteLine("3. Ta bort användare");
        Console.WriteLine("4. Uppdatera växelkurser");
        Console.WriteLine("5. Visa alla användare");
        Console.WriteLine("6. Sök användare med User ID");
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