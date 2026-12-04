

namespace CodeMastersBank;

public class Admin : User
{

    private List<User> _users;
    private BankAccountRegistry _bankAccountRegistry;

    private decimal _interestRate;

    private Bank _bank;
    
    public Admin(string username, string pincode, BankAccountRegistry bankAccountRegistry, List<User> users, decimal interestRate, Bank bank)
        :base(username, pincode)
    {
        _bankAccountRegistry = bankAccountRegistry;
        _users = users;
        _interestRate = interestRate;
        _bank = bank;
    }

    public void AddCustomer()
    {
        string userUsername;

        Console.WriteLine("Skapa ny användare:\n");
        while (true)
        {

            Console.Write("Skriv in nytt användarnamn: ");

            userUsername = Console.ReadLine();

            bool usernameCheck = IfUsernameExists(userUsername);

            if (usernameCheck)
            {
                Console.WriteLine("Användarnamn Upptaget! Försök igen.");
            }
            else
            {
                break;
            }

        }



        string newUserPincode;

        while (true)
        {
            Console.Write("Skriv in pinkod: ");
            string userPincodeCheck1 = Console.ReadLine();

            Console.Write("Skriv in pinkoden igen: ");
            string userPincodeCheck2 = Console.ReadLine();

            if (userPincodeCheck1 != userPincodeCheck2)
            {
                Console.WriteLine("Pinkoderna matchade inte! ");
            }
            else
            {
                newUserPincode = userPincodeCheck2;
                Console.WriteLine("Användare skapad!\n");
                Console.WriteLine("Tryck ENTER för att fortstätta");
                Console.ReadKey();
                break;
            }
        }
        _users.Add(new Customer(userUsername, newUserPincode, _bankAccountRegistry, _interestRate, _bank));

    }
    
    private bool IfUsernameExists(string userUsername)
    {
        foreach(User u in _users)
        {
            if(u.Username == userUsername)
            {
                
                return true;
            }
            
        }
        return false;
    }
    public void AddAdmin()
    {
        string userUsername;

        Console.WriteLine("Skapa ny användare:\n");
        while (true)
        {

            Console.Write("Skriv in nytt användarnamn: ");

            userUsername = Console.ReadLine();

            bool usernameCheck = IfUsernameExists(userUsername);

            if (usernameCheck)
            {
                Console.WriteLine("Användarnamn Upptaget! Försök igen.");
            }
            else
            {
                break;
            }

        }



        string newUserPincode;

        while (true)
        {
            Console.Write("Skriv in pinkod: ");
            string userPincodeCheck1 = Console.ReadLine();

            Console.Write("Skriv in pinkoden igen: ");
            string userPincodeCheck2 = Console.ReadLine();

            if (userPincodeCheck1 != userPincodeCheck2)
            {
                Console.WriteLine("Pinkoderna matchade inte! ");
            }
            else
            {
                newUserPincode = userPincodeCheck2;
                Console.WriteLine("Användare skapad!\n");
                Console.WriteLine("Tryck ENTER för att fortstätta");
                Console.ReadKey();
                break;
            }
        }
        Admin admin = new Admin(userUsername, newUserPincode, _bankAccountRegistry, _users, _interestRate, _bank);
        _users.Add(admin);
    }

    public void DeleteUser()
        
    {
        Console.Clear();
        Console.WriteLine("--- Ta bort användare ---");
        Console.WriteLine();
        ViewAllUsers();

        while (true)
        {
            Console.Write("Ange User ID för användaren som ska tas bort: ");

            if (int.TryParse(Console.ReadLine(), out int userIdInput))
            {
                User? userToDelete = null;

                foreach (User u in _users)
                {
                    if (userIdInput == u.UserId)
                    {
                        userToDelete = u;
                        break;
                    }

                }
                if(userToDelete == null)
                {
                    Console.WriteLine("Det finns ingen användare med User ID du angav.");
                }
                else if (userToDelete.UserId == this.UserId)
                {
                    Console.WriteLine("Du kan inte ta bort samma adminkonto du är på.");

                }
                else
                {
                    Console.WriteLine($"Användare {userToDelete} har tagits bort");
                    _users.Remove(userToDelete);
                }

                break;
            }
            else
            {
                Console.WriteLine("Ogiltig siffra. Försök igen");
            }
        }

    }
    public void ViewAllUsers()
    {
        foreach(User u in _users)
        {
            Console.WriteLine(u);
        }
    }
    public User? FindUser()
    {
        Console.Write("Sök användare - Ange User ID: ");
        Console.WriteLine();
        Console.WriteLine("Eller tryck 0 för att avsluta ");
        int searchedUserId;


        while (true)
        {

            if (int.TryParse(Console.ReadLine(), out searchedUserId))
            {
                if(searchedUserId == 0)
                {
                    Console.WriteLine("Tryck ENTER för att avsluta");
                    Console.ReadKey();
                    return null;
                }
                foreach(User u in _users)
                {
                    if(searchedUserId == u.UserId)
                    {
                        Console.WriteLine(u);
                        
                        return u;
                        
                    }


                }
                Console.WriteLine("Användar ID kunde inte hittas. Försök igen.");
                
            }
            else
            {
                Console.WriteLine("Ogiltig inmatning, ange en siffra.");
                
            }
        }
        
    }
    public override string ToString()
    {
        return $"User ID: {UserId}\nAnvändarnamn: {Username}\nRoll: Admin\n";
    }
}
