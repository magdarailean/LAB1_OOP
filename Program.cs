using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        Logger.SetLevel(LogLevel.TRACE);

        Formatter.Format = "[%l] %n: %m";

        Formatter shopFormatter = new Formatter();
        ConsoleSink shopSink = new ConsoleSink();

        Logger shopLogger = new Logger("Shop", shopFormatter, shopSink);
        Logger managerLogger = new Logger("Manager", shopFormatter, shopSink);

        CommandReader reader = new CommandReader(shopLogger);
        string[] files = { "shop-monday.txt", "shop-tuesday.txt", "shop-extra.txt" };

        for (int i = 0; i < files.Length; i++)
        {
            Console.WriteLine($"\n{files[i]}");

            string path = Path.Combine(AppContext.BaseDirectory, files[i]);
            string[] lines = reader.Read(path);

            List<DisplayManager> managers = new List<DisplayManager>();
            List<Display> displays = new List<Display>();

            for (int j = 0; j < lines.Length; j++)
            {
                CommandParser.ParseCommand(lines[j], managers, displays,
                    shopLogger, managerLogger, j + 1);
            }
        }
    }
}