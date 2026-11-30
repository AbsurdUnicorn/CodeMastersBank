using static CodeMastersBank.User;

namespace CodeMastersBank;

public class Admin : User
{

    private List<User> _users;
    private BankAccountRegistry _bankAccountRegistry;

    private decimal _interestRate;
    
    public Admin(string username, string pincode, BankAccountRegistry bankAccountRegistry, List<User> users, decimal interestRate)
        :base(username, pincode)
    {
        _bankAccountRegistry = bankAccountRegistry;
        _users = users;
        _interestRate = interestRate;
    }
    public User AddUser()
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
        User user = new User(userUsername, newUserPincode);
    }
    public void AddCustomer()
    {
        AddUser();
        
        _users.Add(new Customer(userUsername, newUserPincode, _bankAccountRegistry, _users));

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
    private void AddAdmin()
    {

    }

    public void DeleteUser(User user)
        
    {
        

    }
    public void ViewAllUsers()
    {

    }
    public User FindUser(User user)
    {
        return user;
    }
}
