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

        var groupedTransactions = allTransactions.GroupBy(transaction => transaction.CompanyName);


        foreach (var group in groupedTransactions)
        {
            var companyName = group.Key;
            var sharePrice = sharePriceProvider.GetSharePrice(companyName);
            var totalShares = group.Sum(transaction =>
                transaction.TransactionType == TransactionType.Buy
                    ? transaction.NumberOfShares
                    : transaction.NumberOfShares * -1);
            var totalCurrentValue = totalShares * sharePrice;
            var lastOperation = group.OrderBy(transaction => transaction.TransactionDate).Last();
            var lastOperationString =
                $"{lastOperation.GetTransactionEvent()} {lastOperation.NumberOfShares} on {lastOperation.TransactionDate:dd/MM/yyyy}";

            var portfolioLine = new PortfolioLine(companyName, totalShares, sharePrice, totalCurrentValue,
                lastOperationString);
            portfolio.Add(portfolioLine);
        }

        this.reportingService.PrintReport(portfolio);
    }
}