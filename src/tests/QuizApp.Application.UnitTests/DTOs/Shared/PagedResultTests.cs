using QuizApp.Application.DTOs.Shared;

namespace QuizApp.Application.UnitTests.DTOs.Shared;

public class PagedResultTests
{
    [Fact]
    public void TotalPages_TotalCountRequiresPartialFinalPage_RoundsUp()
    {
        // Arrange
        var result = new PagedResult<string>([], 21, 1, 10);

        // Act
        var totalPages = result.TotalPages;

        // Assert
        Assert.Equal(3, totalPages);
    }
    [Fact]
    public void TotalPages_TotalCountDivisibleByPageSize_ReturnsExactPageCount()
    {
        // Arrange
        var result = new PagedResult<string>([], 20, 1, 10);

        // Act
        var totalPages = result.TotalPages;

        // Assert
        Assert.Equal(2, totalPages);
    }

    [Fact]
    public void TotalPages_ZeroTotalCount_ReturnsZero()
    {
        // Arrange
        var result = new PagedResult<string>([], 0, 1, 10);

        // Act
        var totalPages = result.TotalPages;

        // Assert
        Assert.Equal(0, totalPages);
    }

    [Fact]
    public void HasPreviousPage_FirstPage_ReturnsFalse()
    {
        // Arrange
        var result = new PagedResult<string>([], 20, 1, 10);

        // Act
        var hasPreviousPage = result.HasPreviousPage;

        // Assert
        Assert.False(hasPreviousPage);
    }

    [Fact]
    public void HasPreviousPage_PageAfterFirst_ReturnsTrue()
    {
        // Arrange
        var result = new PagedResult<string>([], 20, 2, 10);

        // Act
        var hasPreviousPage = result.HasPreviousPage;

        // Assert
        Assert.True(hasPreviousPage);
    }

    [Fact]
    public void HasNextPage_BeforeLastPage_ReturnsTrue()
    {
        // Arrange
        var result = new PagedResult<string>([], 25, 2, 10);

        // Act
        var hasNextPage = result.HasNextPage;

        // Assert
        Assert.True(hasNextPage);
    }

    [Fact]
    public void HasNextPage_OnLastPage_ReturnsFalse()
    {
        // Arrange
        var result = new PagedResult<string>([], 25, 3, 10);

        // Act
        var hasNextPage = result.HasNextPage;

        // Assert
        Assert.False(hasNextPage);
    }

    [Fact]
    public void HasNextPage_AfterLastPage_ReturnsFalse()
    {
        // Arrange
        var result = new PagedResult<string>([], 25, 4, 10);

        // Act
        var hasNextPage = result.HasNextPage;

        // Assert
        Assert.False(hasNextPage);
    }

}
