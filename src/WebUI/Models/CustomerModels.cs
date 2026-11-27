using System.ComponentModel.DataAnnotations;

namespace WebUI.Models;

public class IndividualCustomerListItemDto
{
    public Guid Id { get; set; }
    public string CustomerNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int CreditScore { get; set; }
    public bool IsActive { get; set; }
}

public class IndividualCustomerDetailDto
{
    public Guid Id { get; set; }
    public string CustomerNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string NationalIdentity { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public decimal MonthlyIncome { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public int CreditScore { get; set; }
    public bool IsActive { get; set; }
}

public class IndividualCustomerFormModel
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "Ad zorunludur.")]
    [StringLength(100, MinimumLength = 2)]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Soyad zorunludur.")]
    [StringLength(100, MinimumLength = 2)]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "TCKN zorunludur.")]
    [RegularExpression("^[1-9][0-9]{10}$", ErrorMessage = "TCKN 11 haneli geçerli bir numara olmalıdır.")]
    public string NationalIdentity { get; set; } = string.Empty;

    [Required(ErrorMessage = "Doğum tarihi zorunludur.")]
    public DateOnly DateOfBirth { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-25));

    [Range(0, double.MaxValue, ErrorMessage = "Aylık gelir negatif olamaz.")]
    public decimal MonthlyIncome { get; set; }

    [Required(ErrorMessage = "Telefon zorunludur.")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Adres zorunludur.")]
    public string Address { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}

public class CorporateCustomerListItemDto
{
    public Guid Id { get; set; }
    public string CustomerNumber { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string TaxNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int CreditScore { get; set; }
    public bool IsActive { get; set; }
}

public class CorporateCustomerDetailDto
{
    public Guid Id { get; set; }
    public string CustomerNumber { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string TaxNumber { get; set; } = string.Empty;
    public string TaxOffice { get; set; } = string.Empty;
    public string AuthorizedPersonName { get; set; } = string.Empty;
    public DateOnly FoundationDate { get; set; }
    public decimal AnnualRevenue { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public int CreditScore { get; set; }
    public bool IsActive { get; set; }
}

public class CorporateCustomerFormModel
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "Şirket adı zorunludur.")]
    [StringLength(200, MinimumLength = 2)]
    public string CompanyName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vergi numarası zorunludur.")]
    [RegularExpression("^[0-9]{10}$", ErrorMessage = "Vergi numarası 10 haneli olmalıdır.")]
    public string TaxNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vergi dairesi zorunludur.")]
    public string TaxOffice { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yetkili kişi adı zorunludur.")]
    public string AuthorizedPersonName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kuruluş tarihi zorunludur.")]
    public DateOnly FoundationDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-5));

    [Range(0, double.MaxValue, ErrorMessage = "Yıllık ciro negatif olamaz.")]
    public decimal AnnualRevenue { get; set; }

    [Required(ErrorMessage = "Telefon zorunludur.")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Adres zorunludur.")]
    public string Address { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}
