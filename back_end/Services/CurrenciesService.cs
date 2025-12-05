using back_end.Models;
using back_end.Repositories.Interfaces;
using back_end.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Npgsql.Replication;
using System.Globalization;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace back_end.Services
{
    public class CurrenciesService : ICurrenciesService
    {
        ICurrenciesRepository _currencyRepository;
        public CurrenciesService(ICurrenciesRepository currencyRepository)
        {
            _currencyRepository = currencyRepository;
        }

        public async Task<IResult> AddCurrency(string name, string symbol, bool isCrypto)
        {
            int id = _currencyRepository.GenerateCurrencyId();
            var currency = Currency.Create(id, name, symbol, isCrypto);
            var result = await _currencyRepository.AddNewCurrency(currency);
            return result;
        }

        public async Task<List<Currency>> GetAllCurrencies()
        {
            var result = await _currencyRepository.GetAllCurrencies();
            return result;
        }

        public async Task<List<string>> GetCurrencies()
        {
            var result = await _currencyRepository.GetCurrencies(false);
            return result;
        }

        public async Task<List<string>> GetCryptoCurrencies()
        {
            var result = await _currencyRepository.GetCurrencies(true);
            return result;
        }

        public async Task<List<Conversion>> GetAllConversions()
        {
            var result = await _currencyRepository.GetAllConversions();
            return result;
        }

        public async Task<List<Conversion>> GetTypedConversions(string date, bool isCrypto)
        {
            var result = await _currencyRepository.GetTypedConversions(date,isCrypto);
            return result;
        }

        public async Task<List<Conversion>> GetAlfaBankConversions()
        {
            var result = await _currencyRepository.AlfaBankRequest();
            if (result == null || !result.Any())
            {
                return new List<Conversion>();
            }
            var limitedResult = result.Take(3).ToList();
            return limitedResult;
        }

        public async Task<List<Conversion>> GetPopularCryptoConversions()
        {
            DateTime now = DateTime.Now;
            DateTime specificDate = new DateTime(now.Year, now.Month, now.Day, 23, 59, 59);

            string date = specificDate.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

            var conversions = await _currencyRepository.GetTypedConversions(date, true);

            var sortedAndLimitedConversions = conversions
              .OrderByDescending(c => c.Rate)
              .Take(3)
              .ToList();

            var result = await _currencyRepository.GetPopularCryptoConversions(date, sortedAndLimitedConversions);

            return result;
        }
        public async Task<List<ExchangeRate>> GetExchangeRate(string date)
        {
            var conversions = await _currencyRepository.GetTypedConversions(date, false);
            var result = await _currencyRepository.GetExchangeRate(conversions);
            return result;
        }

        public async Task<List<ExchangeCryptoRate>> GetExchangeCryptoRate(string date)
        {
            var result = await _currencyRepository.GetCryptoExchangeRate(date);
            return result;
        }

        public async Task<IResult> GetDataJson(string date)
        {
            var conversions = await _currencyRepository.GetTypedConversions(date, false);
            var exhangeRates = await _currencyRepository.GetExchangeRate(conversions);
            var exchangeCryptoRates = await _currencyRepository.GetCryptoExchangeRate(date);
            var result = await _currencyRepository.DataJson(exhangeRates, exchangeCryptoRates);
            return result;
        }

        public async Task<IResult> DeleteConversionData()
        {
            var result = await _currencyRepository.DeleteAllConversionData();
            return result;
        }

        public async Task<IResult> DeleteCurrencyData()
        {
            var result = await _currencyRepository.DeleteAllCurrencyData();
            return result;
        }

        public async Task<IResult> DeleteCurrency(string name)
        {
            var result = await _currencyRepository.DeleteCurrency(name);
            return result;
        }

        public async Task<IResult> UpdateData()
        {
            DateTime date = DateTime.Today;
            string today = date.ToString("yyyy-MM-dd");

            var result1 = await _currencyRepository.FreeApiRequest();
            var result2 = await _currencyRepository.NbrbRequest(today);
            var result3 = await _currencyRepository.CoincapRequest();

            if (result1 is NotFound || result2 is NotFound || result3 is NotFound)
            {
                return Results.NotFound();
            }

            return Results.Ok();
        }

        public async Task<IResult> UpdateConversions(string date)
        {
            var resultRequest = await _currencyRepository.NbrbRequest(date);
            var resultRequestFreeApi = await _currencyRepository.FreeApiRequest();
            if (resultRequest is Ok && resultRequestFreeApi is Ok)
            {
                return Results.Ok();
            }
            else
            {
                return Results.Problem();
            }
        }

        public async Task<IResult> UpdateCryptoConversion()
        {
            var result = await _currencyRepository.CoincapRequest();
            return result;
        }

        public async Task<decimal> ConvertCurrency(string startCurrencyName, string targetCurrencyName, decimal amount, string date)
        {
            var result = await _currencyRepository.ConvertCurrency(startCurrencyName, targetCurrencyName, amount, date);
            return result;
        }

        public async Task<GraphPoints> GetGraphPoints(string targetCurrencyName, string relativeCurrencyName)
        {
            var result = await _currencyRepository.CalculateStatistics(targetCurrencyName, relativeCurrencyName);
            return result;
        }

        public async Task<bool> CheckDataUpdate()
        {
            var result = await _currencyRepository.CheckDataUpdate();
            return result;
        }

    }
}
