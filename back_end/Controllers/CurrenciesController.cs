using back_end.Models;
using back_end.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace back_end.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("AllowSpecificOrigin")]
    public class CurrenciesController : ControllerBase 
    {
        ICurrenciesService _currencyService;
        public CurrenciesController(ICurrenciesService currencyService)
        {
            _currencyService = currencyService;
        }

        [HttpPost("clearConversionTable")]
        public async Task<IResult> DeleteConversionData ()
        {
            var result = await _currencyService.DeleteConversionData();
            return result;
        }


        [HttpPost("clearCurrencyTable")]
        public async Task<IResult> DeleteCurrencyData()
        {
            var result = await _currencyService.DeleteCurrencyData();
            return result;
        }


        [HttpPost("deleteCurrency")]
        public async Task<IResult> DeleteCurrency(string name)
        {
            var result = await _currencyService.DeleteCurrency(name);
            return result;
        }

        [HttpPost("addCurrency")]
        public async Task<IResult> AddCurrency(AddCurrencyRequest request)
        {
            var result = await _currencyService.AddCurrency(request.Name, request.Symbol, request.IsCrypto);
            return result;
        }

        [HttpGet("getAllCurrencies")]
        public async Task<List<Currency>> GetAllCurrencies()
        {
            var result = await _currencyService.GetAllCurrencies();
            return result;
        }

        [HttpGet("getCurrencies")]
        public async Task<List<string>> GetCurrencies()
        {
            var result = await _currencyService.GetCurrencies();
            return result;
        }


        [HttpGet("getCryptoCurrencies")]
        public async Task<List<string>> GetCryptoCurrencies()
        {
            var result = await _currencyService.GetCryptoCurrencies();
            return result;
        }

        [HttpGet("getAllConversions")]
        public async Task<List<Conversion>> GetAllConversions()
        {
            var result = await _currencyService.GetAllConversions();
            return result;
        }

        [HttpGet("getCurrencyConversions")]
        public async Task<List<Conversion>> GetCurrencyConversions(string date, bool isCrypto)
        {
            var result = await _currencyService.GetTypedConversions(date, isCrypto);
            return result;
        }

        [HttpGet("getAlfabankConversions")]
        public async Task<List<Conversion>> GetAlfaBankConversions()
        {
            var result = await _currencyService.GetAlfaBankConversions();   
            return result;
        }

        [HttpGet("getPopularCryptoConversions")]
        public async Task<List<Conversion>> GetPopularCryptoConversions()
        {
            var result = await _currencyService.GetPopularCryptoConversions();
            return result;
        }

        [HttpGet("getExchangeRate")]
        public async Task<List<ExchangeRate>> GetExchangeRate(string date)
        {
            var result = await _currencyService.GetExchangeRate(date);
            return result;
        }

        [HttpGet("getExchangeCryptoRate")]
        public async Task<List<ExchangeCryptoRate>> GetExchangeCryptoRate(string date)
        {
            var result = await _currencyService.GetExchangeCryptoRate(date);
            return result;
        }

        [HttpPost("updateAllData")]
        public async Task<IResult> UpdateData()
        {
            var result = await _currencyService.UpdateData();
            return result;
        }

        [HttpPost("updateConversions")]
        public async Task<IResult> UpdateConversions(string date)
        {
            var result = await _currencyService.UpdateConversions(date);
            return result;
        }

        [HttpPost("updateCryptoConversions")]
        public async Task<IResult> UpdateCryptoConversions()
        {
            var result = await _currencyService.UpdateCryptoConversion();
            return result;
        }

        [HttpPost("convert")]
        public async Task<decimal> ConvertCurrency(ConvertCurrencyRequest request)
        {
            var result = await _currencyService.ConvertCurrency(request.StartCurrencyName, request.TargetCurrencyName, request.Amount, request.Date);
            return result;
        }

        [HttpPost("getGraphPoints")]
        public async Task<GraphPoints> GetGraphPoints(string targetCurrencyName, string relativeCurrencyName)
        {
            var result = await _currencyService.GetGraphPoints(targetCurrencyName, relativeCurrencyName);
            return result;
        }

        [EnableCors("AllowAnonymousGetDataJson")]
        [HttpGet("getDataJson")]
        public async Task<IResult> GetDataJson(string date)
        {
            var result = await _currencyService.GetDataJson(date);
            return result;
        }

        [HttpGet("checkDateUpdate")]
        public async Task<bool> CheckDataUpdate()
        {
            var result = await _currencyService.CheckDataUpdate();
            return result;
        }

    }
}
