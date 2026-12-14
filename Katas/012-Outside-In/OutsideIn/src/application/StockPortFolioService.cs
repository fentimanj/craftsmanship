namespace OutsideIn.src.application;

using domain;
using port;

public class StockPortFolioService
{
    private readonly ITransactionRepository transactionRepository;
    private readonly IProvideDate dateProvider;

    public StockPortFolioService(ITransactionRepository transactionRepository, IProvideDate dateProvider)
    {
        this.transactionRepository = transactionRepository;
        this.dateProvider = dateProvider;
    }


    public void BuyShares(int numberOfShares, string companyName)
    {
        var currentDate = this.dateProvider.GetCurrentDate();
        
        var transaction = new Transaction(numberOfShares, companyName, TransactionType.Buy, currentDate);
        
        this.transactionRepository.AddTransaction(transaction);
    }

    public void SellShares(int numberOfShares, string companyName)
    {
       var currentDate = this.dateProvider.GetCurrentDate();
       
       var transaction = new Transaction(numberOfShares, companyName, TransactionType.Sell, currentDate);
       
       this.transactionRepository.AddTransaction(transaction);
    }

    public void PrintPortfolio()
    {
       //TODO:  For next lesson
    }
}