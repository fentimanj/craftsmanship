namespace OutsideIn.src.application;

using domain;
using port;

public class StockPortFolioService(
    ITransactionRepository transactionRepository,
    IPrinter printer,
    ISharePriceProvider sharePriceProvider,
    IProvideDate dateProvider)
{
    private readonly ISharePriceProvider stubSharePriceProvider = sharePriceProvider;
    private readonly ReportingService reportingService = new ReportingService(printer);

    public void BuyShares(int numberOfShares, string companyName)
    {
        var currentDate = dateProvider.GetCurrentDate();
        
        var transaction = new Transaction(numberOfShares, companyName, TransactionType.Buy, currentDate);
        
        transactionRepository.AddTransaction(transaction);
    }

    public void SellShares(int numberOfShares, string companyName)
    {
       var currentDate = dateProvider.GetCurrentDate();
       
       var transaction = new Transaction(numberOfShares, companyName, TransactionType.Sell, currentDate);
       
       transactionRepository.AddTransaction(transaction);
    }

    public void PrintPortfolio()
    {
        var headers = "company | shares | current price | current value | last operation\n";
        
        this.reportingService.PrintReport(headers);
    }
}