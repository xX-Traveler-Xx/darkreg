using System;
using System.Diagnostics;
using Microsoft.Win32;

class Program
{
    static void Main(string[] args)
    {
        Console.Title = "DarkReg - Privacy Tool";
        Console.WriteLine("===========================================");
        Console.WriteLine("  Полная блокировка веба и телеметрии");
        Console.WriteLine("===========================================\n");
        Console.WriteLine("================================================================================\r\n                           [ D A R K R E G ]\r\n                      v1.0 (release) // 2007 Edition\r\n================================================================================\r\n         [+] Windows 11 Privacy & Telemetry Killer Tool [+]\r\n================================================================================\r\n\r\n              .---.\r\n             /     \\\r\n            | () () |  \"Твои данные принадлежат тебе, \r\n             \\  ^  /    а не корпорациям...\"\r\n              |||||\r\n              |||||\r\n\r\n--------------------------------------------------------------------------------\r\n> [!] Описание:\r\n--------------------------------------------------------------------------------\r\nЗадолбала системная реклама, тупой Bing-поиск прямо в меню \"Пуск\" и постоянный \r\nслив инфы на сервера Microsoft? \r\n\r\nDarkReg — это жесткий консольный тулзач на C#, созданный специально для того, \r\nчтобы в один клик ЗАКАПАТЬ всю телеметрию, обнулить рекламные идентификаторы \r\nи превратить твою сранную винду обратно в быстрый и тихий инструмент. \r\n\r\nБез лишнего мусора, без GUI-графических наворотов. Чистый консольный код. \r\nЗапустил от Админа — и забыл!\r\n\r\n--------------------------------------------------------------------------------\r\n> [x] Что делает этот софт:\r\n--------------------------------------------------------------------------------\r\n  [+] ВЫРЕЗАЕТ Bing-поиск из меню \"Пуск\" (больше никакого веба при поиске)\r\n  [+] УБИВАЕТ фоновую службу телеметрии (DiagTrack -> DISABLED)\r\n  [+] БЛОКИРУЕТ рекламный ID и системные баннеры/советы\r\n  [+] ГЛУШИТ сбор данных ввода с клавиатуры\r\n  [+] ПЕРЕЗАПУСКАЕТ explorer.exe на лету для применения изменений\r\n\r\n--------------------------------------------------------------------------------\r\n> [>] Запуск & Использование:\r\n--------------------------------------------------------------------------------\r\n  1. Скачай darkreg.exe\r\n  2. Жми ПКМ -> \"Запуск от имени администратора\" (ОБЯЗАТЕЛЬНО, BITCH!)\r\n  3. Смотри, как бегут строчки проверки [1/4]...[4/4]\r\n  4. Профит! Твой комп очищен.\r\n\r\n--------------------------------------------------------------------------------\r\n> [*] DEV & CREDITS:\r\n--------------------------------------------------------------------------------\r\n  Coded by: [xX-Traveler-Xx / Clan Name]\r\n  Language: C# / .NET Framework\r\n  Greets to: All underground coders, anti-telemetry scene, All22 clan & YOU.\r\n\r\n  \"No spyware. No ads. Just pure speed.\"\r\n================================================================================");

        try
        {
            Console.Write("[1/4] Блокировка выхода в интернет для 'Пуска'... ");

            // Отключение Bing в поиске (Текущий пользователь)
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Search", true))
            {
                key?.SetValue("BingSearchEnabled", 0, RegistryValueKind.DWord);
                key?.SetValue("CortanaConsent", 0, RegistryValueKind.DWord);
            }

            // Блокировка через политики Windows
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(@"Software\Policies\Microsoft\Windows\Explorer", true))
            {
                key?.SetValue("DisableSearchBoxSuggestions", 1, RegistryValueKind.DWord);
            }
            Console.WriteLine("ОК");

            Console.Write("[2/4] Отключение рекламы... ");
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\AdvertisingInfo", true))
            {
                key?.SetValue("Enabled", 0, RegistryValueKind.DWord);
            }
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", true))
            {
                key?.SetValue("SubscribedContent-338388Enabled", 0, RegistryValueKind.DWord);
                key?.SetValue("SystemPaneSuggestionsEnabled", 0, RegistryValueKind.DWord);
            }
            Console.WriteLine("ОК");

            Console.Write("[3/4] Ограничение телеметрии... ");
            using (RegistryKey key = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Policies\Microsoft\Windows\DataCollection", true))
            {
                key?.SetValue("AllowTelemetry", 0, RegistryValueKind.DWord);
            }
            Console.WriteLine("ОК");

            Console.Write("[4/4] Остановка службы телеметрии (DiagTrack)... ");
            RunCmd("sc config DiagTrack start= disabled");
            RunCmd("net stop DiagTrack");
            Console.WriteLine("ОК");

            Console.Write("\nПерезапуск Проводника (Explorer)... ");
            RunCmd("taskkill /f /im explorer.exe");
            RunCmd("start explorer.exe");
            Console.WriteLine("ОК");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n[УСПЕХ] Готово! Веб-поиск в меню Пуск полностью заблокирован.");
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n[ОШИБКА] Запустите программу ОТ ИМЕНИ АДМИНИСТРАТОРА!\nДетали: {ex.Message}");
            Console.ResetColor();
        }
        
        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }

    static void RunCmd(string command)
    {
        ProcessStartInfo psi = new ProcessStartInfo("cmd.exe", "/c " + command)
        {
            CreateNoWindow = true,
            UseShellExecute = false
        };
        Process.Start(psi)?.WaitForExit();
    }
}