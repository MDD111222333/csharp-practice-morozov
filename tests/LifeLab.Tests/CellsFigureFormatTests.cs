using LifeLab.Core;

namespace LifeLab.Tests;

public class CellsFigureFormatTests
{
    private readonly IFigureFormat _format = new CellsFigureFormat();

    [Fact]
    public void Load_SkipsCommentsAndUsesLongestLineAsWidth()
    {
        Board board = _format.Load("! figure\nO..\n.OO\nO");

        Assert.Equal(3, board.Width);
        Assert.Equal(3, board.Height);
        Assert.Equal(4, board.Population);
        Assert.True(board.IsAlive(0, 0));
        Assert.True(board.IsAlive(1, 1));
        Assert.True(board.IsAlive(2, 1));
        Assert.True(board.IsAlive(0, 2));
        Assert.False(board.IsAlive(1, 2));
    }

    [Fact]
    public void Load_HandlesCrlfAndBlankLines()
    {
        Board board = _format.Load("!Name\r\n\r\n.O\r\nO.\r\n");

        Assert.Equal(2, board.Width);
        Assert.Equal(2, board.Height);
        Assert.Equal(2, board.Population);
        Assert.True(board.IsAlive(1, 0));
        Assert.True(board.IsAlive(0, 1));
    }

    [Fact]
    public void Load_FieldWithOnlyDeadCells_ReturnsEmptyBoard()
    {
        Board board = _format.Load("..\n..");

        Assert.Equal(2, board.Width);
        Assert.Equal(2, board.Height);
        Assert.Equal(0, board.Population);
    }

    [Fact]
    public void Load_InvalidSymbol_ReportsLineNumber()
    {
        var exception = Assert.Throws<InvalidFigureFormatException>(() =>
            _format.Load("! comment\nO.\n.XO"));

        Assert.Contains("строка 3", exception.Message);
        Assert.Contains("X", exception.Message);
    }

    [Fact]
    public void Load_LowercaseO_IsRejected()
    {
        var exception = Assert.Throws<InvalidFigureFormatException>(() => _format.Load("OoO"));

        Assert.Contains("o", exception.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Load_EmptyOrNullText_ThrowsInvalidFigureFormatException(string? text)
    {
        var exception = Assert.Throws<InvalidFigureFormatException>(() => _format.Load(text!));

        Assert.Contains("нет ни одной строки поля", exception.Message);
    }

    [Fact]
    public void Save_WritesDotsAndUppercaseO()
    {
        Board board = Board.FromCells(3, 2, Topology.Bounded, new[]
        {
            new Cell(0, 0), new Cell(2, 1)
        });

        Assert.Equal("O..\n..O", _format.Save(board));
    }

    [Fact]
    public void Save_EmptyBoard_WritesOnlyDots()
    {
        Board board = Board.FromCells(2, 2, Topology.Bounded, Array.Empty<Cell>());

        Assert.Equal("..\n..", _format.Save(board));
    }

    [Fact]
    public void Save_TorusBoard_WritesOnlyCellsAndLoadsAsBounded()
    {
        Board torus = Board.FromCells(3, 1, Topology.Torus, new[]
        {
            new Cell(0, 0), new Cell(2, 0)
        });

        string saved = _format.Save(torus);
        Board loaded = _format.Load(saved);

        Assert.Equal("O.O", saved);
        Assert.Equal(Topology.Bounded, loaded.Topology);
        Assert.Equal(3, loaded.Width);
        Assert.Equal(1, loaded.Height);
        Assert.Equal(2, loaded.Population);
        Assert.True(loaded.IsAlive(0, 0));
        Assert.True(loaded.IsAlive(2, 0));
    }

    [Fact]
    public void Save_NullBoard_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _format.Save(null!));
    }
}
