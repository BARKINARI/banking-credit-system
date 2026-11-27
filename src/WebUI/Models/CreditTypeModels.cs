using System.ComponentModel.DataAnnotations;

namespace WebUI.Models;

public class CreditTypeDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int CustomerType { get; set; }
    public decimal MinAmount { get; set; }
    public decimal MaxAmount { get; set; }
    public int MinTermMonths { get; set; }
    public int MaxTermMonths { get; set; }
    public decimal BaseInterestRate { get; set; }
    public int MinCreditScore { get; set; }
    public bool IsActive { get; set; }

    public string CustomerTypeLabel => CustomerType == 1 ? "Bireysel" : "Kurumsal";
}

public class CreditTypeFormModel
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "Kredi türü adı zorunludur.")]
    [StringLength(150, MinimumLength = 3)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Açıklama zorunludur.")]
    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Range(1, 2)]
    public int CustomerType { get; set; } = 1;

    [Range(1, double.MaxValue)]
    public decimal MinAmount { get; set; } = 5_000m;

    [Range(1, double.MaxValue)]
    public decimal MaxAmount { get; set; } = 250_000m;

    [Range(1, 360)]
    public int MinTermMonths { get; set; } = 3;

    [Range(1, 360)]
    public int MaxTermMonths { get; set; } = 36;

    [Range(0.01, 100)]
    public decimal BaseInterestRate { get; set; } = 3.25m;

    [Range(0, 1900)]
    public int MinCreditScore { get; set; } = 1100;

    public bool IsActive { get; set; } = true;
}
