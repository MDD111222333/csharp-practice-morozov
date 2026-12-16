using LifeLab.Core;

namespace LifeLab.App;

public sealed class ConsoleMenu
{
    private const int AnimationDelayMs = 150;
    private readonly IFigureFormat _cellsFormat = new CellsFigureFormat();
    private readonly IFigureFormat _rleFormat = new RleFigureFormat();
    private readonly CycleAnalyzer _cycleAnalyzer = new();
    private Simulation _simulation = CreateDefaultSimulation();

    public void Run()
    {
        Console.WriteLine("LifeLab — клеточный автомат «Жизнь».");

        while (true)
        {
            PrintMenu();
            Console.Write("Команда: ");
            string? input = Console.ReadLine();
            if (input is null || input.Trim() == "0")
            {
                Console.WriteLine("Выход.");
                break;
            }

            try
            {
                Handle(input.Trim());
            }
            catch (LifeLabException exception)
            {
                Console.WriteLine($"Ошибка: {exception.Message}");
            }
            catch (UnauthorizedAccessException exception)
            {
                Console.WriteLine($"Не удалось прочитать/сохранить файл: {exception.Message}");
            }
            catch (IOException exception)
            {
                Console.WriteLine($"Не удалось прочитать/сохранить файл: {exception.Message}");
            }
            catch (ArgumentOutOfRangeException exception)
            {
                Console.WriteLine($"Ошибка: {exception.Message}");
            }
        }
    }

    private void PrintMenu()
    {
        Board board = _simulation.Current;
        string topology = board.Topology == Topology.Torus ? "тор" : "ограниченное поле";
        Console.WriteLine();
        Console.WriteLine("=== LifeLab ===");
        Console.WriteLine(
            $"Поколение {_simulation.Generation}, правило {_simulation.Rule}, " +
            $"поле {board.Width}×{board.Height}, {topology}");
        Console.WriteLine("1 — показать поле");
        Console.WriteLine("2 — шаг (1 поколение)");
        Console.WriteLine("3 — прокрутить N поколений с анимацией");
        Console.WriteLine("4 — показать статистику поколения");
        Console.WriteLine("5 — найти цикл (вымирание / стабильность / цикл)");
        Console.WriteLine("6 — откатить N шагов назад");
        Console.WriteLine("7 — задать правило B/S");
        Console.WriteLine("8 — загрузить поле из файла .cells или .rle");
        Console.WriteLine("9 — сохранить поле в файл .cells или .rle");
        Console.WriteLine("10 — новая симуляция (размер и топология)");
        Console.WriteLine("0 — выход");
    }

    private void Handle(string command)
    {
        switch (command)
        {
            case "1":
                PrintBoard(_simulation.Current);
                break;
            case "2":
                Board next = _simulation.Step();
                Console.WriteLine($"Поколение {_simulation.Generation}:");
                PrintBoard(next);
                break;
            case "3":
                RunGenerations();
                break;
            case "4":
                ShowStats();
                break;
            case "5":
                AnalyzeCycle();
                break;
            case "6":
                Rollback();
                break;
            case "7":
                ChangeRule();
                break;
            case "8":
                LoadFigure();
                break;
            case "9":
                SaveFigure();
                break;
            case "10":
                CreateNewSimulation();
                break;
            default:
                Console.WriteLine("Неизвестная команда. Введите число от 0 до 10.");
                break;
        }
    }

    private void RunGenerations()
    {
        if (!TryReadPositiveInt("Сколько поколений прокрутить: ", out int count))
        {
            Console.WriteLine("Нужно целое число больше нуля.");
            return;
        }

        for (int step = 1; step <= count; step++)
        {
            Board next = _simulation.Step();
            Console.WriteLine($"Поколение {_simulation.Generation}:");
            PrintBoard(next);
            if (step < count)
            {
                Thread.Sleep(AnimationDelayMs);
            }
        }
    }

    private void ShowStats()
    {
        GenerationStats stats = _simulation.GetStats();
        Console.WriteLine($"Поколение: {stats.Generation}");
        Console.WriteLine($"Популяция: {stats.Population}");
        Console.WriteLine($"Рождения: {stats.Births}, гибели: {stats.Deaths}");
        Console.WriteLine($"Плотность: {stats.Density:0.####}");
        if (stats.Bounds is null)
        {
            Console.WriteLine("Ограничивающий прямоугольник: нет");
        }
        else
        {
            Console.WriteLine(
                $"Ограничивающий прямоугольник: X {stats.Bounds.MinX}..{stats.Bounds.MaxX}, " +
                $"Y {stats.Bounds.MinY}..{stats.Bounds.MaxY}");
        }
    }

