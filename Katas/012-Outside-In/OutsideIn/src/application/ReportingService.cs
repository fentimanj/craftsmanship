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

    public void PrintReport(Portfolio portfolio)
    {
        this.printer.PrintReport(portfolio.ToString());
    }
}