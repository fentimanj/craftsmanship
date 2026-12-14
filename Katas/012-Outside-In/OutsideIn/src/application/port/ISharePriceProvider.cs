namespace OutsideIn.src.application.port;

public interface ISharePriceProvider
{
    decimal GetSharePrice(string companyName);
}