using BirthdayMaster.Application.Services;

namespace BirthdayMaster.UnitTests.Services;

public class BirthdayCalculationServiceTests
{
    private readonly BirthdayCalculationService _sut = new();

    [Fact]
    public void GetNextBirthday_WhenLaterThisYear_ReturnsSameYear()
    {
        var birth = new DateOnly(1990, 6, 15);
        var today = new DateOnly(2026, 4, 5);
        var next = _sut.GetNextBirthday(birth, today);
        Assert.Equal(new DateOnly(2026, 6, 15), next);
    }

    [Fact]
    public void GetNextBirthday_WhenAlreadyPassedThisYear_ReturnsNextYear()
    {
        var birth = new DateOnly(1990, 3, 1);
        var today = new DateOnly(2026, 4, 5);
        var next = _sut.GetNextBirthday(birth, today);
        Assert.Equal(new DateOnly(2027, 3, 1), next);
    }

    [Fact]
    public void IsBirthdayToday_WhenMonthDayMatch_ReturnsTrue()
    {
        var birth = new DateOnly(1990, 4, 5);
        var today = new DateOnly(2026, 4, 5);
        Assert.True(_sut.IsBirthdayToday(birth, today));
    }

    [Fact]
    public void GetAgeTurning_UsesNextBirthdayYear()
    {
        var birth = new DateOnly(1990, 6, 15);
        var today = new DateOnly(2026, 4, 5);
        Assert.Equal(36, _sut.GetAgeTurning(birth, today));
    }

    [Fact]
    public void IsUpcomingWithinDays_IncludesToday()
    {
        var birth = new DateOnly(1990, 4, 5);
        var today = new DateOnly(2026, 4, 5);
        Assert.True(_sut.IsUpcomingWithinDays(birth, today, 30));
    }

    [Fact]
    public void AnniversaryInYear_Feb29_OnNonLeapYear_IsFeb28()
    {
        var birth = new DateOnly(2000, 2, 29);
        Assert.Equal(new DateOnly(2025, 2, 28), BirthdayCalculationService.AnniversaryInYear(birth, 2025));
    }

    [Fact]
    public void AnniversaryInYear_Feb29_OnLeapYear_IsFeb29()
    {
        var birth = new DateOnly(2000, 2, 29);
        Assert.Equal(new DateOnly(2028, 2, 29), BirthdayCalculationService.AnniversaryInYear(birth, 2028));
    }

    [Fact]
    public void IsBirthdayToday_Feb29Birth_OnFeb28NonLeapYear_IsTrue()
    {
        var birth = new DateOnly(2000, 2, 29);
        var today = new DateOnly(2025, 2, 28);
        Assert.True(_sut.IsBirthdayToday(birth, today));
    }

    [Fact]
    public void GetNextBirthday_Feb29AfterAnniversary_MovesToNextYearFeb28()
    {
        var birth = new DateOnly(1992, 2, 29);
        var today = new DateOnly(2026, 3, 1);
        var next = _sut.GetNextBirthday(birth, today);
        Assert.Equal(new DateOnly(2027, 2, 28), next);
    }
}
