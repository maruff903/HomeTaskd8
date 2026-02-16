using task4;

public class BankAccount
{
    private int _accountId { get; set; }
    private decimal _balance { get; set; }
    public string _OwnerName { get; set; }
    private bool _isFrozen;


    public BankAccount(int accountId, decimal balance, string ownerName)
    {
        _accountId = accountId;
        _balance = balance;
        _OwnerName = ownerName;
        _isFrozen = false;
    }


    public void Deposit(decimal amount)
    {
        if (_isFrozen)
        {
            Console.WriteLine("Account is frozen. Cannot deposit.");
            return;
        }

        if (amount > 0)
            _balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        if (_isFrozen)
        {
            Console.WriteLine("Account is frozen. Cannot withdraw.");
            return;
        }

        if (amount > 0 && amount <= _balance)
            _balance -= amount;
        else
            Console.WriteLine("Insufficient funds.");
    }


    public void FreezeAccount()
    {
        _isFrozen = true;
    }


    public void UnfreezeAccount()
    {
        _isFrozen = false;
    }


    public decimal GetBalance()
    {
        return _balance;
    }
}