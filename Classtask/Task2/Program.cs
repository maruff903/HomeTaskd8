
using Task2;

var user1 = new User("Ali", "Saidov", "SaidAli", "1234");
var user2 = new User("Ali", "Saidov", "SaidAli", "1234");
var user3 = new User("Ali", "Saidov", "SaidAli", "1234");
var user4 = new User("Ali", "Saidov", "SaidAli", "1234");
var user5 = new User("Ali", "Saidov", "SaidAli", "1234");
User[] users = { user1, user2, user3, user4, user5 };


System.Console.WriteLine("Enter username: ");
string username2 = Console.ReadLine();
System.Console.Write("Enter password: ");
string password2 = Console.ReadLine();
var res = false;
foreach (var user in users)
{

    if (user.Login(username2, password2))
    {
        res = true;
        break;
    }
}
if (res == true) System.Console.WriteLine("welcome");
else System.Console.WriteLine("failed");
