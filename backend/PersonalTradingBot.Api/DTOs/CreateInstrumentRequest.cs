using System.ComponentModel.DataAnnotations;

namespace PersonalTradingBot.Api.DTOs;

public class CreateInstrumentRequest
{
    [Required]
    [StringLength(32)]
    public string Symbol { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Exchange { get; set; } = string.Empty;

    [Required]
    [StringLength(3, MinimumLength = 3)]
    public string Currency { get; set; } = string.Empty;
}