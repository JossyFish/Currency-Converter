using System.ComponentModel.DataAnnotations;

namespace back_end.Models
{
    public record ConvertCurrencyRequest
    (
        [Required] string StartCurrencyName,
        [Required] string TargetCurrencyName,
        [Required] decimal Amount,
        [Required] string Date
    );
}
