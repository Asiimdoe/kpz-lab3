using System.Text;
using Lab3.Task1_Adapter;
using Lab3.Task2_Decorator;
using Lab3.Task3_Bridge;
using Lab3.Task4_Proxy;

Console.OutputEncoding = Encoding.UTF8;

RunTask1();
RunTask2();
RunTask3();
RunTask4();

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