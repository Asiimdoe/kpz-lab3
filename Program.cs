using System.Text;
using Lab3.Task1_Adapter;
using Lab3.Task2_Decorator;
using Lab3.Task3_Bridge;
using Lab3.Task4_Proxy;
using Lab3.Task5_Composite;
using Lab3.Task6_Flyweight;

Console.OutputEncoding = Encoding.UTF8;

RunTask1();
RunTask2();
RunTask3();
RunTask4();
RunTask5();
RunTask6();

static void RunTask1()
{
    Console.WriteLine("--- Завдання 1 (Adapter) ---");

    var consoleLogger = new Logger();
    consoleLogger.Log("Програма запущена");
    consoleLogger.Warn("Низький рівень пам'яті");
    consoleLogger.Error("Не вдалося підключитись до БД");

    string logPath = Path.Combine(AppContext.BaseDirectory, "app.log");
    if (File.Exists(logPath))
        File.Delete(logPath);

    var writer = new FileWriter(logPath);
    Logger fileLogger = new FileLoggerAdapter(writer);

    fileLogger.Log("Запис у файл через адаптер");
    fileLogger.Warn("Попередження у файлі");
    fileLogger.Error("Помилка у файлі");

    Console.WriteLine($"Вміст файлу {Path.GetFileName(logPath)}:");
    Console.WriteLine(File.ReadAllText(logPath).TrimEnd());
    Console.WriteLine();
}

static void RunTask2()
{
    Console.WriteLine("--- Завдання 2 (Decorator) ---");

    IHero warrior = new Warrior("Роман");
    warrior = new ArmorDecorator(warrior, "Залізна броня", 12);
    warrior = new WeaponDecorator(warrior, "Дворучний меч", 18);

    IHero mage = new Mage("Олена");
    mage = new ArmorDecorator(mage, "Плащ мага", 5);
    mage = new ArtifactDecorator(mage, "Вогняний посох", 15);
    mage = new ArtifactDecorator(mage, "Кільце мани", 10, 2);

    IHero palladin = new Palladin("Богдан");
    palladin = new ArmorDecorator(palladin, "Сталеві лати", 15);
    palladin = new WeaponDecorator(palladin, "Бойовий молот", 14);
    palladin = new ArtifactDecorator(palladin, "Оберіг захисту", 8, 5);
    palladin = new ArtifactDecorator(palladin, "Старий талісман", 4, 6);

    foreach (var hero in new[] { warrior, mage, palladin })
    {
        Console.WriteLine(hero.GetDescription());
        Console.WriteLine($"  ATK: {hero.Attack}, DEF: {hero.Defense}, MAG: {hero.Magic}");
    }

    Console.WriteLine();
}

static void RunTask3()
{
    Console.WriteLine("--- Завдання 3 (Bridge) ---");

    IRenderer vector = new VectorRenderer();
    IRenderer raster = new RasterRenderer();

    Shape[] shapes =
    {
        new Circle(vector),
        new Circle(raster),
        new Square(vector),
        new Square(raster),
        new Triangle(vector),
        new Triangle(raster)
    };

    foreach (var shape in shapes)
    {
        shape.Draw();
    }

    Console.WriteLine();
}

static void RunTask4()
{
    Console.WriteLine("--- Завдання 4 (Proxy) ---");

    string samplePath = Path.Combine(AppContext.BaseDirectory, "Task4_Proxy", "sample.txt");
    string secretPath = Path.Combine(AppContext.BaseDirectory, "Task4_Proxy", "secret.txt");

    ISmartTextReader baseReader = new SmartTextReader();
    ISmartTextReader checkedReader = new SmartTextChecker(baseReader);
    ISmartTextReader lockedReader = new SmartTextReaderLocker(checkedReader, @"secret.*\.txt$");

    Console.WriteLine("Читаємо дозволений файл (sample.txt):");
    char[][] lines = lockedReader.ReadText(samplePath);
    foreach (var line in lines)
    {
        Console.WriteLine("  " + new string(line));
    }

    Console.WriteLine("Пробуємо прочитати заборонений файл (secret.txt):");
    lockedReader.ReadText(secretPath);

    Console.WriteLine();
}

