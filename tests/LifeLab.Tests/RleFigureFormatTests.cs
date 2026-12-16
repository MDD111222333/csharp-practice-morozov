using LifeLab.Core;

namespace LifeLab.Tests;

public class RleFigureFormatTests
{
    private readonly IFigureFormat _format = new RleFigureFormat();

    [Fact]
    public void Load_SimpleBlinker_ReturnsRowOfThreeCells()
    {
        Board board = _format.Load("x = 3, y = 1, rule = B3/S23\n3o!");

        Assert.Equal(3, board.Width);
        Assert.Equal(1, board.Height);
        Assert.Equal(Topology.Bounded, board.Topology);
        Assert.Equal(3, board.Population);
        Assert.True(board.IsAlive(0, 0));
        Assert.True(board.IsAlive(1, 0));
        Assert.True(board.IsAlive(2, 0));
    }

    [Fact]
    public void Load_RunsRowsAndDeadCells_DecodesCorrectly()
    {
        Board board = _format.Load("x = 4, y = 3, rule = B3/S23\nbo2b$2o2b$b3o!");

        Assert.Equal(6, board.Population);
        Assert.True(board.IsAlive(1, 0));
        Assert.True(board.IsAlive(0, 1));
        Assert.True(board.IsAlive(1, 1));
        Assert.True(board.IsAlive(1, 2));
        Assert.True(board.IsAlive(2, 2));
        Assert.True(board.IsAlive(3, 2));
        Assert.False(board.IsAlive(0, 0));
        Assert.False(board.IsAlive(3, 1));
    }

    [Fact]
    public void Load_CommentsSpacesAndLineBreaks_AreIgnored()
    {
        Board board = _format.Load("# comment\n\nx = 2, y = 2\n2o$\n 2o!\n");

        Assert.Equal(2, board.Width);
        Assert.Equal(2, board.Height);
        Assert.Equal(4, board.Population);
        Assert.True(board.IsAlive(0, 0));
        Assert.True(board.IsAlive(1, 1));
    }

    [Fact]
    public void Load_MultipleEmptyRowsAndTrailingRows_UseHeaderSize()
    {
        Board board = _format.Load("x = 3, y = 4\n2o2$2b!");

        Assert.Equal(3, board.Width);
        Assert.Equal(4, board.Height);
        Assert.Equal(2, board.Population);
        Assert.True(board.IsAlive(0, 0));
        Assert.True(board.IsAlive(1, 0));
        Assert.False(board.IsAlive(0, 1));
    }

    [Fact]
    public void Load_ZeroRun_IsRejected()
    {
        Assert.Throws<InvalidFigureFormatException>(() => _format.Load("x = 3, y = 1\n0o!"));
        Assert.Throws<InvalidFigureFormatException>(() => _format.Load("x = 3, y = 1\n0b!"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Load_EmptyOrNullText_ThrowsInvalidFigureFormatException(string? text)
    {
        Assert.Throws<InvalidFigureFormatException>(() => _format.Load(text!));
    }

    [Theory]
    [InlineData("# only comments")]
    [InlineData("not a header\n3o!")]
    [InlineData("x = 3, y = 1")]
    [InlineData("x = 3, y = 1, size = 4\n!")]
    [InlineData("x = 3, y = 0\n!")]
    [InlineData("x = 0, y = 1\n!")]
    [InlineData("x = 3, y = 1, rule =\n!")]
    public void Load_MalformedHeader_ThrowsInvalidFigureFormatException(string text)
    {
        Assert.Throws<InvalidFigureFormatException>(() => _format.Load(text));
    }

    [Theory]
    [InlineData("x = 3, y = 1\n2oX!")]
    [InlineData("x = 3, y = 1\n2o")]
    [InlineData("x = 3, y = 1\n4o!")]
    [InlineData("x = 3, y = 1\n3b3o!")]
    [InlineData("x = 3, y = 2\n2o$2o$2o!")]
    [InlineData("x = 3, y = 1\n3o$o!")]
    [InlineData("x = 3, y = 1\n3o$2$!")]
    public void Load_InvalidBodyOrBounds_ThrowsInvalidFigureFormatException(string text)
    {
        Assert.Throws<InvalidFigureFormatException>(() => _format.Load(text));
    }

    [Fact]
    public void Save_Blinker_ProducesHeaderBodyAndRoundTrips()
    {
        Board board = Board.FromCells(3, 1, Topology.Bounded, new[]
        {
            new Cell(0, 0), new Cell(1, 0), new Cell(2, 0)
        });

        string saved = _format.Save(board);

        Assert.Equal("x = 3, y = 1\n3o!", saved);
        Assert.Equal(board, _format.Load(saved));
    }

    [Fact]
    public void Save_MixedDeadAndAliveRuns_RoundTrips()
    {
        Board board = Board.FromCells(4, 2, Topology.Bounded, new[]
        {
            new Cell(1, 0), new Cell(0, 1), new Cell(1, 1), new Cell(2, 1)
        });

        string saved = _format.Save(board);

        Assert.StartsWith("x = 4, y = 2\n", saved);
        Assert.Contains("$", saved);
        Assert.EndsWith("!", saved);
        Assert.Equal(board, _format.Load(saved));
    }

    [Fact]
    public void Save_EmptyBoard_RoundTripsWithDeadRuns()
    {
        Board board = Board.FromCells(2, 1, Topology.Bounded, Array.Empty<Cell>());

        string saved = _format.Save(board);

        Assert.Equal("x = 2, y = 1\n2b!", saved);
        Assert.Equal(board, _format.Load(saved));
    }

    [Fact]
    public void Save_NullBoard_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _format.Save(null!));
    }
}
