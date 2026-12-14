namespace OutsideIn.tests.Unit;

using Acceptance;
using Doubles;
using FluentAssertions;
using NSubstitute;
using src.application;
using src.application.port;
using src.domain;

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

    [Fact]
    public void StoreTransaction_WhenSellingShares()
    {
        var spyTransactionRepository = new SpyTransactionRepository();
        var dateProvider = Substitute.For<IProvideDate>();
        var transactionDate = new DateTime(2026, 12, 14);
        dateProvider.GetCurrentDate().Returns(transactionDate);
        var stockPorfolioService = new StockPortFolioService(spyTransactionRepository, dateProvider);
        
        // this.I_Sold_Shares(OldSchoolWaterfallSoftwareLimited, 500, new DateTime(2018, 12, 11));
        stockPorfolioService.SellShares(1000, "Old School Waterfall Software LTD");
        
        var receivedTransactions = spyTransactionRepository.GetAllTransactions();
        
        receivedTransactions.Count.Should().Be(1);
        var firstTransaction = receivedTransactions.First();
        
        var expectedTransaction = new Transaction(1000, "Old School Waterfall Software LTD", TransactionType.Sell,  transactionDate);
        expectedTransaction.Should().BeEquivalentTo(firstTransaction);
    }
}