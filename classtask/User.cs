namespace classtask;

public class User
{
    public string FirstName { get; set; } = "";
    public string LasstNam { get; set; } = "";
    public string UserName { get; set; } = "";
    public string Password { get; set; } = "";
    public User(string firstName, string lastName, string userName, string password)
    {
        FirstName = firstName;
        LasstNam = lastName;
        UserName = userName;
        Password = password;
    }

    public void GetInfo()
    {
        System.Console.WriteLine($"FirsName :{FirstName} \n LastName : {LasstNam} ");
    }

    public void Login(string userName, string password)
    {
        if(UserName == userName && Password == password)
        {
            System.Console.WriteLine($"Login successful! Welcome, Mr./Ms. {FirstName} {LasstNam}");
        }
        else System.Console.WriteLine("Login failed!");
    }
}
