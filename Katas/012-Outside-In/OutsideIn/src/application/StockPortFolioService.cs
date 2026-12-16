namespace OutsideIn.src.application;

using domain;
using port;

public class StockPortFolioService(
    ITransactionRepository transactionRepository,
    IPrinter printer,
    ISharePriceProvider sharePriceProvider,
    IProvideDate dateProvider)
{
    private readonly ReportingService reportingService = new(printer);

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
        var allTransactions = transactionRepository.GetAllTransactions();

        var portfolio = new List<PortfolioLine>();

        List<IGrouping<string, Transaction>> groupedTransactions = allTransactions.GroupBy(transaction => transaction.CompanyName).ToList();

        var companyNameToSharePrice = new Dictionary<string, decimal>();
        
        foreach (var companyName in groupedTransactions.Select(g => g.Key))
        {
            companyNameToSharePrice[companyName] = sharePriceProvider.GetSharePrice(companyName);
        }

        var newPortfolio = new Portfolio(groupedTransactions, companyNameToSharePrice);

        this.reportingService.PrintReport(newPortfolio);
    }
}