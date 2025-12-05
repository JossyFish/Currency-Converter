using back_end.Models;

namespace back_end.Repositories.Interfaces
{
    public interface ICurrenciesRepository
    {
        int GenerateCurrencyId();
        Task<IResult> AddNewCurrency(Currency currency);
        Task<List<Currency>> GetAllCurrencies();
        Task<List<string>> GetCurrencies(bool isCrypto);
        Task<List<Conversion>> GetAllConversions();
        Task<List<Conversion>> GetTypedConversions(string date, bool isCrypto);
        Task<List<ExchangeRate>> GetExchangeRate(List<Conversion> conversions);
        Task<List<ExchangeCryptoRate>> GetCryptoExchangeRate(string date);
        Task<IResult> DeleteAllConversionData();
        Task<IResult> DeleteAllCurrencyData();
        Task<IResult> DeleteCurrency(string name);
        Task<IResult> CoincapRequest();
        Task<IResult> NbrbRequest(string date);
        Task<IResult> FreeApiRequest();
        Task<List<Conversion>> AlfaBankRequest();
        Task<decimal> ConvertCurrency(string startCurrencyName, string targetCurrencyName, decimal amount, string dateString);
        Task<List<Conversion>> GetPopularCryptoConversions(string date, List<Conversion> conversions);
        Task<GraphPoints> CalculateStatistics(string targetCurrencyName, string relativeCurrencyName);
        Task<IResult> DataJson(List<ExchangeRate> exchangeRates, List<ExchangeCryptoRate> exchangeCryptoRates);
        Task<bool> CheckDataUpdate();
    }
}