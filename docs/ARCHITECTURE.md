# Архитектура: LifeLab — «Жизнь+»: клеточные автоматы с аналитикой поколений

## 1. Обзор

LifeLab — консольная программа для клеточного автомата: пользователь задаёт поле, правило `B/S` и топологию (ограниченное поле или тор), переходит к следующим поколениям, смотрит аналитику, ищет цикл, загружает и сохраняет фигуры `.cells` и RLE и откатывается по истории. Вся бизнес-логика находится в `LifeLab.Core`, а `LifeLab.App` — тонкая консольная оболочка (меню, ввод-вывод, задержка анимации). Связь односторонняя: `App` и `Tests` зависят от `Core`, а `Core` ничего не знает о консоли, файлах и тестах. Сценарии проверки описаны в `docs/STORIES.md` (US-01…US-08, TS-01…TS-20).

## 2. Структура решения

| Проект | Тип | Ответственность | Зависит от |
|---|---|---|---|
| `src/LifeLab.Core` | classlib (`net10.0`) | Бизнес-логика: правило, поле, эволюция, аналитика, детектор цикла, история, разбор/запись `.cells` и RLE, исключения | — |
| `src/LifeLab.App` | console (`net10.0`) | Меню, ввод-вывод, анимация, чтение/запись файлов; вызывает `Core` | `LifeLab.Core` |
| `tests/LifeLab.Tests` | xUnit (`net10.0`) | Модульные и сценарные тесты (Test Stories) | `LifeLab.Core` |

**Правило зависимостей:** `Core` не зависит ни от `App`, ни от `Tests`, не использует `Console`, UI, сеть и файловый ввод-вывод. `App` читает и пишет файл через `File.*`, но передаёт `Core` только строку. `App` и `Tests` не зависят друг от друга; `Tests` ссылается только на `Core`, поэтому покрытие CI считает именно `Core`.

Версия SDK закреплена в `global.json` (`10.0.403`), чтобы локальная сборка совпадала с CI (`net10.0`).

## 3. Компоненты

```mermaid
flowchart LR
    User(["Пользователь"]) --> Menu

    subgraph App["LifeLab.App — консоль"]
        Menu["ConsoleMenu"]
        FileIo["File.* — чтение и запись"]
    end

    subgraph Core["LifeLab.Core — бизнес-логика"]
        Rule["Rule"]
        Board["Board"]
        Sim["Simulation"]
        Stats["GenerationAnalyzer"]
        Cycle["CycleAnalyzer"]
        Format["IFigureFormat / CellsFigureFormat / RleFigureFormat"]
        History["История: List снимков Board"]
    end

    Menu --> Sim
    Menu --> Cycle
    Menu --> Format
    FileIo --> Format
    Sim --> Rule
    Sim --> Board
    Sim --> Stats
    Sim --> History
    Cycle --> Rule
    Cycle --> Board
    Stats --> Board
    Format --> Board
    Tests["LifeLab.Tests"] --> Rule
    Tests --> Board
    Tests --> Sim
    Tests --> Cycle
    Tests --> Stats
    Tests --> Format
```

`ConsoleMenu` принимает команды и вызывает `Core`; ошибки `Core` превращает в понятное сообщение и возвращает пользователя в меню. Формат выбирается в `App` по расширению файла: `.rle` — `RleFigureFormat`, иначе `CellsFigureFormat`; `File.*` только читает/пишет текст, а разбор и сборка формата выполняются в `Core`.

## 4. Модель предметной области

Главные сущности: `Board` — неизменяемый снимок поля с живыми клетками и топологией; `Rule` — правило рождения/выживания; `Simulation` — текущее поколение, правило и история снимков; `GenerationAnalyzer` и `CycleAnalyzer` — чистые вычисления поверх `Board`/`Rule`; `IFigureFormat` — контракт формата фигуры. `Board` сравнивается по значению (размер, топология и множество живых клеток), поэтому его можно использовать как ключ словаря в детекторе цикла.

