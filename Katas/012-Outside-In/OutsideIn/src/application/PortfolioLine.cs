namespace OutsideIn.src.application;

using domain;

internal sealed record PortfolioLine(
    decimal sharePrice,
    IGrouping<string, Transaction> transactionsByCompanyName)
{
    public override string ToString()
    {
        var totalShares = this.transactionsByCompanyName.Sum(transaction =>
            transaction.TransactionType == TransactionType.Buy
                ? transaction.NumberOfShares
                : transaction.NumberOfShares * -1);
        var totalCurrentValue = totalShares * sharePrice;
        
        var lastOperation = this.transactionsByCompanyName.OrderBy(transaction => transaction.TransactionDate).Last();
        var lastOperationString =
            $"{lastOperation.GetTransactionEvent()} {lastOperation.NumberOfShares} on {lastOperation.TransactionDate:dd/MM/yyyy}";

        return $"{this.transactionsByCompanyName.Key} | {totalShares:N0} | ${this.sharePrice:N2} | ${totalCurrentValue:N2} | {lastOperationString}\n";
    }
}