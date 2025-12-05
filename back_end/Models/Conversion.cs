namespace back_end.Models
{
    public class Conversion
    {
        private Conversion(int id, string startCurrencyName, string targetCurrencyName, decimal rate, DateTime date, string source, decimal? buyRate = null)
        {
            Id = id;
            StartCurrencyName = startCurrencyName;
            TargetCurrencyName = targetCurrencyName;
            Rate = rate;
            ConversionDate = date;
            Source = source;
            BuyRate = buyRate;
        }

        public int Id { get; set; }
        public string StartCurrencyName { get; private set; }
        public string TargetCurrencyName { get; private set; }
        public decimal Rate { get; private set; }
        public DateTime ConversionDate { get; private set; }
        public string Source { get; private set; }
        public decimal? BuyRate { get; private set; }

        public static Conversion Create(int id, string startCurrencyName, string targetCurrencyName, decimal rate, DateTime date, string source, decimal? buyRate = null)
        {
            return new Conversion(id, startCurrencyName, targetCurrencyName, rate, date, source, buyRate);
        }
    }
}