```mermaid
classDiagram
    class Cell {
        <<record>>
        +int X
        +int Y
    }

    class Topology {
        <<enumeration>>
        Bounded
        Torus
    }

    class Rule {
        +IReadOnlySet~int~ Birth
        +IReadOnlySet~int~ Survive
        +Parse(string text) Rule
        +NextState(bool alive, int liveNeighbors) bool
        +ToString() string
    }

    class Board {
        +int Width
        +int Height
        +Topology Topology
        +IReadOnlySet~Cell~ Alive
        +int Population
        +IsAlive(int x, int y) bool
        +Next(Rule rule) Board
        +FromCells(int width, int height, Topology topology, IEnumerable~Cell~ cells) Board
    }

    class Simulation {
        -List~Board~ _history
        +Rule Rule
        +int Generation
        +Board Current
        +IReadOnlyList~Board~ History
        +Step() Board
        +Rollback(int steps) void
        +GetStats() GenerationStats
    }

    class GenerationAnalyzer {
        +AnalyzeInitial(Board current) GenerationStats
        +AnalyzeStep(Board previous, Board current, int generation) GenerationStats
    }

    class GenerationStats {
        <<record>>
        +int Generation
        +int Population
        +int Births
        +int Deaths
        +double Density
        +BoundingBox? Bounds
    }

    class BoundingBox {
        <<record>>
        +int MinX
        +int MinY
        +int MaxX
        +int MaxY
    }

    class CycleAnalyzer {
        +Analyze(Board initial, Rule rule, int maxGenerations) CycleAnalysisResult
    }

    class CycleOutcome {
        <<enumeration>>
        Extinct
        Stable
        Cycle
        Undetermined
    }

    class CycleAnalysisResult {
        <<record>>
        +CycleOutcome Outcome
        +int? Period
        +int? RepeatGeneration
        +int GenerationsChecked
    }

    class IFigureFormat {
        <<interface>>
        +Load(string text) Board
        +Save(Board board) string
    }

    class CellsFigureFormat {
        +Load(string text) Board
        +Save(Board board) string
    }

    class RleFigureFormat {
        +Load(string text) Board
        +Save(Board board) string
    }

    class LifeLabException
    class InvalidRuleException
    class InvalidFigureFormatException
    class CannotRollbackException

    Simulation "1" o-- "*" Board : история
    Simulation --> Rule : правило
    Simulation ..> GenerationAnalyzer : аналитика
    Simulation ..> CannotRollbackException : откат невозможен
    Board --> Cell : живые клетки
    Board --> Topology : топология
    Board ..> Rule : следующее поколение
    GenerationAnalyzer ..> GenerationStats : создаёт
    GenerationStats --> BoundingBox : границы
    CycleAnalyzer --> Board : перебирает состояния
    CycleAnalyzer --> Rule : применяет правило
    CycleAnalyzer ..> CycleAnalysisResult : возвращает
    CycleAnalysisResult --> CycleOutcome : исход
    IFigureFormat <|.. CellsFigureFormat : реализует
    IFigureFormat <|.. RleFigureFormat : реализует
    CellsFigureFormat ..> Board : создаёт и читает
    RleFigureFormat ..> Board : создаёт и читает
    Rule ..> InvalidRuleException : ошибка разбора
    CellsFigureFormat ..> InvalidFigureFormatException : ошибка формата
    RleFigureFormat ..> InvalidFigureFormatException : ошибка формата
    LifeLabException <|-- InvalidRuleException
    LifeLabException <|-- InvalidFigureFormatException
    LifeLabException <|-- CannotRollbackException
```

Пояснения к связям: `Simulation` хранит список снимков `Board`, по индексу которого восстанавливает состояние при откате; `GenerationAnalyzer` не хранит состояние и вызывается из `Simulation.GetStats()`. `CycleAnalyzer` не меняет `Simulation`, а прогоняет собственную временную цепочку поколений. Все три пользовательских исключения наследуются от `LifeLabException`.

## 5. Ключевой сценарий

На примере US-01 и US-02: пользователь задаёт правило, делает шаг и получает статистику; показаны и успешный путь, и ошибка разбора правила.

```mermaid
sequenceDiagram
    actor U as Пользователь
    participant M as ConsoleMenu
    participant R as Rule
    participant S as Simulation
    participant B as Board
    participant A as GenerationAnalyzer

    U->>M: «Задать правило B36/S23»
    M->>R: Parse("B36/S23")
    alt Корректная строка
        R-->>M: Rule
        M->>S: new Simulation(board, rule)
        U->>M: «Шаг»
        M->>S: Step()
        S->>B: Next(rule)
        B-->>S: новый снимок Board
        S->>S: добавить снимок в историю
        S-->>M: Board
        M->>S: GetStats()
        S->>A: AnalyzeStep(previous, current, generation)
        A-->>S: GenerationStats
        S-->>M: GenerationStats
        M-->>U: поле и статистика поколения
    else Некорректная строка
        R-->>M: InvalidRuleException
        M-->>U: «Некорректное правило: …»
    end
```

## 6. Состояния

Диаграмма показывает исходы `CycleAnalyzer.Analyze` для US-05. Проверка идёт по поколениям, пока не появится повтор, поле не станет пустым или не закончится лимит `maxGenerations`.

