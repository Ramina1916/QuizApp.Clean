using QuizApp.Domain.Exceptions;

namespace QuizApp.Domain.UnitTests.Exceptions;

public class AttemptAlreadyCompletedExceptionTests
{
    [Fact]
    public void Constructor_WhenCalled_SetsExpectedMessage()
    {
        // Arrange
        const string expectedMessage = "The attempt has already been completed.";

        // Act
        var exception = new AttemptAlreadyCompletedException();

        // Assert
        Assert.Equal(expectedMessage, exception.Message);
    }
}
