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
    public void PrintOnlyHead_WhenPrintingPortfolio_GivenNoTransactions()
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
    
    [Fact]
    public void PrintHeaderAndOneBuyTransaction_whenPrintingPortfolio_GivenTransactions()
    {
        var spyTransactionRepository = new SpyTransactionRepository();
        var stubDateProvider = Substitute.For<IProvideDate>();
        var transactionDate = new DateTime(2018, 12, 11);
        stubDateProvider.GetCurrentDate().Returns(transactionDate);
        var mockPrinter =  Substitute.For<IPrinter>();
        var stubSharePriceProvider = Substitute.For<ISharePriceProvider>();
        stubSharePriceProvider.GetSharePrice("Old School Waterfall Software LTD").Returns(5.75m);
        var stockPortFolioService = new StockPortFolioService(spyTransactionRepository, mockPrinter, stubSharePriceProvider, stubDateProvider);

        stockPortFolioService.BuyShares(500, "Old School Waterfall Software LTD");
        stockPortFolioService.PrintPortfolio();

        var rawTransactions = "company | shares | current price | current value | last operation\n" +
                              "Old School Waterfall Software LTD | 500 | $5.75 | $2,875.00 | bought 500 on 11/12/2018\n";
        mockPrinter.Received().PrintReport(rawTransactions);
    }
    
    [Fact]
    public void PrintHeaderAndTwoTransactions_whenPrintingPortfolio_GivenTransactions()
    {
        var spyTransactionRepository = new SpyTransactionRepository();
        var stubDateProvider = Substitute.For<IProvideDate>();
        var transactionDate = new DateTime(2018, 12, 11);
        stubDateProvider.GetCurrentDate().Returns(transactionDate);
        var mockPrinter =  Substitute.For<IPrinter>();
        var stubSharePriceProvider = Substitute.For<ISharePriceProvider>();
        stubSharePriceProvider.GetSharePrice("Old School Waterfall Software LTD").Returns(5.75m);
        var stockPortFolioService = new StockPortFolioService(spyTransactionRepository, mockPrinter, stubSharePriceProvider, stubDateProvider);

        stockPortFolioService.BuyShares(2000, "Old School Waterfall Software LTD");
        stockPortFolioService.SellShares(1000, "Old School Waterfall Software LTD");
        stockPortFolioService.PrintPortfolio();

        var rawTransactions = "company | shares | current price | current value | last operation\n" +
                              "Old School Waterfall Software LTD | 1,000 | $5.75 | $5,750.00 | sold 1000 on 11/12/2018\n";
        mockPrinter.Received().PrintReport(rawTransactions);
    }
    
    
}