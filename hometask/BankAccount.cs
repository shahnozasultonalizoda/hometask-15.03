namespace hometask;

public class BankAccount
{
    private int accountId;
    private decimal balance;
    public string OwnerName {get; set;} ="";
    private bool isFrozen;

    public BankAccount(int accountId,decimal balance,string ownerName)
    {
        if(balance < 0)
        {
            System.Console.WriteLine("balance nametavonad az 0 kam boshad");
        }
        this.accountId = accountId;
        this.balance = balance;
        OwnerName = ownerName;
    }

    public void Deposit(decimal amount)
    {
        if (isFrozen)
        {
            System.Console.WriteLine("account is freezing");
            return;
        }
        if(amount <= 0)
        {
            System.Console.WriteLine("Сумма должна быть положительной");
        }
        balance = balance + amount;
    }

    public void Withdraw(decimal amount)
    {
        if (isFrozen)
        {
            System.Console.WriteLine("account is freezing");
            return;
        }

        if(amount <= 0)
        {
            System.Console.WriteLine("Сумма должна быть положительной");
        }

        if(amount > balance)
        {
            System.Console.WriteLine("Недостаточно средств");
        }
        else balance = balance - amount;
    }

    public void FreezeAccount()
{
    isFrozen = true;
}

public void UnfreezeAccount()
{
    isFrozen = false;
}
}
