namespace OutsideIn.src.application;

internal sealed record PortfolioLine(
    string companyName,
    int totalNumberOfShares,
    decimal sharePrice,
    decimal currentValue,
    string lastOperation)
{
    public override string ToString()
    {
        return $"{this.companyName} | {this.totalNumberOfShares:N0} | ${this.sharePrice:N2} | ${this.currentValue:N2} | {this.lastOperation}\n";
    }
};