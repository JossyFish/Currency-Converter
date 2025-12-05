namespace back_end.Entities
{
    public class CurrencyEntity
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Symbol { get; set; }

        public bool IsCrypto { get; set; }

        public virtual ICollection<ConversionEntity> Conversions { get; set; } = [];

    }
}
