namespace OutsideIn.tests.Acceptance;

using Doubles;
using NSubstitute;
using src.application;
using src.application.port;

public class PortfolioScenarios
{
    
    private const string OldSchoolWaterfallSoftwareLimited = "Old School Waterfall Software LTD";
    private const string CrafterMasterLimited = "Crafer Masters Limited";
    private const string XpPractitionersIncorporated = "XP Practitioners Incorporated";
    private readonly ITransactionRepository transactionRepository = new SpyTransactionRepository();
    private readonly IProvideDate stubDateProvider = Substitute.For<IProvideDate>();
    private readonly ISharePriceProvider stubSharePriceProvider = Substitute.For<ISharePriceProvider>();
    private readonly IPrinter mockPrinter = Substitute.For<IPrinter>();
    private readonly StockPortFolioService stockPortfolioService;

    public PortfolioScenarios()
    {
        this.stockPortfolioService = new StockPortFolioService(
            this.transactionRepository,
            this.mockPrinter,
            this.stubSharePriceProvider,
            this.stubDateProvider);
    }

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

    private void I_Bought_Shares(string companyName, int numberOfShares, DateTime transactionDate)
    {
        this.stubDateProvider.GetCurrentDate().Returns(transactionDate);
        this.stockPortfolioService.BuyShares(numberOfShares, companyName);
    }

    private void I_Sold_Shares(string companyName, int numberOfShares, DateTime transactionDate)
    {
        this.stubDateProvider.GetCurrentDate().Returns(transactionDate);
        this.stockPortfolioService.SellShares(numberOfShares, companyName);
    }

    private void Current_Share_Value_Of(string companyName, decimal shareValue)
    {
        this.stubSharePriceProvider.GetSharePrice(companyName).Returns(shareValue);
    }

    private void I_Print_The_Portfolio()
    {
        this.stockPortfolioService.PrintPortfolio();
    }

    private void The_Outcome_Should_Be(string expectedOutcome)
    {
        this.mockPrinter.Received().PrintReport(expectedOutcome);
    }
}