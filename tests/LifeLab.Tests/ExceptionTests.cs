using LifeLab.Core;

namespace LifeLab.Tests;

public class ExceptionTests
{
    [Fact]
    public void DomainExceptions_InheritLifeLabExceptionAndKeepMessage()
    {
        var exceptions = new LifeLabException[]
        {
            new InvalidRuleException("некорректное правило"),
            new InvalidFigureFormatException("некорректный формат"),
            new CannotRollbackException("откат невозможен")
        };

        Assert.All(exceptions, exception =>
        {
            Assert.IsAssignableFrom<LifeLabException>(exception);
            Assert.False(string.IsNullOrWhiteSpace(exception.Message));
        });
    }
}
