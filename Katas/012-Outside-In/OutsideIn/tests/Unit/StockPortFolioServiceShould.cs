namespace OutsideIn.tests.Unit;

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
        var stubDateProvider = Substitute.For<IProvideDate>();
        var transactionDate = new DateTime(2026, 12, 14);
        stubDateProvider.GetCurrentDate().Returns(transactionDate);
        var stubPrinter =  Substitute.For<IPrinter>();
        var stubSharePriceProvider = Substitute.For<ISharePriceProvider>();
        var stockPortFolioService = new StockPortFolioService(spyTransactionRepository, stubPrinter, stubSharePriceProvider, stubDateProvider);

        stockPortFolioService.BuyShares(1000, "Old School Waterfall Software LTD");
        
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
        var stubDateProvider = Substitute.For<IProvideDate>();
        var transactionDate = new DateTime(2026, 12, 14);
        stubDateProvider.GetCurrentDate().Returns(transactionDate);
        var stubPrinter =  Substitute.For<IPrinter>();
        var stubSharePriceProvider = Substitute.For<ISharePriceProvider>();
        var stockPortFolioService = new StockPortFolioService(spyTransactionRepository, stubPrinter, stubSharePriceProvider, stubDateProvider);
        
        stockPortFolioService.SellShares(1000, "Old School Waterfall Software LTD");
        
        var receivedTransactions = spyTransactionRepository.GetAllTransactions();
        
        receivedTransactions.Count.Should().Be(1);
        var firstTransaction = receivedTransactions.First();
        
        var expectedTransaction = new Transaction(1000, "Old School Waterfall Software LTD", TransactionType.Sell,  transactionDate);
        expectedTransaction.Should().BeEquivalentTo(firstTransaction);
    }

    [Fact]
    public void X()
    {
        var spyTransactionRepository = new SpyTransactionRepository();
        var stubDateProvider = Substitute.For<IProvideDate>();
        var mockPrinter =  Substitute.For<IPrinter>();
        var stubSharePriceProvider = Substitute.For<ISharePriceProvider>();
        var stockPortFolioService = new StockPortFolioService(spyTransactionRepository, mockPrinter, stubSharePriceProvider, stubDateProvider);
       
        stockPortFolioService.PrintPortfolio();
        
        var rawReport = "company | shares | current price | current value | last operation\n";
        mockPrinter.Received().PrintReport(rawReport);
    }
    
    
}