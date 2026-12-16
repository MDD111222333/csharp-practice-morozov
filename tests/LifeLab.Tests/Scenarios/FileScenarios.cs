using LifeLab.Core;

namespace LifeLab.Tests.Scenarios;

public class FileScenarios
{
    private readonly IFigureFormat _format = new CellsFigureFormat();

    [Fact]
    [Trait("Story", "US-03")]
    [Trait("TestStory", "TS-08")]
    public void TS08_CellsFile_LoadAndSaveRoundTrip()
    {
        const string content = "!Name: blinker\n!\nOOO";

        Board loaded = _format.Load(content);

        Assert.Equal(3, loaded.Width);
        Assert.Equal(1, loaded.Height);
        Assert.Equal(
            new[] { new Cell(0, 0), new Cell(1, 0), new Cell(2, 0) },
            loaded.Alive.OrderBy(cell => cell.X).ThenBy(cell => cell.Y));

        string saved = _format.Save(loaded);

        Assert.Equal("OOO", saved);
        Board reloaded = _format.Load(saved);
        Assert.Equal(loaded, reloaded);
        Assert.Equal(3, reloaded.Width);
        Assert.Equal(1, reloaded.Height);
        Assert.Equal(
            new[] { new Cell(0, 0), new Cell(1, 0), new Cell(2, 0) },
            reloaded.Alive.OrderBy(cell => cell.X).ThenBy(cell => cell.Y));
    }

    [Fact]
    [Trait("Story", "US-03")]
    [Trait("TestStory", "TS-09")]
    public void TS09_CellsFileWithUnknownChar_ThrowsInvalidFigureFormatException()
    {
        var exception = Assert.Throws<InvalidFigureFormatException>(() => _format.Load("O.X"));

        Assert.Contains("X", exception.Message);
    }

    [Fact]
    [Trait("Story", "US-03")]
    [Trait("TestStory", "TS-10")]
    public void TS10_CellsFileWithoutFieldLines_ThrowsInvalidFigureFormatException()
    {
        var exception = Assert.Throws<InvalidFigureFormatException>(() => _format.Load("!Name: empty\n!"));

        Assert.Contains("нет ни одной строки поля", exception.Message);
    }
}