```mermaid
stateDiagram-v2
    [*] --> Checking
    Checking --> Checking: следующее поколение новое
    Checking --> Extinct: поле стало пустым
    Checking --> Stable: состояние повторилось через 1 шаг (период 1)
    Checking --> Cycle: состояние повторилось через период больше 1
    Checking --> Undetermined: лимит поколений исчерпан
    Extinct --> [*]
    Stable --> [*]
    Cycle --> [*]
    Undetermined --> [*]
```

`Stable` — это цикл периода 1, но он возвращается отдельным исходом, чтобы интерфейс мог написать «стабильность». Для `Cycle` и `Stable` заполнены `Period` и `RepeatGeneration`; для `Extinct` — номер поколения, на котором поле стало пустым; для `Undetermined` — `GenerationsChecked = maxGenerations` и `Period = null`. Исключений при исчерпании лимита нет.

## 7. Структуры данных и алгоритмы

| Где | Что выбрано | Почему | Сложность |
|---|---|---|---|
| Поле `Board` | Неизменяемый снимок: размеры, топология и `HashSet<Cell>` живых клеток | Быстрая проверка клетки и сравнение; снимок нельзя случайно изменить через историю | Проверка `IsAlive` — O(1), память снимка — O(P) |
| Следующее поколение | Полный обход всех клеток `W×H`, для каждой считаются 8 соседей; для `Bounded` сосед за краем мёртв, для `Torus` координаты зациклены | Простой и понятный код без пропуска кандидатов; поля маленькие, скорость не важна | O(W·H) на поколение |
| Равенство `Board` | Сравнение размеров, топологии и множеств клеток; хеш по множеству не зависит от порядка | Нужно для тестов и как ключ `Dictionary` в детекторе цикла | O(P) на сравнение |
| История `Simulation` | `List<Board>` — снимок на каждое поколение; индекс равен номеру поколения | Откат — переход к элементу списка и удаление будущих; просто и надёжно | Доступ O(1), обрезка будущего O(k) |
| Детектор цикла `CycleAnalyzer` | `Dictionary<Board, int>`: состояние → поколение первого появления | Сразу находит первый повтор и вычисляет период; лимит защищает от бесконечного цикла | O(G·(W·H + P)) по времени, O(G·P) по памяти |
| Аналитика `GenerationAnalyzer` | Один проход по множествам живых клеток текущего и предыдущего снимков | Рождения, гибели, плотность и границы считаются за один проход | O(P) |
| Формат `.cells` | Разбор строк: `!` — комментарий, строки из `.` и `O`; ширина — максимум длин строк, высота — число строк поля. Топология в файле не хранится: `Load` создаёт поле с ограниченной топологией, `Save` пишет только размер и клетки | Формат простой и текстовый; не нужны регулярные выражения и временные файлы | O(длина текста) |
| Формат RLE | Заголовок `x = W, y = H, rule = ...` (комментарии `#` пропускаются), тело: `N` + `o`/`b` — серия живых/мёртвых клеток, `$` — переход к следующей строке, `!` — конец; топология при загрузке ограниченная | Компактная запись и совместимость с каталогами фигур; разбор вручную без внешних библиотек | O(длина текста) |

## 8. Паттерны и принципы

| Паттерн или принцип | Где | Зачем |
|---|---|---|
| Разделение слоёв | `LifeLab.Core` и `LifeLab.App` | Бизнес-логика не знает про консоль и файлы, её можно тестировать отдельно |
| Strategy | `IFigureFormat`, `CellsFigureFormat`, `RleFigureFormat` | Форматы `.cells` и RLE подключаются как реализации контракта; меню выбирает формат по расширению файла |
| Неизменяемые объекты-значения | `Cell`, `Rule`, `Board`, `GenerationStats`, `BoundingBox` | История и детектор цикла работают со стабильными снимками; сравнение по значению |
| Фабричные методы с проверкой | `Rule.Parse`, `Board.FromCells` | Нельзя создать правило или поле в некорректном состоянии |
| Чистые функции | `GenerationAnalyzer`, `CycleAnalyzer` | Результат зависит только от входа, легко тестировать и повторять |
| Фасад для сценария | `Simulation` | Скрывает шаг, историю, откат и расчёт статистики за небольшим набором методов |

Осознанно не используем DI-контейнер, базу данных, события и наследование для топологий: для соло-проекта это лишняя сложность.

## 9. Ошибки и валидация

