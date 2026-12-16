namespace OutsideIn.src.application;

using domain;

internal sealed class Portfolio
{
    private readonly List<PortfolioLine> portfolioLines;

    public Portfolio(List<IGrouping<string, Transaction>> groupedTransactions,
        Dictionary<string, decimal> companyNameToSharePrice)
    {
        this.portfolioLines = [];

        foreach (var transactionsByCompanyName in groupedTransactions)
        {
            var companyName = transactionsByCompanyName.Key;
            var sharePrice = companyNameToSharePrice[companyName];
            var portfolioLine = new PortfolioLine(sharePrice, transactionsByCompanyName);
            this.portfolioLines.Add(portfolioLine);
        }
    }

    public override string ToString()
    {
        const string headers = "company | shares | current price | current value | last operation\n";

        var rawReport = headers;

        foreach (var portfolioLine in this.portfolioLines)
        {
            rawReport += portfolioLine.ToString();
        }

        return rawReport;
    }
}