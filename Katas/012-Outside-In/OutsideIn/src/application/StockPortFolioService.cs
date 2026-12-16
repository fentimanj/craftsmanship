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

        //For each company get current share price
        foreach (var transaction in allTransactions)
        {
            var sharePrice = sharePriceProvider.GetSharePrice(transaction.CompanyName);
            var currentValue = sharePrice * transaction.NumberOfShares;
            var lastOperation =
                $"sold {transaction.NumberOfShares} on {transaction.TransactionDate:dd/MM/yyyy}";
            
            var portfolioLine = new PortfolioLine(transaction.CompanyName, transaction.NumberOfShares, sharePrice,
                currentValue, lastOperation);
            portfolio.Add(portfolioLine);
        }
        
        this.reportingService.PrintReport(portfolio);
    }
}

public record PortfolioLine(
    string transactionCompanyName,
    int transactionNumberOfShares,
    decimal sharePrice,
    decimal currentValue,
    string lastOperation);