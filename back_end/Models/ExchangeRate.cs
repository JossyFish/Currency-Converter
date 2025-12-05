namespace back_end.Models
{
    public class ExchangeRate
    {
        public string BaseCurrancyName { get; set; }
        public string Date { get; set; }
        public Dictionary<string, decimal> conversions { get; set; }
    }
}
