namespace OutsideIn.src.application;

using port;

internal class ReportingService
{
    private readonly IPrinter printer;

    public ReportingService(IPrinter printer)
    {
        this.printer = printer;
    }

    public void PrintReport(string rawReport)
    {
        this.printer.PrintReport(rawReport);
    }
}