static void RunTask5()
{
    Console.WriteLine("--- Завдання 5 (Composite - LightHTML) ---");

    var box = new LightElementNode("div", DisplayType.Block, ClosingType.Paired);
    box.AddClass("container");
    box.AddClass("list-box");

    var title = new LightElementNode("h2", DisplayType.Block, ClosingType.Paired);
    title.AddChild(new LightTextNode("Список справ"));

    var hr = new LightElementNode("hr", DisplayType.Block, ClosingType.SelfClosing);

    var list = new LightElementNode("ul", DisplayType.Block, ClosingType.Paired);
    list.AddClass("todo-list");

    string[] items = { "Зробити лабу 3", "Купити хліб", "Повторити патерни" };
    foreach (var item in items)
    {
        var li = new LightElementNode("li", DisplayType.Block, ClosingType.Paired);
        li.AddChild(new LightTextNode(item));
        list.AddChild(li);
    }

    box.AddChild(title);
    box.AddChild(hr);
    box.AddChild(list);

    Console.WriteLine($"ChildCount у div: {box.ChildCount}, у ul: {list.ChildCount}");
    Console.WriteLine("OuterHTML:");
    Console.WriteLine(box.OuterHTML);
    Console.WriteLine("InnerHTML (ul):");
    Console.WriteLine(list.InnerHTML);

    Console.WriteLine("\n--- ЛР4 Завдання 3 (Observer - EventListeners) ---");
    var button = new LightElementNode("button", DisplayType.Inline, ClosingType.Paired);
    button.AddClass("btn-save");
    button.AddChild(new LightTextNode("Зберегти"));
    box.AddChild(button);

    Action<LightElementNode> onClickFirst = el =>
        Console.WriteLine($"[click #1] Натиснули на <{el.TagName}> ({el.InnerHTML})");
    Action<LightElementNode> onClickSecond = el =>
        Console.WriteLine($"[click #2] Лог кліку по класах: {string.Join(", ", el.CssClasses)}");

    button.AddEventListener("click", onClickFirst);
    button.AddEventListener("click", onClickSecond);
    button.AddEventListener("mouseover", el =>
        Console.WriteLine($"[mouseover] Курсор наведено на <{el.TagName}>"));

    title.AddEventListener("mouseover", el =>
        Console.WriteLine($"[mouseover] Навели на заголовок: {el.InnerHTML}"));

    button.TriggerEvent("mouseover");
    button.TriggerEvent("click");
    title.TriggerEvent("mouseover");

    button.RemoveEventListener("click", onClickSecond);
    Console.WriteLine("Після видалення другого обробника click:");
    button.TriggerEvent("click");
    Console.WriteLine();
}

static void RunTask6()
{
    Console.WriteLine("--- Завдання 6 (Flyweight) ---");

    string bookPath = Path.Combine(AppContext.BaseDirectory, "Task6_Flyweight", "book.txt");
    string[] lines = File.ReadAllLines(bookPath);

    // прогрів JIT перед заміром
    string[] warmup = lines.Take(10).ToArray();
    BookHtmlBuilder.BuildRegularTree(warmup);
    BookHtmlBuilder.BuildFlyweightTree(warmup, new LightElementTypeFactory());

    long regularBytes = MeasureRegularTree(lines, out int regularNodes);
    long flyweightBytes = MeasureFlyweightTree(lines, out int flyweightNodes, out int cachedTypes, out List<string> preview);

    long savedBytes = regularBytes - flyweightBytes;
    double savedPercent = regularBytes > 0 ? (double)savedBytes / regularBytes * 100.0 : 0;

    Console.WriteLine($"Рядків у книзі: {lines.Length}");
    Console.WriteLine($"Елементів у дереві: {regularNodes} (Flyweight: {flyweightNodes})");
    Console.WriteLine($"Унікальних Flyweight-типів: {cachedTypes}");
    Console.WriteLine($"Звичайне дерево: {regularBytes} байт ({regularBytes / 1024.0:F1} КБ)");
    Console.WriteLine($"Flyweight дерево: {flyweightBytes} байт ({flyweightBytes / 1024.0:F1} КБ)");
    Console.WriteLine($"Економія: {savedBytes} байт ({savedPercent:F1}%)");

    Console.WriteLine("\nПерші 10 елементів:");
    foreach (var html in preview)
    {
        Console.WriteLine("  " + html);
    }

    Console.WriteLine();
}

static long MeasureRegularTree(string[] lines, out int nodeCount)
{
    GC.Collect();
    GC.WaitForPendingFinalizers();
    GC.Collect();
    long before = GC.GetTotalMemory(true);

    var tree = BookHtmlBuilder.BuildRegularTree(lines);

    GC.Collect();
    GC.WaitForPendingFinalizers();
    GC.Collect();
    long after = GC.GetTotalMemory(true);

    nodeCount = tree.ChildCount;
    GC.KeepAlive(tree);
    return after - before;
}

static long MeasureFlyweightTree(string[] lines, out int nodeCount, out int cachedTypes, out List<string> preview)
{
    var factory = new LightElementTypeFactory();

    GC.Collect();
    GC.WaitForPendingFinalizers();
    GC.Collect();
    long before = GC.GetTotalMemory(true);

    var tree = BookHtmlBuilder.BuildFlyweightTree(lines, factory);

    GC.Collect();
    GC.WaitForPendingFinalizers();
    GC.Collect();
    long after = GC.GetTotalMemory(true);

    nodeCount = tree.ChildCount;
    cachedTypes = factory.CachedTypesCount;
    preview = tree.Children.Take(10).Select(n => n.OuterHTML).ToList();

    GC.KeepAlive(tree);
    GC.KeepAlive(factory);
    return after - before;
}
