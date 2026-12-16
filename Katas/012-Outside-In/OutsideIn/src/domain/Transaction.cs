namespace OutsideIn.src.domain;

public record Transaction (int NumberOfShares, string CompanyName, TransactionType TransactionType, DateTime TransactionDate);