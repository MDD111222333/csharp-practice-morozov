using System.Collections.Frozen;

namespace LifeLab.Core;

public sealed class Rule
{
    private Rule(IReadOnlySet<int> birth, IReadOnlySet<int> survive)
    {
        Birth = birth;
        Survive = survive;
    }

    public IReadOnlySet<int> Birth { get; }

    public IReadOnlySet<int> Survive { get; }

    public static Rule Parse(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new InvalidRuleException("Правило не может быть пустым.");
        }

        var parts = text.Split('/');
        if (parts.Length != 2 || !parts[0].StartsWith('B') || !parts[1].StartsWith('S'))
        {
            throw new InvalidRuleException(
                $"Некорректное правило \"{text}\": ожидается формат B<цифры>/S<цифры>.");
        }

        var birthDigits = parts[0][1..];
        var surviveDigits = parts[1][1..];
        if (birthDigits.Length == 0 && surviveDigits.Length == 0)
        {
            throw new InvalidRuleException(
                $"Некорректное правило \"{text}\": нужна хотя бы одна цифра в части рождения или выживания.");
        }

        return new Rule(
            ParseDigits(text, birthDigits, "рождение"),
            ParseDigits(text, surviveDigits, "выживание"));
    }

    public bool NextState(bool alive, int liveNeighbors)
    {
        return alive ? Survive.Contains(liveNeighbors) : Birth.Contains(liveNeighbors);
    }

    public override string ToString()
    {
        return $"B{string.Concat(Birth.Order())}/S{string.Concat(Survive.Order())}";
    }

    private static IReadOnlySet<int> ParseDigits(string text, string digits, string partName)
    {
        var values = new HashSet<int>();
        foreach (char symbol in digits)
        {
            if (symbol < '0' || symbol > '8')
            {
                throw new InvalidRuleException(
                    $"Некорректное правило \"{text}\": в части \"{partName}\" недопустимый символ '{symbol}' — нужны цифры от 0 до 8.");
            }

            int value = symbol - '0';
            if (!values.Add(value))
            {
                throw new InvalidRuleException(
                    $"Некорректное правило \"{text}\": в части \"{partName}\" повторяется цифра {symbol}.");
            }
        }

        return values.ToFrozenSet();
    }
}
