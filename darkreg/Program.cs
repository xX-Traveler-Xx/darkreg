using Microsoft.Win32;
using System;
using System.Diagnostics;
using System.Net.NetworkInformation;

class Program
{
    static void Main(string[] args)
    {
        Console.Title = "darkreg";
        // Если Windows запустила программу при старте с флагом --mac, меняем MAC и выходим
        if (args != null && args.Contains("--mac", StringComparer.OrdinalIgnoreCase))
        {
            MAC_address(args);
            return;
        }
        while (true)
        {
            Console.WriteLine("[Ⓐ] Выбери опцию [Ⓐ]");
            Console.WriteLine("[1 - Блокировка веба и телеметрии]");
            Console.WriteLine("[2 - Случайная смена MAC-адрес (Media Access Control)]");
            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    Console.Clear();
                    Web_and_telemetry_blocking();
                    break;
                case "2":
                    Console.Clear();
                    MAC_address();
                    break;
                case "3":
                    Console.Clear();

                    break;
            }
        }

        void Web_and_telemetry_blocking()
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
    }

    private const string NicClassPath = @"SYSTEM\CurrentControlSet\Control\Class\{4d36e972-e325-11ce-bfc1-08002be10318}";
    private const string ConfigPath = @"SOFTWARE\DarkReg_NetMacTool";
    private const string TaskName = "darkreg_AutoMacRotation";
    static void MAC_address(string[] args = null)
    {
        
        // 1. Тихий фоновый режим при включении ПК (DarkReg.exe --mac)
        if (args != null && args.Contains("--mac", StringComparer.OrdinalIgnoreCase))
        {
            try
            {
                using (RegistryKey cfg = Registry.LocalMachine.OpenSubKey(ConfigPath))
                {
                    string id = cfg?.GetValue("AdapterId") as string;
                    string name = cfg?.GetValue("AdapterName") as string;

                    if (!string.IsNullOrEmpty(id) && !string.IsNullOrEmpty(name))
                    {
                        string mac = GenerateRandomMac();
                        SetRegistryMac(id, mac);
                        RestartAdapter(name, silent: true);
                    }
                }
            }
            catch { }
            return;
        }

        // 2. Интерактивное подменю при вызове из вашего пульта
        while (true)
        {
            Console.Clear();
            Console.WriteLine("====================================================");
            Console.WriteLine("             УПРАВЛЕНИЕ MAC-АДРЕСОМ                 ");
            Console.WriteLine("====================================================");
            Console.WriteLine("  1. Включить автосмену MAC при каждом включении ПК");
            Console.WriteLine("  2. Сменить MAC-адрес прямо сейчас (разово)");
            Console.WriteLine("  3. ОТКАТ: удалить автосмену и вернуть заводской MAC");
            Console.WriteLine("  0. Назад в главный пульт");
            Console.WriteLine("====================================================");
            Console.Write("> Выберите действие: ");

            string choice = Console.ReadLine()?.Trim();
            if (choice == "0" || string.IsNullOrEmpty(choice))
            {
                Console.Clear(); 
                break;
            }

            if (choice == "1")
            {
                var nic = SelectAdapter();
                if (nic != null)
                {
                    try
                    {
                        string exePath = Process.GetCurrentProcess().MainModule?.FileName;
                        if (string.IsNullOrEmpty(exePath))
                            throw new Exception("Не удалось определить путь к .exe файлу.");

                        using (RegistryKey cfg = Registry.LocalMachine.CreateSubKey(ConfigPath, true))
                        {
                            cfg?.SetValue("AdapterId", nic.Id, RegistryValueKind.String);
                            cfg?.SetValue("AdapterName", nic.Name, RegistryValueKind.String);
                        }

                        RunCmd($"schtasks /create /tn \"{TaskName}\" /tr \"\\\"{exePath}\\\" --mac\" /sc onstart /ru SYSTEM /rl HIGHEST /f");

                        string newMac = GenerateRandomMac();
                        SetRegistryMac(nic.Id, newMac);
                        RestartAdapter(nic.Name, silent: false);

                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"\n[ГОТОВО] Автосмена включена! Новый MAC: {FormatMac(newMac)}");
                        Console.ResetColor();
                    }
                    catch (Exception ex)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"\n[ОШИБКА] {ex.Message}");
                        Console.ResetColor();
                    }
                    Pause();
                }
            }
            else if (choice == "2")
            {
                var nic = SelectAdapter();
                if (nic != null)
                {
                    try
                    {
                        string newMac = GenerateRandomMac();
                        SetRegistryMac(nic.Id, newMac);
                        RestartAdapter(nic.Name, silent: false);

                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"\n[ГОТОВО] MAC-адрес изменён на: {FormatMac(newMac)}");
                        Console.ResetColor();
                    }
                    catch (Exception ex)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"\n[ОШИБКА] {ex.Message}");
                        Console.ResetColor();
                    }
                    Pause();
                }
            }
            else if (choice == "3")
            {
                Console.WriteLine("\nВыполняем откат настроек MAC-адреса...");
                try
                {
                    RunCmd($"schtasks /delete /tn \"{TaskName}\" /f");

                    string savedId = null;
                    string savedName = null;

                    using (RegistryKey cfg = Registry.LocalMachine.OpenSubKey(ConfigPath))
                    {
                        savedId = cfg?.GetValue("AdapterId") as string;
                        savedName = cfg?.GetValue("AdapterName") as string;
                    }

                    Registry.LocalMachine.DeleteSubKeyTree(ConfigPath, false);

                    if (string.IsNullOrEmpty(savedId))
                    {
                        Console.WriteLine("Сохранённый адаптер не найден. Выберите вручную:");
                        var nic = SelectAdapter();
                        if (nic != null)
                        {
                            savedId = nic.Id;
                            savedName = nic.Name;
                        }
                    }

                    if (!string.IsNullOrEmpty(savedId))
                    {
                        ClearRegistryMac(savedId);
                        if (!string.IsNullOrEmpty(savedName))
                            RestartAdapter(savedName, silent: false);
                    }

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\n[ОТКАТ ВЫПОЛНЕН] Автосмена отключена, заводской MAC восстановлен.");
                    Console.ResetColor();
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\n[ОШИБКА ОТКАТА] {ex.Message}");
                    Console.ResetColor();
                }
                Pause();
            }
        }

        // --- Внутренние локальные функции (живут только внутри MAC_address) ---

        NetworkInterface SelectAdapter()
        {
            var adapters = NetworkInterface.GetAllNetworkInterfaces()
                .Where(n => n.NetworkInterfaceType != NetworkInterfaceType.Loopback &&
                            n.NetworkInterfaceType != NetworkInterfaceType.Tunnel &&
                            !string.IsNullOrEmpty(n.GetPhysicalAddress().ToString()))
                .ToList();

            if (adapters.Count == 0)
            {
                Console.WriteLine("\nСетевые адаптеры не найдены.");
                return null;
            }

            Console.WriteLine("\nДоступные сетевые адаптеры:");
            for (int i = 0; i < adapters.Count; i++)
            {
                string mac = FormatMac(adapters[i].GetPhysicalAddress().ToString());
                Console.WriteLine($"  [{i + 1}] {adapters[i].Name} ({adapters[i].Description}) | MAC: {mac}");
            }

            Console.Write("\nВведите номер адаптера (0 - отмена): ");
            if (int.TryParse(Console.ReadLine(), out int index) && index >= 1 && index <= adapters.Count)
                return adapters[index - 1];

            return null;
        }

        void SetRegistryMac(string netCfgInstanceId, string mac12Chars)
        {
            using (RegistryKey baseKey = Registry.LocalMachine.OpenSubKey(NicClassPath, true))
            {
                if (baseKey == null) throw new Exception("Не удалось открыть ветку реестра.");

                foreach (string subKeyName in baseKey.GetSubKeyNames())
                {
                    if (subKeyName.Length != 4) continue;

                    using (RegistryKey subKey = baseKey.OpenSubKey(subKeyName, true))
                    {
                        string currentId = subKey?.GetValue("NetCfgInstanceId") as string;
                        if (string.Equals(currentId, netCfgInstanceId, StringComparison.OrdinalIgnoreCase))
                        {
                            subKey.SetValue("NetworkAddress", mac12Chars, RegistryValueKind.String);
                            return;
                        }
                    }
                }
            }
            throw new Exception("Адаптер не найден в реестре.");
        }

        void ClearRegistryMac(string netCfgInstanceId)
        {
            using (RegistryKey baseKey = Registry.LocalMachine.OpenSubKey(NicClassPath, true))
            {
                if (baseKey == null) return;

                foreach (string subKeyName in baseKey.GetSubKeyNames())
                {
                    if (subKeyName.Length != 4) continue;

                    using (RegistryKey subKey = baseKey.OpenSubKey(subKeyName, true))
                    {
                        string currentId = subKey?.GetValue("NetCfgInstanceId") as string;
                        if (string.Equals(currentId, netCfgInstanceId, StringComparison.OrdinalIgnoreCase))
                        {
                            subKey.DeleteValue("NetworkAddress", false);
                            return;
                        }
                    }
                }
            }
        }

        void RestartAdapter(string adapterName, bool silent)
        {
            if (!silent) Console.WriteLine($"Перезапуск адаптера \"{adapterName}\"...");
            RunCmd($"netsh interface set interface name=\"{adapterName}\" admin=disable");
            Thread.Sleep(1500);
            RunCmd($"netsh interface set interface name=\"{adapterName}\" admin=enable");
            Thread.Sleep(2000);
        }

        string GenerateRandomMac()
        {
            Random rnd = new Random();
            string[] prefixes = { "02", "06", "0A", "0E" };
            string hexChars = "0123456789ABCDEF";
            string tail = new string(Enumerable.Range(0, 10)
                .Select(_ => hexChars[rnd.Next(hexChars.Length)])
                .ToArray());
            return prefixes[rnd.Next(prefixes.Length)] + tail;
        }

        string FormatMac(string rawMac)
        {
            if (string.IsNullOrEmpty(rawMac) || rawMac.Length != 12) return rawMac;
            return string.Join("-", Enumerable.Range(0, 6).Select(i => rawMac.Substring(i * 2, 2)));
        }
        void Pause()
        {
            Console.WriteLine("\nНажмите любую клавишу для возврата...");
            Console.ReadKey();
        }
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