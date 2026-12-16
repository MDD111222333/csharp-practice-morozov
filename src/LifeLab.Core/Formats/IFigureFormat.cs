namespace LifeLab.Core;

public interface IFigureFormat
{
    Board Load(string text);

    string Save(Board board);
}
