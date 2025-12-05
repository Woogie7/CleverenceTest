using Task3.LogParser;

if (args.Length < 2)
{
    Console.WriteLine("Использование: LogStandardizer <входной_файл> <выходной_файл>");
    return;
}

string inputFile = args[0];
string outputFile = args[1];
        
var parsers = new List<ILogParser>
{
    new LogFormat1Parser(),
    new LogFormat2Parser()
};
        
var processor = new LogProcessor(parsers);

try
{
    processor.Process(inputFile, outputFile);
    Console.WriteLine($"Обработка завершена. Стандартизированные логи сохранены в {outputFile}.");
    Console.WriteLine($"Невалидные записи сохранены в problems.txt.");
}
catch (FileNotFoundException)
{
    Console.WriteLine($"Ошибка: Файл не найден по пути {inputFile}");
}
catch (Exception ex)
{
    Console.WriteLine($"Непредвиденная ошибка: {ex.Message}");
}