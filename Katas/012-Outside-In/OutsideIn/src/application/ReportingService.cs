namespace OutsideIn.src.application;

using domain;
using port;

internal class ReportingService
{
    private readonly IPrinter printer;

    public ReportingService(IPrinter printer)
    {
        this.printer = printer;
    }

    public void PrintReport(List<PortfolioLine> portfolio)
    {
        var headers = "company | shares | current price | current value | last operation\n";

        var rawReport = headers;

        foreach (var portfolioLine in portfolio)
        {
            rawReport += portfolioLine.ToString();
        }
        this.printer.PrintReport(rawReport);
    }
}