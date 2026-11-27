using System.ComponentModel.DataAnnotations;

namespace WebUI.Models;

public class CreditInstallmentViewDto
{
    public Guid Id { get; set; }
    public int InstallmentNumber { get; set; }
    public DateOnly DueDate { get; set; }
    public decimal PrincipalAmount { get; set; }
    public decimal InterestAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public int Status { get; set; }
    public DateTime? PaidDate { get; set; }

    public string StatusLabel =>
        Status switch
        {
            1 => "Bekliyor",
            2 => "Ödendi",
            3 => "Gecikmiş",
            4 => "İptal",
            _ => "Bilinmiyor"
        };
}

public class CreditApplicationListItemDto
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerNumber { get; set; } = string.Empty;
    public Guid CreditTypeId { get; set; }
    public string CreditTypeName { get; set; } = string.Empty;
    public decimal RequestedAmount { get; set; }
    public int RequestedTermMonths { get; set; }
    public decimal AppliedInterestRate { get; set; }
    public decimal MonthlyInstallment { get; set; }
    public int Status { get; set; }
    public DateTime ApplicationDate { get; set; }

    public string StatusLabel => CreditApplicationStatusHelper.GetLabel(Status);
    public string StatusBadgeClass => CreditApplicationStatusHelper.GetBadgeClass(Status);
}

public class CreditApplicationDetailDto
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerNumber { get; set; } = string.Empty;
    public Guid CreditTypeId { get; set; }
    public string CreditTypeName { get; set; } = string.Empty;
    public decimal RequestedAmount { get; set; }
    public int RequestedTermMonths { get; set; }
    public decimal AppliedInterestRate { get; set; }
    public decimal MonthlyInstallment { get; set; }
    public decimal TotalRepaymentAmount { get; set; }
    public int Status { get; set; }
    public string? RejectionReason { get; set; }
    public DateTime ApplicationDate { get; set; }
    public DateTime? DecisionDate { get; set; }
    public List<CreditInstallmentViewDto> Installments { get; set; } = [];

    public string StatusLabel => CreditApplicationStatusHelper.GetLabel(Status);
    public string StatusBadgeClass => CreditApplicationStatusHelper.GetBadgeClass(Status);
}

public static class CreditApplicationStatusHelper
{
    public static string GetLabel(int status) =>
        status switch
        {
            1 => "Beklemede",
            2 => "İncelemede",
            3 => "Onaylandı",
            4 => "Reddedildi",
            5 => "İptal Edildi",
            _ => "Bilinmiyor"
        };

    public static string GetBadgeClass(int status) =>
        status switch
        {
            1 => "bg-label-warning",
            2 => "bg-label-info",
            3 => "bg-label-success",
            4 => "bg-label-danger",
            5 => "bg-label-secondary",
            _ => "bg-label-secondary"
        };
}

public class CalculateCreditViewModel
{
    [Required(ErrorMessage = "Kredi türü seçiniz.")]
    public Guid CreditTypeId { get; set; }

    [Range(1000, 100_000_000, ErrorMessage = "Geçerli bir tutar giriniz.")]
    public decimal RequestedAmount { get; set; } = 100_000m;

    [Range(1, 360, ErrorMessage = "Geçerli bir vade (ay) giriniz.")]
    public int RequestedTermMonths { get; set; } = 12;

    [Range(0, 1900, ErrorMessage = "Kredi skoru 0 ile 1900 arasında olmalıdır.")]
    public int CreditScore { get; set; } = 1450;

    public List<CreditTypeDto> CreditTypes { get; set; } = [];
    public CalculateCreditResultDto? Result { get; set; }
}

public class CalculateCreditResultDto
{
    public Guid CreditTypeId { get; set; }
    public string CreditTypeName { get; set; } = string.Empty;
    public decimal RequestedAmount { get; set; }
    public int RequestedTermMonths { get; set; }
    public decimal AppliedInterestRate { get; set; }
    public decimal MonthlyInstallment { get; set; }
    public decimal TotalRepaymentAmount { get; set; }
    public decimal TotalInterestAmount { get; set; }
    public List<CreditInstallmentViewDto> InstallmentPreview { get; set; } = [];
}

public class ApplyCreditViewModel
{
    [Required(ErrorMessage = "Müşteri seçiniz.")]
    public Guid CustomerId { get; set; }

    [Required(ErrorMessage = "Kredi türü seçiniz.")]
    public Guid CreditTypeId { get; set; }

    [Range(1000, 100_000_000, ErrorMessage = "Geçerli bir tutar giriniz.")]
    public decimal RequestedAmount { get; set; } = 50_000m;

    [Range(1, 360, ErrorMessage = "Geçerli bir vade (ay) giriniz.")]
    public int RequestedTermMonths { get; set; } = 12;

    public List<CustomerSelectOption> Customers { get; set; } = [];
    public List<CreditTypeDto> CreditTypes { get; set; } = [];
}

public sealed record CustomerSelectOption(Guid Id, string Label);
