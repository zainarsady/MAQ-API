using System.ComponentModel.DataAnnotations;

namespace MAQ_API.Dtos;

/// <summary>Admin records an offline payment (cash, bank transfer, walk-in) for an existing booking.</summary>
public record ManualPaymentRequest(
    [Required, MaxLength(30)] string PaymentMethod,
    [MaxLength(100)] string? Reference);
