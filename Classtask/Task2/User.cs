namespace Task2;

public class User
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string UserName { get; set; } = "";
    private string Password { get; set; } = "";

    public User(string firsname, string lastname, string username, string password)
    {
        FirstName = firsname;
        LastName = lastname;
        UserName = username;
        Password = password;
    }

    public void GetInfo()
    {
        Console.WriteLine($"{FirstName} {LastName} {UserName} {Password}");
    }

    public bool Login(string username, string password)
    {
        if (UserName == username && Password == password)
        {
            return true;
        }
        return false;
    }

}

