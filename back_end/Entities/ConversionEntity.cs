using System.ComponentModel.DataAnnotations;

namespace back_end.Entities
{
    public class ConversionEntity
    {
        public int Id { get; set; }

        public int StartCurrencyId { get; set; }

        public int TargetCurrencyId { get; set; }

        public decimal Rate { get; set; }  

        public DateTime ConversionDate { get; set; }

        public string DataSource { get; set; } = string.Empty;


        public virtual CurrencyEntity StartCurrency { get; set; }
        public virtual CurrencyEntity TargetCurrency { get; set; }
    }
}
