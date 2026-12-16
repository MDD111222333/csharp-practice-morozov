using LifeLab.Core;

namespace LifeLab.Tests.Scenarios;

public class RuleScenarios
{
    [Fact]
    [Trait("Story", "US-01")]
    [Trait("TestStory", "TS-01")]
    public void TS01_ClassicRule_ParsesBirthAndSurvive()
    {
        var classic = Rule.Parse("B3/S23");
        Assert.Equal(new[] { 3 }, classic.Birth.Order());
        Assert.Equal(new[] { 2, 3 }, classic.Survive.Order());

        var highLife = Rule.Parse("B36/S23");
        Assert.Equal(new[] { 3, 6 }, highLife.Birth.Order());
        Assert.Equal(new[] { 2, 3 }, highLife.Survive.Order());
    }

    [Theory]
    [InlineData("B9/S23")]
    [InlineData("3/23")]
    [InlineData("B3-S23")]
    [InlineData("")]
    [InlineData("не строка")]
    [Trait("Story", "US-01")]
    [Trait("TestStory", "TS-02")]
    public void TS02_InvalidRuleStrings_ThrowInvalidRuleException(string text)
    {
        var exception = Assert.Throws<InvalidRuleException>(() => Rule.Parse(text));

        Assert.False(string.IsNullOrWhiteSpace(exception.Message));
        if (!string.IsNullOrEmpty(text))
        {
            Assert.Contains(text, exception.Message);
        }
    }

    [Fact]
    [Trait("Story", "US-01")]
    [Trait("TestStory", "TS-03")]
    public void TS03_EmptySurviveAllowed_DuplicatesAndEmptyRuleRejected()
    {
        var rule = Rule.Parse("B2/S");
        Assert.Equal(new[] { 2 }, rule.Birth.Order());
        Assert.Empty(rule.Survive);

        var duplicate = Assert.Throws<InvalidRuleException>(() => Rule.Parse("B33/S23"));
        Assert.Contains("B33/S23", duplicate.Message);

        var empty = Assert.Throws<InvalidRuleException>(() => Rule.Parse("B/S"));
        Assert.Contains("хотя бы одна цифра", empty.Message);
    }
}