| Ситуация | Исключение или результат | Что видит пользователь |
|---|---|---|
| Некорректное правило: `B9/S23`, `3/23`, `B3-S23`, пустая строка, `B/S`, повтор цифры `B33/S23` | `InvalidRuleException` | «Некорректное правило "…": …» и возврат в меню |
| В `.cells` посторонний символ или нет ни одной строки поля | `InvalidFigureFormatException` | «Ошибка файла: …» с указанием строки или причины |
| В RLE неизвестный символ, нет `!`, неверный заголовок, серия 0 или строка за пределами поля | `InvalidFigureFormatException` | «Ошибка RLE: …» и возврат в меню |
| Файл не найден или нет прав на чтение/запись | `IOException` / `UnauthorizedAccessException` (ловит `App`) | «Не удалось прочитать/сохранить файл: …» |
| Откат при поколении 0 или на число шагов больше доступного | `CannotRollbackException` | «Нельзя откатиться на N шагов: доступно M» |
| Некорректный размер поля, координаты клетки вне поля, неположительное число шагов отката в `Core` | `ArgumentOutOfRangeException` | В меню проверяется до вызова `Core`; показывается подсказка |
| Неизвестная команда или не число в меню | Без исключения `Core`, проверяет `App` | «Неизвестная команда» или «Введите число» |
| Пустое поле при запросе аналитики | Не ошибка: популяция 0, плотность 0, границы `null` | Понятная статистика нулевого поля |
| Лимит поколений исчерпан в детекторе цикла | Не ошибка: `CycleOutcome.Undetermined` | «Не определено за N поколений» |

Все собственные исключения наследуются от `LifeLabException`, поэтому `ConsoleMenu` ловит их одним блоком и печатает `Message`. Проверка входных данных находится в `Core` (правило, формат, откат), а разбор пользовательских команд и чисел — в `App`.

## 10. Тестируемость

| Внешняя зависимость | Абстракция | В тестах |
|---|---|---|
| Консольный ввод-вывод | `Core` не использует `Console` | Тесты вызывают классы `Core` напрямую; меню проверяется вручную на демонстрации |
| Файлы | Чтение/запись в `App`, формат — `IFigureFormat` со строками | В тестах строки в памяти, временные файлы не нужны |
| Время и задержка анимации | Задержка только в `App`; в `Core` времени нет | Тесты не ждут и всегда детерминированы |
| Случайность | Не используется | Повторный запуск даёт тот же результат |

**Что и как тестируем:** модульные тесты проверяют `Rule.Parse`, `Board.Next` на обеих топологиях, `GenerationAnalyzer`, `CycleAnalyzer`, `Simulation.Rollback` и форматы `.cells`/RLE; сценарные тесты лежат в `tests/LifeLab.Tests/Scenarios/` в классах `RuleScenarios`, `EvolutionScenarios`, `FileScenarios`, `AnalyticsScenarios`, `CycleScenarios`, `HistoryScenarios`, `RleScenarios`. У каждого метода-сценария есть атрибуты `[Trait("Story", "US-xx")]` и `[Trait("TestStory", "TS-xx")]`, как в матрице `docs/STORIES.md`; на каждую Test Story приходится один автотест. Покрытие строк `Core` измеряется в CI (`coverlet.collector` + ReportGenerator) и держится не ниже 70 %.

## 11. Решения и компромиссы

| # | Решение | Альтернативы | Почему так |
|---|---|---|---|
| 1 | Неизменяемый `Board` со снимками в `List<Board>` | Изменяемое поле и журнал обратных операций | Откат и поиск цикла становятся простыми и надёжными; для маленьких полей памяти достаточно |
| 2 | Полный обход `W×H` для следующего поколения | Разреженный подсчёт только вокруг живых клеток | Проще реализовать и объяснить, меньше ошибок на кромке и торе |
| 3 | В Must-объёме только `.cells` | Сначала RLE или оба формата сразу | `.cells` проще и покрывает US-03; `IFigureFormat` оставляет место для RLE (US-08) без переделки |
| 4 | Формат и правила в `Core`, файлы и консоль в `App` | Читать файлы и писать в консоль прямо в `Core` | `Core` тестируется без окружения и не тянет UI-зависимости |
| 5 | Детектор цикла с явным лимитом и словарём состояний | Крутить симуляцию до повтора без ограничения | Нет риска зависания; лимит даёт понятный исход «не определено» |
| 6 | xUnit и атрибуты `Trait` | NUnit и `Category` | `Trait` прямо указан в требованиях к тестам; xUnit есть в шаблоне и CI |
| 7 | Закрепить SDK в `global.json` (`10.0.403`) | Брать SDK по умолчанию | На машине по умолчанию выбирается preview-версия, а CI собирает `net10.0` |
