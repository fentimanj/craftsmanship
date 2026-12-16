namespace OutsideIn.src.application.port;

using domain;

public interface ITransactionRepository
{
    void AddTransaction(Transaction transaction);
    List<Transaction> GetAllTransactions();
}