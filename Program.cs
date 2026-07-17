using FU = BookBot.Util.FileUtil;
using ST = BookBot.Stats.Stats;
namespace BookBot
{
    class BookBotProgram
    {
        static void Main(string[] args)
        {
            /*if (args.Length < 1)
            {
                Console.WriteLine("No arguments provided.");
                Console.WriteLine("Usage: dotnet run <PathToBook>...");
                return;
            }
            System.Console.WriteLine();*/
            string projectRoot = 
            Path.GetFullPath(
                Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory, @"../../../"
                )
            );
            //string filePath = Path.Combine(projectRoot, args[0]);
            string filePath = Path.Combine(projectRoot, "books", "frankenstein.txt");
            string fileContent = FU.ReadFile(filePath);
            int words = ST.CountWords(fileContent);
            var charDict = ST.CountCharacters(fileContent);
            var sortedDict = charDict.OrderByDescending(entry => entry.Value).ToDictionary();
            PrintReport(filePath, words, sortedDict);
        }

        static void PrintReport(string path, int words, Dictionary<char, int> charDict)
        {
            System.Console.WriteLine("============ BOOKBOT ============");
            System.Console.Write($"Analyzing book found at {path}...\n");
            System.Console.WriteLine("----------- Word Count ----------");
            System.Console.Write($"Found {words} total words\n");
            System.Console.WriteLine("--------- Character Count -------");
            foreach (KeyValuePair<char, int> hit in charDict)
            {
                if (Char.IsLetter(hit.Key))
                {
                    System.Console.WriteLine($"{hit.Key}: {hit.Value}");
                }
            }
            System.Console.WriteLine("============= END ===============");
        }
    }
}