using System.ComponentModel.DataAnnotations;

namespace back_end.Models
{
    public record AddCurrencyRequest
    (
        [Required] string Name,
        [Required] string Symbol,
        [Required] bool IsCrypto
    );
}
