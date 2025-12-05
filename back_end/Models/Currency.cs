namespace back_end.Models
{
    public class Currency
    {
        private Currency(int id, string name, string symbol, bool isCrypto)
        {
            Id = id;
            Name = name;
            Symbol = symbol;
            IsCrypto = isCrypto;
        }

        public int Id { get; set; }
        public string Name { get; private set; }
        public string Symbol { get; private set; }
        public bool IsCrypto { get; private set; }

        public static Currency Create(int id, string name, string symbol, bool isCrypto)
        {
            return new Currency(id, name, symbol, isCrypto);
        }
    }
}
