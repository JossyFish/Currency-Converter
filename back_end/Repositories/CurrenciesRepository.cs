using back_end.Data;
using back_end.Entities;
using back_end.Models;
using back_end.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using Newtonsoft.Json;
using back_end.Models.Parsers;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure.Internal;
using Microsoft.AspNetCore.Http;
using System.Globalization;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using Microsoft.AspNetCore.Mvc;
using System;

namespace back_end.Repositories
{
    public class CurrenciesRepository : ICurrenciesRepository
    {
        private CurrencyDBContext _context;
        private IConfiguration _configuration;
        public CurrenciesRepository(CurrencyDBContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public int GenerateCurrencyId()
        {
            return _context.Currencies.Any() ? _context.Currencies.Max(x => x.Id) + 1 : 1;
        }

        public async Task<IResult> AddNewCurrency(Currency currency)
        {
            var currencyEntity = new CurrencyEntity()
            {
                Id = currency.Id,
                Name = currency.Name,
                Symbol = currency.Symbol,
                IsCrypto = currency.IsCrypto
            };

            await _context.Currencies.AddAsync(currencyEntity);
            await _context.SaveChangesAsync();
            return Results.Ok();
        }

        public async Task<List<Currency>> GetAllCurrencies()
        {
            var currencyEntities = await _context.Set<CurrencyEntity>().ToListAsync();

            return currencyEntities.Select(entity =>
                Currency.Create(entity.Id, entity.Name, entity.Symbol, entity.IsCrypto)).ToList();
        }

        public async Task<List<string>> GetCurrencies(bool isCrypto)
        {
            return await _context.Currencies
                .Where(c => isCrypto ? c.IsCrypto : !c.IsCrypto)
                .Select(c => c.Name)
                .AsNoTracking()
                .ToListAsync();
        }


        public async Task<List<Conversion>> GetAllConversions()
        {
            var conversions = await _context.Conversions
               .Include(c => c.StartCurrency)
               .Include(c => c.TargetCurrency)
               .Select(c => new
               {
                   c.Id,
                   StartCurrencyName = c.StartCurrency.Name,
                   TargetCurrencyName = c.TargetCurrency.Name,
                   c.Rate,
                   c.ConversionDate,
                   c.DataSource
               })
               .ToListAsync();

            return conversions.Select(c => Conversion.Create(
                c.Id,
                c.StartCurrencyName,
                c.TargetCurrencyName,
                c.Rate,
                TimeZoneInfo.ConvertTimeFromUtc(c.ConversionDate, TimeZoneInfo.FindSystemTimeZoneById("Russian Standard Time")), 
                c.DataSource
            )).ToList();
        }

            public async Task<List<Conversion>> GetTypedConversions(string date, bool isCrypto)
           {
            DateTime targetDate;
            if (!DateTime.TryParse(date, out targetDate))
            {
                return new List<Conversion>();
            }

            var conversions = await _context.Conversions
                 .Include(c => c.StartCurrency)
                 .Include(c => c.TargetCurrency)
                 .Where(c => isCrypto ? (c.StartCurrency.IsCrypto || c.TargetCurrency.IsCrypto) : (!c.StartCurrency.IsCrypto && !c.TargetCurrency.IsCrypto))
                 .OrderByDescending(c => c.ConversionDate) 
                 .ToListAsync();

            var filteredConversions = conversions
                .Where(c => c.ConversionDate <= targetDate)
                .DistinctBy(c => new { c.StartCurrencyId, c.TargetCurrencyId })
                .Take(isCrypto ? 15 : 36)
                .Select(c => Conversion.Create(
                    c.Id,
                    c.StartCurrency.Name,
                    c.TargetCurrency.Name,
                    c.Rate,
                    TimeZoneInfo.ConvertTimeFromUtc(c.ConversionDate, TimeZoneInfo.FindSystemTimeZoneById("Russian Standard Time")),
                    c.DataSource
                ))
                .ToList();


            return filteredConversions;
        }

        public async Task<List<ExchangeRate>> GetExchangeRate(List<Conversion> conversions)
        {
            var result = new List<ExchangeRate>();
            DateTime date = DateTime.Today;

            var groupedConversions = conversions.GroupBy(c => new { c.StartCurrencyName}).ToList();

            foreach (var group in groupedConversions)
            {
                var exchangeRate = new ExchangeRate
                {
                    Date = null,
                    BaseCurrancyName = group.Key.StartCurrencyName,
                    conversions = new Dictionary<string, decimal>()
                };

                foreach (var conversion in group)
                {
                    exchangeRate.conversions[conversion.TargetCurrencyName] = conversion.Rate;
                    exchangeRate.Date = conversion.ConversionDate.ToString("yyyy-MM-dd");
                    date = conversion.ConversionDate;
                }

                if (exchangeRate.BaseCurrancyName != "BYN")
                {
                    var bynCurrency = await _context.Currencies.FirstOrDefaultAsync(c => c.Name == "BYN");

                    var currency = await _context.Currencies.FirstOrDefaultAsync(c => c.Name == exchangeRate.BaseCurrancyName);

                    decimal conversionRate = await FindRate(bynCurrency, currency, date);

                    exchangeRate.conversions["BYN"] = 1 / conversionRate;
                }

                result.Add(exchangeRate);
            }

            return result;

        }

        public async Task<List<ExchangeCryptoRate>> GetCryptoExchangeRate(string date)
        {
            DateTime targetDate;
            if (!DateTime.TryParse(date, out targetDate))
            {
                return new List<ExchangeCryptoRate>();
            }

            var initialQuery = _context.Conversions
                .Include(c => c.StartCurrency)
                .Include(c => c.TargetCurrency)
                .Where(c => c.StartCurrency.IsCrypto || c.TargetCurrency.IsCrypto)
                .Where(c => c.ConversionDate.ToUniversalTime() <= targetDate.ToUniversalTime()) 
                .GroupBy(c => new { c.StartCurrencyId, c.TargetCurrencyId })
                .Select(g => g.OrderByDescending(c => c.ConversionDate.ToUniversalTime()).FirstOrDefault()) 
                .Take(15)
                .ToListAsync();

            var conversions = await initialQuery;

            var exchangeRates = new List<ExchangeCryptoRate>();

            foreach (var c in conversions)
            {
                var (difference, previousDate) = await CalculateDifferenceAndDate(c);
                exchangeRates.Add(new ExchangeCryptoRate
                {
                    BaseCurrancyName = c.StartCurrency.Name,
                    Date = c.ConversionDate.ToUniversalTime().ToString("yyyy-MM-dd"),
                    Symbol = $"{c.StartCurrency.Symbol}",
                    Rate = c.Rate,
                    Difference = difference,
                    PreviousDate = previousDate?.ToString("yyyy-MM-dd")
                });
            }


            return exchangeRates.ToList();


        }

        private async Task<(string difference, DateTime? previousDate)> CalculateDifferenceAndDate(ConversionEntity currentConversion)
        {
            var previousConversion = await _context.Conversions
                .Where(c =>
                    c.StartCurrencyId == currentConversion.StartCurrencyId &&
                    c.TargetCurrencyId == currentConversion.TargetCurrencyId &&
                    c.ConversionDate.ToUniversalTime() < currentConversion.ConversionDate.ToUniversalTime())
                .OrderByDescending(c => c.ConversionDate)
                .FirstOrDefaultAsync();

            if (previousConversion != null)
            {
                decimal difference = currentConversion.Rate - previousConversion.Rate;
                decimal percentageChange;

                if (previousConversion.Rate == 0)
                {
                    percentageChange = difference; 
                }
                else
                {
                    percentageChange = (difference / previousConversion.Rate) * 100;
                }

                string formattedPercentageChange = percentageChange switch
                {
                    > 0 => $"+{percentageChange:F2}%",
                    _ => $"{percentageChange:F2}%"
                };

                return (formattedPercentageChange, previousConversion.ConversionDate.ToUniversalTime());
            }
            else
            {
                return (null, null);
            }
        }

        public async Task<List<Conversion>> GetPopularCryptoConversions(string date, List<Conversion> conversions)
        {
            var resultConversions = new List<Conversion>();

            foreach (var conversion in conversions)
            {

                var russianTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Russian Standard Time");

                var currentConversionEntity = await _context.Conversions
                        .Where(c => c.Id == conversion.Id)
                        .Select(c => new ConversionEntity()
                        {
                            Id = c.Id,
                            StartCurrencyId = c.StartCurrencyId,
                            TargetCurrencyId = c.TargetCurrencyId,
                            Rate = c.Rate,
                            ConversionDate = TimeZoneInfo.ConvertTimeFromUtc(c.ConversionDate, russianTimeZone),
                            DataSource = c.DataSource,
                            StartCurrency = c.StartCurrency,
                            TargetCurrency = c.TargetCurrency
                        })
                       .FirstOrDefaultAsync();

                if (currentConversionEntity != null)
                {
                    var (percentageChange, previousDate) = await CalculateDifferenceAndDate(currentConversionEntity);

                    var updatedConversion = Conversion.Create(
                        conversion.Id,
                        conversion.StartCurrencyName,
                        conversion.TargetCurrencyName,
                        conversion.Rate,
                        conversion.ConversionDate,
                        conversion.Source,
                        percentageChange != null ? decimal.Parse(percentageChange.Replace("%", "").Replace("+", "")) : null  
                    );
                    resultConversions.Add(updatedConversion);
                }
                else
                {
                    resultConversions.Add(conversion); 
                }
            }

            return resultConversions;
        }


        public async Task<IResult> DeleteAllConversionData()
        {
            try
            {
                var conversions = await _context.Conversions.ToListAsync(); 
                _context.Conversions.RemoveRange(conversions); 
                await _context.SaveChangesAsync();
                return Results.Ok(); 
            }
            catch (Exception ex)
            {
                return Results.Problem(); 
            }
        }

        public async Task<IResult> DeleteAllCurrencyData()
        {
            try
            {
                var currencies = await _context.Currencies.ToListAsync();
                _context.Currencies.RemoveRange(currencies);
                await _context.SaveChangesAsync();
                return Results.Ok();
            }
            catch (Exception ex)
            {
                return Results.Problem();
            }
        }

        public async Task<IResult> DeleteCurrency(string name)
        {
            try
            {
                var currency = await _context.Currencies.FirstOrDefaultAsync(c => c.Name == name);

                if (currency == null)
                {
                    return Results.NotFound();
                }

                _context.Currencies.Remove(currency);
                await _context.SaveChangesAsync();
                return Results.Ok();
            }
            catch (Exception ex)
            {
                return Results.Problem();
            }
        }

        private async Task AddToDatabase(FreeApiParser data, string baseCurrency,string dataSource, bool reverse)
        {
            var baseCurrencyEntity = await _context.Currencies.FirstOrDefaultAsync(c => c.Name == baseCurrency);
            if (baseCurrencyEntity == null)
            {
                return;
            }
            foreach (var kvp in data.Data)
            {
                var targetCurrencyName = kvp.Key;
                var rate = kvp.Value;

                var targetCurrency = await _context.Currencies.FirstOrDefaultAsync(c => c.Name == targetCurrencyName);
                if (targetCurrency == null)
                {
                    continue;
                }

                var conversion = new ConversionEntity
                {
                    ConversionDate = DateTime.UtcNow.ToUniversalTime(),
                    DataSource = dataSource,
                    Rate = rate,
                    StartCurrencyId = reverse ? targetCurrency.Id : baseCurrencyEntity.Id,
                    TargetCurrencyId = reverse ? baseCurrencyEntity.Id : targetCurrency.Id
                };

                _context.Conversions.Add(conversion);
            }

            await _context.SaveChangesAsync();
        }

        public async Task<IResult> FreeApiRequest()
        {
            var currencies = _configuration.GetSection("Currencies").Get<List<string>>();
            string apikey = "fca_live_i4DrhbgnsFmfVPDuZg1E6ofJYagj4uiacUnCONVO";
            var httpClient = new HttpClient();

            foreach (var baseCurrency in currencies)
            {
                var otherCurrencies = currencies.Where(c => c != baseCurrency).ToList();

                var currenciesString = string.Join(",", otherCurrencies);
                var encodedCurrenciesString = Uri.EscapeDataString(currenciesString);

                var url = $"https://api.freecurrencyapi.com/v1/latest?apikey={apikey}&currencies={encodedCurrenciesString}&base_currency={baseCurrency}";

                var response = await httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync();

                var rates = JsonConvert.DeserializeObject<FreeApiParser>(content);

                if (rates == null)
                {
                    return Results.NotFound();
                }
                await AddToDatabase(rates, baseCurrency, "FreeCurrencyAPI", false);
            }
            return Results.Ok();
        }


        public async Task<IResult> NbrbRequest(string date)
        {
            var currencies = _configuration.GetSection("Currencies").Get<List<string>>();
            var url = $"https://api.nbrb.by/exrates/rates?ondate={date}&periodicity=0";

            var httpClient = new HttpClient();

            var response = await httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync(); 
            var content = JsonConvert.DeserializeObject<List<NbrbApiParser>>(json);

            var rates = new FreeApiParser { Data = new Dictionary<string, decimal>() };

            if (rates == null)
            {
                return Results.NotFound(); ; 
            }

            foreach (var rate in content)
            {
                if (currencies.Contains(rate.Cur_Abbreviation))
                {
                    var price =  rate.Cur_Scale / rate.Cur_OfficialRate;
                    rates.Data.Add(rate.Cur_Abbreviation, price);
                }
            }

            await AddToDatabase(rates, "BYN", "NrbrAPI", false);

            return Results.Ok();
        }

        public class CoincapApiResponse
        {
            public List<CoincapApiParser> Data { get; set; }
        }


        public async Task<IResult> CoincapRequest()
        {
            var cryptoCurrencies = _configuration.GetSection("Cryptocurrencies").Get<List<string>>();
            var url = $"https://api.coincap.io/v2/assets";

            var httpClient = new HttpClient();

            var response = await httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var content = JsonConvert.DeserializeObject<CoincapApiResponse>(json);


            var rates = new FreeApiParser { Data = new Dictionary<string, decimal>() };

            if (content == null)
            {
                return Results.NotFound(); ;
            }

            foreach (var rate in content.Data)
            {
                if (cryptoCurrencies.Contains(rate.Symbol))
                {
                    string truncatedPrice = rate.PriceUsd.Length > 10 ? rate.PriceUsd.Substring(0, 10) : rate.PriceUsd;

                    if (decimal.TryParse(truncatedPrice, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal price))
                    {
                        rates.Data.Add(rate.Symbol, price);
                    }
                }
            }

            await AddToDatabase(rates, "USD", "CoincapAPI", true);

            return Results.Ok();
        }

        public class AlfaBankApiResponse
        {
            public List<AlfaBankApiParser> Rates { get; set; } 
        }
        public async Task<List<Conversion>> AlfaBankRequest()
        {
            var url = $"https://developerhub.alfabank.by:8273/partner/1.0.1/public/rates";

            var httpClient = new HttpClient();

            var response = await httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var content = JsonConvert.DeserializeObject<AlfaBankApiResponse>(json);

            var alfaRates = new List<Conversion>();
            if (content == null)
            {
                return alfaRates;
            }

            foreach (var rate in content.Rates)
            {
                if (rate.name != null) {
                    DateTime targetDate;
                    DateTime.TryParse(rate.date, out targetDate);
                    decimal sellRate;
                    decimal.TryParse(rate.sellRate, NumberStyles.Any, CultureInfo.InvariantCulture, out sellRate);
                    decimal buyRate;
                    decimal.TryParse(rate.buyRate, NumberStyles.Any, CultureInfo.InvariantCulture, out buyRate);
                    alfaRates.Add(Conversion.Create(0, rate.buyIso, rate.sellIso, sellRate, targetDate, "developerhub.alfabank.by", buyRate));
                }
            }
            return alfaRates;
        }


        public async Task<bool> CheckDataUpdate()
        {
            var todayUtc = DateTime.UtcNow.Date;

            bool exists = await _context.Conversions
                .AnyAsync(c => c.ConversionDate.ToUniversalTime().Date == todayUtc);

            return exists;
        }

        private async Task<decimal> FindRate (CurrencyEntity startCurrency, CurrencyEntity targetCurrency, DateTime date)
        {
            date = date.ToUniversalTime();
            var conversion = await _context.Conversions
                .Where(c => c.StartCurrencyId == startCurrency.Id && c.TargetCurrencyId == targetCurrency.Id)
                .OrderBy(c => Math.Abs((c.ConversionDate - date).TotalDays))
                .ThenByDescending(c => c.ConversionDate)
                .FirstOrDefaultAsync();
            return conversion.Rate;
        }

        public async Task<decimal> ConvertCurrency(string startCurrencyName, string targetCurrencyName, decimal amount, string dateString)
        {
            var targetCurrency = await _context.Currencies.FirstOrDefaultAsync(c => c.Name == targetCurrencyName);

            var startCurrency = await _context.Currencies.FirstOrDefaultAsync(c => c.Name == startCurrencyName);
            if (startCurrency == null || targetCurrency == null)
            {
                return 0;
            }

            if (!DateTime.TryParseExact(dateString, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
            {
                return 0; 
            }

            decimal conversionRate;
            if (startCurrency.IsCrypto || targetCurrency.IsCrypto)
            {
                if (startCurrency.IsCrypto)
                {
                    var usdCurrency = await _context.Currencies.FirstOrDefaultAsync(c => c.Name == "USD");
                    var startConversion = await FindRate(startCurrency, usdCurrency, date);
                    if (startCurrency.IsCrypto && targetCurrency.IsCrypto)
                    {
                        var targetConversion = await FindRate(targetCurrency, usdCurrency, date);
                        conversionRate = startConversion / targetConversion;
                    }
                    else
                    {
                        conversionRate = startConversion;
                    }
                }
                else
                {
                    var conversion = await FindRate(targetCurrency, startCurrency, date);
                    conversionRate = 1 / conversion;
                }
            }
            else
            {
                if (targetCurrencyName == "BYN")
                {
                    conversionRate = await FindRate(targetCurrency, startCurrency, date);
                    conversionRate = 1 / conversionRate;
                }
                else
                {
                    conversionRate = await FindRate(startCurrency, targetCurrency, date);
                }
            }
            return amount * conversionRate;
        }

       public async Task<GraphPoints> CalculateStatistics(string targetCurrencyName, string relativeCurrencyName)
       {
            var targetCurrency = await _context.Currencies.FirstOrDefaultAsync(c => c.Name == targetCurrencyName);

            var relativeCurrency = await _context.Currencies.FirstOrDefaultAsync(c => c.Name == relativeCurrencyName);
            if (relativeCurrency == null || targetCurrency == null)
            {
                return new GraphPoints();
            }


            IQueryable<ConversionEntity> conversionsQuery = _context.Conversions
              .Include(c => c.StartCurrency)
              .Include(c => c.TargetCurrency);

            if (targetCurrencyName == "BYN")
            {
                conversionsQuery = conversionsQuery.Where(c => c.StartCurrencyId == targetCurrency.Id && c.TargetCurrencyId == relativeCurrency.Id);
            }
            else
            {
                conversionsQuery = conversionsQuery.Where(c => c.StartCurrencyId == relativeCurrency.Id && c.TargetCurrencyId == targetCurrency.Id);
            }

            var conversions = await conversionsQuery.Select(c => new
            {
                Rate = targetCurrencyName == "BYN" ? (1 / c.Rate) : c.Rate,
                c.ConversionDate
            }).ToListAsync();

            var points = new Dictionary<string, decimal>();

            foreach (var conversion in conversions)
            {
                string dateKey = conversion.ConversionDate.ToString("yyyy-MM-dd");

                if (!points.ContainsKey(dateKey))
                {
                    points.Add(dateKey, conversion.Rate);
                }
            }
            return new GraphPoints
            {
                TargetCurrencyName = targetCurrencyName,
                RelativeCurrencyName = relativeCurrencyName,
                Points = points,
            };
       }

        public async Task<IResult> DataJson(List<ExchangeRate> exchangeRates, List<ExchangeCryptoRate> exchangeCryptoRates)
        {
            var data = new
            {
                ExchangeRates = exchangeRates,
                ExchangeCryptoRates = exchangeCryptoRates
            };

            return Results.Ok(data);
        }
    }
}
