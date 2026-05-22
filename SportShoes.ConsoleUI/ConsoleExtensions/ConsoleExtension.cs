using ConsoleTables;
using SportShoes.Services.DTOs.Brand;
using SportShoes.Services.DTOs.Genre;
using SportShoes.Services.DTOs.Size;
using SportShoes.Services.DTOs.Sport;
using SportShoes.Services.DTOs.SportShoe;

namespace SportShoes.ConsoleUI.ConsoleExtensions
{
    public static class ConsoleExtension
    {
        public static int ReadIntOption(string message, List<int> options)
        {
            do
            {
                Console.Write(message);
                var input = Console.ReadLine();
                if (int.TryParse(input, out int selection) && options.Contains(selection))
                {
                    return selection;
                }
                Console.WriteLine("Invalid option...please try again!");
            } while (true);
        }
        public static int ReadIntOption(string message,
                                        string[] options)
        {
            do
            {
                PrintOptions(options);
                Console.Write(message);
                var input = Console.ReadLine();
                if (int.TryParse(input,out int selection) && selection <=options.Length && selection>0 )
                {
                    return selection - 1;
                }
                Console.WriteLine("Invalid option...please try again!");
                CleanScreen();
            } while (true);
        }
        public static void PrintOptions(string[] options)
        {
            for (int i = 0; i < options.Length; i++)
            {
                Console.WriteLine($"[{i+1}] {options[i]}");
            }
        }
        public static void CleanScreen()
        {
            Thread.Sleep(1500);
            Console.Clear();
        }
        public static void CleanScreen(string message)
        {
            Console.WriteLine(message);
            Console.ReadKey();
            Console.Clear();
        }
        public static void ShowErrors(List<string> errors)
        {
            foreach (var error in errors)
            {
                Console.WriteLine(error);
            }
            CleanScreen("Press ENTER to continue.....");
        }

        public static void ShowTable<T>(string[] tableProperties, List<T> list)
        {
            var table = new ConsoleTable(tableProperties);
            foreach (var item in list!)
            {
                switch (item)
                {
                    case BrandListDto brandDto:
                        table.AddRow(brandDto.BrandId, 
                                     brandDto.BrandName, 
                                     brandDto.Country);
                        break;
                    case SportListDto sportDto:
                        table.AddRow(sportDto.SportId, 
                                     sportDto.SportName);
                        break;
                    case SizeListDto sizeDto:
                        table.AddRow(sizeDto.SizeId, 
                                     sizeDto.Number);
                        break;
                    case GenreListDto genreDto:
                        table.AddRow(genreDto.GenreId, 
                                     genreDto.GenreName);
                        break;
                    case SportShoeListDto sportShoeDto:
                        table.AddRow(sportShoeDto.SportShoeId, 
                                     sportShoeDto.BrandName, 
                                     sportShoeDto.Model, 
                                     sportShoeDto.Size, 
                                     sportShoeDto.Price, 
                                     sportShoeDto.SportName, 
                                     sportShoeDto.GenreName, 
                                     sportShoeDto.ReleaseDate);
                        break;
                }
            }
            table.Write();
        }

        internal static string ReadString(string message)
        {
            do
            {
                Console.Write(message);
                var value = Console.ReadLine();
                if (!string.IsNullOrEmpty(value))
                {
                    return value;
                }
                Console.WriteLine("You must enter some text, please try again");
                CleanScreen();
            } while (true);
        }

        internal static decimal ReadDecimal(string v)
        {
            do
            {
                Console.Write(v);
                if (decimal.TryParse(Console.ReadLine(),out decimal number) && number>0)
                {
                    return number;
                }
                Console.WriteLine("You must enter a numeric value and it must be greater than zero.");
                CleanScreen();
            } while (true);
        }
    }
}
