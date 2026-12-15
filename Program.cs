using System.Text;
using Lab3.Task1_Adapter;

Console.OutputEncoding = Encoding.UTF8;

RunTask1();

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