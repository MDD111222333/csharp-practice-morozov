using LifeLab.Core;

namespace LifeLab.Tests.Scenarios;

public class RleScenarios
{
    private readonly IFigureFormat _format = new RleFigureFormat();

    [Fact]
    [Trait("Story", "US-08")]
    [Trait("TestStory", "TS-19")]
    public void TS19_RleBlinker_LoadsThreeLiveCells()
    {
        const string rle = "x = 3, y = 1, rule = B3/S23\n3o!";

        Board board = _format.Load(rle);

        Assert.Equal(3, board.Width);
        Assert.Equal(1, board.Height);
        Assert.Equal(3, board.Population);
        Assert.True(board.IsAlive(0, 0));
        Assert.True(board.IsAlive(1, 0));
        Assert.True(board.IsAlive(2, 0));
    }

    [Theory]
    [InlineData("x = 3, y = 1\n2oX!")]
    [InlineData("x = 3, y = 1\n3o")]
    [InlineData("x = 3\n3o!")]
    [InlineData("x = a, y = 1\n3o!")]
    [InlineData("x = 2, y = 1\n3o!")]
    [Trait("Story", "US-08")]
    [Trait("TestStory", "TS-20")]
    public void TS20_InvalidRle_ThrowsInvalidFigureFormatException(string text)
    {
        var exception = Assert.Throws<InvalidFigureFormatException>(() => _format.Load(text));

        Assert.Contains("RLE", exception.Message);
    }
}
