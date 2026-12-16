namespace OutsideIn.src.application;

internal sealed record PortfolioLine(
    string transactionCompanyName,
    int transactionNumberOfShares,
    decimal sharePrice,
    decimal currentValue,
    string lastOperation)
{
    public override string ToString()
    {
        return $"{this.transactionCompanyName} | {this.transactionNumberOfShares} | ${this.sharePrice:N2} | ${this.currentValue:N2} | {this.lastOperation}\n";
    }
};