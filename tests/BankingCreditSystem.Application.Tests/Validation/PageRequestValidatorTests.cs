using Application.Common.Validation;
using NArchitecture.Core.Application.Requests;
using Xunit;

namespace BankingCreditSystem.Application.Tests.Validation;

public class PageRequestValidatorTests
{
    private readonly PageRequestValidator _validator = new();

    [Theory]
    [InlineData(0, 1)]
    [InlineData(0, 10)]
    [InlineData(5, 100)]
    public void Validate_WhenWithinBounds_ShouldBeValid(int pageIndex, int pageSize)
    {
        var result = _validator.Validate(new PageRequest { PageIndex = pageIndex, PageSize = pageSize });
        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData(-1, 10)]
    [InlineData(0, 0)]
    [InlineData(0, 101)]
    [InlineData(0, 100000)]
    public void Validate_WhenOutOfBounds_ShouldFail(int pageIndex, int pageSize)
    {
        var result = _validator.Validate(new PageRequest { PageIndex = pageIndex, PageSize = pageSize });
        Assert.False(result.IsValid);
    }
}
