using LifeLab.Core;

namespace LifeLab.Tests;

public class RuleTests
{
    [Fact]
    public void Parse_AllowedBoundaryDigits0And8_AreAccepted()
    {
        var rule = Rule.Parse("B08/S08");

        Assert.Equal(new[] { 0, 8 }, rule.Birth.Order());
        Assert.Equal(new[] { 0, 8 }, rule.Survive.Order());
    }

    [Fact]
    public void Parse_EmptyBirthAllowed_WhenSurviveHasDigits()
    {
        var rule = Rule.Parse("B/S23");

        Assert.Empty(rule.Birth);
        Assert.Equal(new[] { 2, 3 }, rule.Survive.Order());
    }

    [Fact]
    public void Parse_UnsortedDigits_FormatsCanonicalString()
    {
        var rule = Rule.Parse("B63/S32");

        Assert.Equal("B36/S23", rule.ToString());
    }

    [Fact]
    public void ToString_EmptySurvive_FormatsWithoutDigits()
    {
        var rule = Rule.Parse("B2/S");

        Assert.Equal("B2/S", rule.ToString());
    }

    [Theory]
    [InlineData("b3/s23")]
    [InlineData("B3/s23")]
    [InlineData("B3S23")]
    [InlineData("B3/S23/S1")]
    [InlineData("B3/S2a")]
    [InlineData("B3/S29")]
    [InlineData(" B3/S23")]
    [InlineData("B3/S23 ")]
    public void Parse_WrongFormat_ThrowsInvalidRuleException(string text)
    {
        var exception = Assert.Throws<InvalidRuleException>(() => Rule.Parse(text));

        Assert.Contains(text, exception.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Parse_NullOrWhitespace_ThrowsInvalidRuleException(string? text)
    {
        var exception = Assert.Throws<InvalidRuleException>(() => Rule.Parse(text!));

        Assert.Contains("пуст", exception.Message);
    }

    [Theory]
    [InlineData("B33/S23", "рождение", "3")]
    [InlineData("B3/S22", "выживание", "2")]
    public void Parse_DuplicateDigits_ThrowsInvalidRuleException(string text, string partName, string digit)
    {
        var exception = Assert.Throws<InvalidRuleException>(() => Rule.Parse(text));

        Assert.Contains(text, exception.Message);
        Assert.Contains(partName, exception.Message);
        Assert.Contains($"повторяется цифра {digit}", exception.Message);
    }

    [Theory]
    [InlineData("B9/S23")]
    [InlineData("B3/S29")]
    public void Parse_DigitAbove8_ThrowsInvalidRuleException(string text)
    {
        var exception = Assert.Throws<InvalidRuleException>(() => Rule.Parse(text));

        Assert.Contains(text, exception.Message);
        Assert.Contains("от 0 до 8", exception.Message);
    }

    [Fact]
    public void Parse_BothPartsEmpty_ThrowsInvalidRuleException()
    {
        var exception = Assert.Throws<InvalidRuleException>(() => Rule.Parse("B/S"));

        Assert.Contains("хотя бы одна цифра", exception.Message);
    }

    [Theory]
    [InlineData(false, 3, true)]
    [InlineData(false, 2, false)]
    [InlineData(false, 4, false)]
    [InlineData(true, 2, true)]
    [InlineData(true, 3, true)]
    [InlineData(true, 1, false)]
    [InlineData(true, 4, false)]
    public void NextState_ForB3S23_AppliesBirthAndSurvive(bool alive, int liveNeighbors, bool expected)
    {
        var rule = Rule.Parse("B3/S23");

        Assert.Equal(expected, rule.NextState(alive, liveNeighbors));
    }

    [Fact]
    public void NextState_ForB2S_NoCellSurvives()
    {
        var rule = Rule.Parse("B2/S");

        Assert.True(rule.NextState(false, 2));
        Assert.False(rule.NextState(true, 2));
        Assert.False(rule.NextState(true, 3));
    }

    [Fact]
    public void NextState_ForB36S23_SixNeighborsBirthOnly()
    {
        var rule = Rule.Parse("B36/S23");

        Assert.True(rule.NextState(false, 6));
        Assert.False(rule.NextState(true, 6));
    }
}