    private void AnalyzeCycle()
    {
        if (!TryReadPositiveInt("На сколько поколений анализировать: ", out int limit))
        {
            Console.WriteLine("Нужно целое число больше нуля.");
            return;
        }

        CycleAnalysisResult result = _cycleAnalyzer.Analyze(_simulation.Current, _simulation.Rule, limit);
        switch (result.Outcome)
        {
            case CycleOutcome.Cycle:
                Console.WriteLine(
                    $"Цикл: период {result.Period}, повтор на поколении {result.RepeatGeneration}.");
                break;
            case CycleOutcome.Stable:
                Console.WriteLine(
                    $"Стабильность: поле не меняется, период 1, повтор на поколении {result.RepeatGeneration}.");
                break;
            case CycleOutcome.Extinct:
                Console.WriteLine($"Вымирание на поколении {result.GenerationsChecked}.");
                break;
            case CycleOutcome.Undetermined:
                Console.WriteLine($"Не определено за {result.GenerationsChecked} поколений.");
                break;
        }
    }

    private void Rollback()
    {
        if (!TryReadPositiveInt("На сколько шагов откатить: ", out int steps))
        {
            Console.WriteLine("Нужно целое число больше нуля.");
            return;
        }

        _simulation.Rollback(steps);
        Console.WriteLine($"Откат выполнен, текущее поколение {_simulation.Generation}.");
        PrintBoard(_simulation.Current);
    }

    private void ChangeRule()
    {
        Console.Write("Правило в формате B<цифры>/S<цифры> (например B3/S23): ");
        string? text = Console.ReadLine();
        if (text is null)
        {
            return;
        }

        Rule rule = Rule.Parse(text.Trim());
        _simulation = new Simulation(_simulation.Current, rule);
        Console.WriteLine($"Правило установлено: {rule}. История сброшена, поколение 0.");
    }

    private void LoadFigure()
    {
        string? path = ReadPath("Путь к файлу .cells или .rle для загрузки: ");
        if (path is null)
        {
            return;
        }

        Board board = GetFormat(path).Load(File.ReadAllText(path));
        _simulation = new Simulation(board, _simulation.Rule);
        Console.WriteLine(
            $"Загружено поле {board.Width}×{board.Height}, живых клеток: {board.Population}. " +
            "История сброшена, поколение 0.");
    }

    private void SaveFigure()
    {
        string? path = ReadPath("Путь к файлу .cells или .rle для сохранения: ");
        if (path is null)
        {
            return;
        }

        File.WriteAllText(path, GetFormat(path).Save(_simulation.Current));
        Console.WriteLine($"Поле сохранено в файл {path}.");
    }

    private IFigureFormat GetFormat(string path)
    {
        return Path.GetExtension(path).Equals(".rle", StringComparison.OrdinalIgnoreCase)
            ? _rleFormat
            : _cellsFormat;
    }

    private void CreateNewSimulation()
    {
        if (!TryReadPositiveInt("Ширина поля: ", out int width) ||
            !TryReadPositiveInt("Высота поля: ", out int height))
        {
            Console.WriteLine("Размеры поля должны быть целыми числами больше нуля.");
            return;
        }

        Console.Write("Топология (1 — ограниченное поле, 2 — тор): ");
        string? choice = Console.ReadLine();
        Topology topology;
        if (choice == "1")
        {
            topology = Topology.Bounded;
        }
        else if (choice == "2")
        {
            topology = Topology.Torus;
        }
        else
        {
            Console.WriteLine("Неизвестная топология: введите 1 или 2.");
            return;
        }

        var cells = new List<Cell>();
        if (width >= 3)
        {
            int centerX = width / 2;
            int centerY = height / 2;
            cells.Add(new Cell(centerX - 1, centerY));
            cells.Add(new Cell(centerX, centerY));
            cells.Add(new Cell(centerX + 1, centerY));
        }

        Board board = Board.FromCells(width, height, topology, cells);
        _simulation = new Simulation(board, _simulation.Rule);
        Console.WriteLine($"Создана новая симуляция: блинкер в центре, поле {width}×{height}. История сброшена.");
    }

    private static bool TryReadPositiveInt(string prompt, out int value)
    {
        Console.Write(prompt);
        string? text = Console.ReadLine();
        return int.TryParse(text, out value) && value > 0;
    }

    private static string? ReadPath(string prompt)
    {
        Console.Write(prompt);
        string? path = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(path))
        {
            Console.WriteLine("Путь к файлу не может быть пустым.");
            return null;
        }

        return path.Trim();
    }

    private static Simulation CreateDefaultSimulation()
    {
        Board glider = Board.FromCells(10, 10, Topology.Bounded, new[]
        {
            new Cell(3, 2), new Cell(4, 3),
            new Cell(2, 4), new Cell(3, 4), new Cell(4, 4)
        });
        return new Simulation(glider, Rule.Parse("B3/S23"));
    }

    private static void PrintBoard(Board board)
    {
        string topology = board.Topology == Topology.Torus ? "тор" : "ограниченное поле";
        Console.WriteLine(
            $"Поле {board.Width}×{board.Height}, живых клеток: {board.Population}, топология: {topology}");

        for (int y = 0; y < board.Height; y++)
        {
            var row = new char[board.Width];
            for (int x = 0; x < board.Width; x++)
            {
                row[x] = board.IsAlive(x, y) ? 'O' : '.';
            }

            Console.WriteLine(new string(row));
        }
    }
}
