namespace OutsideIn.tests.Doubles;

using src.application.port;
using src.domain;

public class SpyTransactionRepository : ITransactionRepository
{
    private readonly List<Transaction> transactions = [];

    public List<Transaction> GetAllTransactions()
    {
        return this.transactions.ToList();
    }

    public void AddTransaction(Transaction transaction)
    {
        this.transactions.Add(transaction);
    }
}