using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections.Generic;

namespace EmailExtractorApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // настраиваем консоль для корректной работы с русским языком
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine("=== программа автоматического сбора e-mail адресов ===");
            Console.WriteLine("пожалуйста, введите полный путь к файлу:");

            // считываем путь к файлу от пользователя
            string inputPath = Console.ReadLine();

            // очищаем путь от случайных кавычек, если файл просто перетащили в консоль
            inputPath = inputPath.Trim('"', ' ');

            // проверяем, существует ли этот файл на компьютере
            if (!File.Exists(inputPath))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ошибка: указанный файл не найден! проверьте путь.");
                Console.ResetColor();
                return;
            }

            try
            {
                Console.WriteLine("\nсканируем файл и извлекаем электронные почты...");

                // читаем абсолютно весь текст из файла в одну большую строку
                string fileContent = File.ReadAllText(inputPath);

                // hashset защитит нас от дубликатов. одна почта запишется только один раз
                HashSet<string> uniqueEmails = new HashSet<string>();

                // мощное регулярное выражение для поиска e-mail.
                // оно ищет текст, содержащий буквы, цифры, точки, дефисы, затем знак @, 
                // затем домен и точку с зоной
                string emailPattern = @"[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}";

                // запускаем поиск всех совпадений в тексте файла
                MatchCollection matches = Regex.Matches(fileContent, emailPattern);

                foreach (Match match in matches)
                {
                    // приводим найденную почту к нижнему регистру
                    string cleanEmail = match.Value.ToLower().Trim();
                    
                    // добавляем в наш уникальный список
                    uniqueEmails.Add(cleanEmail);
                }

                // формируем путь для сохранения результата в ту же папку, где лежал оригинал
                string directory = Path.GetDirectoryName(inputPath);
                string newFileName = "извлеченные_email_" + Path.GetFileNameWithoutExtension(inputPath) + ".txt";
                string outputPath = Path.Combine(directory, newFileName);

                // сохраняем все найденные уникальные почты в файл
                File.WriteAllLines(outputPath, uniqueEmails);

                // выводим красивую статистику для заказчика
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n--- обработка успешно завершена! ---");
                Console.ResetColor();
                Console.WriteLine($"всего найдено e-mail адресов в тексте: {matches.Count}");
                Console.WriteLine($"из них уникальных (сохранено в файл): {uniqueEmails.Count}");
                Console.WriteLine($"удалено повторяющихся дубликатов: {matches.Count - uniqueEmails.Count}");
                Console.WriteLine($"\nчистый список почт сохранен по адресу:\n{outputPath}");

            }
            catch (Exception ex)
            {
                // обрабатываем любые непредвиденные ошибки ввода-вывода
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"произошла критическая ошибка: {ex.Message}");
                Console.ResetColor();
            }

            Console.WriteLine("\nнажмите любую клавишу для завершения программы...");
            Console.ReadKey();
        }
    }
}
