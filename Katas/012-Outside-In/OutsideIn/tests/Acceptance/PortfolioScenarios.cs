namespace OutsideIn.tests.Acceptance;

using FluentAssertions;
using NSubstitute;

public class PortfolioScenarios
{
    
    private const string OldSchoolWaterfallSoftwareLimited = "Old School Waterfall Software LTD";
    private const string CrafterMasterLimited = "Crafer Masters Limited";
    private const string XpPractitionersIncorporated = "XP Practitioners Incorporated";
    private static ITransactionRepository transactionRepository = new SpyTransactionRepository();
    private static IProvideDate dateProvider = Substitute.For<IProvideDate>();
    private readonly StockPortFolioService stockPortfolioService = new StockPortFolioService(transactionRepository, dateProvider);

    [Fact]
    public void Print_Portfolio_Criteria()
    {
        this.I_Bought_Shares(OldSchoolWaterfallSoftwareLimited, 1000, new DateTime(1990, 2, 14));
        this.I_Bought_Shares(CrafterMasterLimited, 400, new DateTime(2016, 6, 9));
        this.I_Bought_Shares(XpPractitionersIncorporated, 700, new DateTime(2018, 12, 10));
        this.I_Sold_Shares(OldSchoolWaterfallSoftwareLimited, 500, new DateTime(2018, 12, 11));
        this.Current_Share_Value_Of(OldSchoolWaterfallSoftwareLimited, 5.75m);
        this.Current_Share_Value_Of(CrafterMasterLimited, 17.25m);
        this.Current_Share_Value_Of(XpPractitionersIncorporated, 25.55m);

        this.I_Print_The_Portfolio();

        var expectedOutcome = "company | shares | current price | current value | last operation\n" +
                              "Old School Waterfall Software LTD | 500 | $5.75 | $2,875.00 | sold 500 on 11/12/2018\n" +
                              "Crafter Masters Limited | 400 | $17.25 | $6,900.00 | bought 400 on 09/06/2016\n" +
                              "XP Practitioners Incorporated | 700 | $25.55 | $17,885.00 | bought 700 on 10/12/2018";

        this.The_Outcome_Should_Be(expectedOutcome);
    }

    private void The_Outcome_Should_Be(string expectedOutcome)
    {
        throw new NotImplementedException();
    }

    private void I_Print_The_Portfolio()
    {
        throw new NotImplementedException();
    }

    private void Current_Share_Value_Of(string compaynName, decimal shareValue)
    {
        throw new NotImplementedException();
    }

    private void I_Sold_Shares(string companyName, int numberOfShares, DateTime transactionDate)
    {
        throw new NotImplementedException();
    }

    private void I_Bought_Shares(string companyName, int numberOfShares, DateTime transactionDate)
    {
        this.stockPortfolioService.BuyShares(numberOfShares, companyName);
    }
}

internal class StockPortFolioService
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
}

public interface IProvideDate
{
    DateTime GetCurrentDate();
}

public class StockPortFolioServiceShould
{
    [Fact]
    public void StoreTransaction_WhenBuyingShares()
    {
        var spyTransactionRepository = new SpyTransactionRepository();
        var dateProvider = Substitute.For<IProvideDate>();
        var transactionDate = new DateTime(2026, 12, 14);
        dateProvider.GetCurrentDate().Returns(transactionDate);
        var stockPortfolioService = new StockPortFolioService(spyTransactionRepository, dateProvider);
        
        stockPortfolioService.BuyShares(1000, "Old School Waterfall Software LTD");
        
        var receivedTransactions = spyTransactionRepository.GetAllTransactions();
        
        receivedTransactions.Count.Should().Be(1);
        var firstTransaction = receivedTransactions.First();
        
        var expectedTransaction = new Transaction(1000, "Old School Waterfall Software LTD", TransactionType.Buy,  transactionDate);

        expectedTransaction.Should().BeEquivalentTo(firstTransaction);
    }
}

public enum TransactionType
{
    Buy
}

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

public interface ITransactionRepository
{
    void AddTransaction(Transaction transaction);
}

public record Transaction (int NumberOfShares, string CompanyName, TransactionType TransactionType, DateTime date);