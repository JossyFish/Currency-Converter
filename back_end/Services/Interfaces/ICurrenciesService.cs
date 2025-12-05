using back_end.Models;

namespace back_end.Services.Interfaces
{
    public interface ICurrenciesService
    {
        Task<IResult> AddCurrency(string name, string symbol, bool isCrypto);
        Task<List<Currency>> GetAllCurrencies();
        Task<List<string>> GetCurrencies();
        Task<List<string>> GetCryptoCurrencies();
        Task<List<Conversion>> GetAllConversions();
        Task<List<Conversion>> GetTypedConversions(string date, bool isCrypto);
        Task<List<Conversion>> GetAlfaBankConversions();
        Task<List<Conversion>> GetPopularCryptoConversions();
        Task<List<ExchangeRate>> GetExchangeRate(string date);
        Task<List<ExchangeCryptoRate>> GetExchangeCryptoRate(string date);
        Task<IResult> GetDataJson(string date);
        Task<IResult> DeleteConversionData();
        Task<IResult> DeleteCurrencyData();
        Task<IResult> DeleteCurrency(string name);
        Task<IResult> UpdateData();
        Task<IResult> UpdateConversions(string date);
        Task<IResult> UpdateCryptoConversion();
        Task<decimal> ConvertCurrency(string startCurrencyName, string targetCurrencyName, decimal amount, string date);
        Task<GraphPoints> GetGraphPoints(string targetCurrencyName, string relativeCurrencyName);
        Task<bool> CheckDataUpdate();
    }
}