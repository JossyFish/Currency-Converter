namespace back_end.Models
{
    public class GraphPoints
    {
        public string TargetCurrencyName { get; set; }
        public string RelativeCurrencyName { get; set; }
        public Dictionary<string, decimal> Points { get; set; }
    }
}
