using Microsoft.Win32;
using System;
using System.Diagnostics;
using System.Net.NetworkInformation;
using System.Text;


class Program
{
    static void Main(string[] args)
    {
        // Подключаем базу всех кодировок (Windows-1251, CP866 и т.д.)
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

        // Переводим ввод и вывод консоли на полный UTF-8 (для русского языка и спецсимволов [Ⓐ])
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        Console.Title = "darkreg";
        // Если Windows запустила программу при старте с флагом --mac, меняем MAC и выходим
        if (args != null && args.Contains("--mac", StringComparer.OrdinalIgnoreCase))
        {
            MAC_address(args);
            return;
        }
        while (true) //  Пульт для управления программой
        {
            Console.WriteLine("[Ⓐ] Выбери опцию [Ⓐ]");
            Console.WriteLine("      .--------.\r\n    .' //////// '.\r\n   /  /////////   \\\r\n\r\n  |  ///    _.-.   |\r\n  | //     ( () )  |\r\n   \\        '--'  /\r\n    '.    /\\    .'\r\n\r\n      |  '--'  |\r\n      |_|_|_|_|\r\n");
            Console.WriteLine("[1 - Блокировка веба и телеметрии]");
            Console.WriteLine("[2 - Случайная смена MAC-адрес (Media Access Control)]");
            Console.WriteLine("[3 - Зачистка следов и приватность (Cleaner & Privacy)]");
            Console.WriteLine("[4 - Сетевая броня (Network Hardening) -- (Отключить SMBv1, LLMNR, NetBIOS, RemoteRegistry)]");
            Console.WriteLine("[5 - Режим Паранойя (Stealth Mode) -- (Заблокировать камеру, микрофон, Bluetooth и видимость в сети)]");
            Console.WriteLine("[6 - Убить обновы Windows (Kill The Updates)]");
            Console.WriteLine("[7 - Удалить Microsoft Store (С возможностью возврата)]");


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
                    Cleaner_and_AntiForensics();
                    break;
                case "4":
                    Console.Clear();
                    Network_Hardening();
                    break;
                case "5":
                    Console.Clear();
                    Stealth_Mode();
                    break;
                case "6":
                    Console.Clear();
                    Kill_The_Updates();
                    break;
                case "7":
                    Console.Clear();
                    Remove_Microsoft_Store();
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
        Console.Title = "DarkReg - MAC Address";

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

    public static void Cleaner_and_AntiForensics()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== [1] Зачистка следов и приватность (Cleaner & Privacy) ===");
            Console.WriteLine("1. Включить (Очистить кэш/историю + отключить Activity History)");
            Console.WriteLine("2. Откат (Включить Activity History обратно в реестре)");
            Console.WriteLine("0. Назад");
            Console.Write("\nВыберите действие: ");

            string choice = Console.ReadLine()?.Trim();

            if (choice == "1")
            {
                Console.WriteLine("\n[*] Запуск очистки...");

                // 1. Очистка недавних файлов проводника (Recent)
                try
                {
                    string recentPath = Environment.GetFolderPath(Environment.SpecialFolder.Recent);
                    if (Directory.Exists(recentPath))
                    {
                        foreach (string file in Directory.GetFiles(recentPath))
                        {
                            try { File.Delete(file); } catch { }
                        }
                    }
                    Console.WriteLine("[+] История недавних файлов (Recent) очищена.");
                }
                catch (Exception ex) { Console.WriteLine($"[-] Ошибка очистки Recent: {ex.Message}"); }

                // 2. Очистка временных файлов (%TEMP%)
                try
                {
                    string tempPath = Path.GetTempPath();
                    DirectoryInfo tempDir = new DirectoryInfo(tempPath);
                    foreach (FileInfo file in tempDir.GetFiles())
                    {
                        try { file.Delete(); } catch { }
                    }
                    foreach (DirectoryInfo dir in tempDir.GetDirectories())
                    {
                        try { dir.Delete(true); } catch { }
                    }
                    Console.WriteLine("[+] Временные файлы (%TEMP%) очищены.");
                }
                catch (Exception ex) { Console.WriteLine($"[-] Ошибка очистки TEMP: {ex.Message}"); }

                // 3. Очистка кэша DNS
                try
                {
                    RunCmd("ipconfig /flushdns");
                    Console.WriteLine("[+] Кэш DNS сброшен.");
                }
                catch (Exception ex) { Console.WriteLine($"[-] Ошибка сброса DNS: {ex.Message}"); }

                // 4. Очистка буфера обмена
                try
                {
                    RunCmd("cmd /c echo off | clip");
                    Console.WriteLine("[+] Буфер обмена очищен.");
                }
                catch (Exception ex) { Console.WriteLine($"[-] Ошибка очистки буфера: {ex.Message}"); }

                // 5. Очистка журналов событий Windows (требуются права администратора)
                try
                {
                    RunCmd("for /F \"tokens=*\" %1 in ('wevtutil.exe el') DO wevtutil.exe cl \"%1\"");
                    Console.WriteLine("[+] Журналы событий Windows очищены.");
                }
                catch (Exception ex) { Console.WriteLine($"[-] Ошибка очистки журналов: {ex.Message}"); }

                // 6. Отключение Activity History в реестре
                try
                {
                    using (RegistryKey key = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Policies\Microsoft\Windows\System"))
                    {
                        if (key != null)
                        {
                            key.SetValue("PublishUserActivities", 0, RegistryValueKind.DWord);
                            key.SetValue("UploadUserActivities", 0, RegistryValueKind.DWord);
                        }
                    }
                    Console.WriteLine("[+] Сбор истории активности (Activity History) отключен в реестре.");
                }
                catch (Exception ex) { Console.WriteLine($"[-] Ошибка записи в реестр: {ex.Message}"); }

                Console.WriteLine("\nОперация завершена. Нажмите любую клавишу...");
                Console.ReadKey();
            }
            else if (choice == "2")
            {
                Console.WriteLine("\n[*] Выполняется откат настроек реестра...");

                try
                {
                    using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Policies\Microsoft\Windows\System", true))
                    {
                        if (key != null)
                        {
                            key.DeleteValue("PublishUserActivities", false);
                            key.DeleteValue("UploadUserActivities", false);
                        }
                    }
                    Console.WriteLine("[+] Параметры Activity History возвращены к значениям по умолчанию.");
                }
                catch (Exception ex) { Console.WriteLine($"[-] Ошибка отката реестра: {ex.Message}"); }

                Console.WriteLine("\nОткат завершен. Нажмите любую клавишу...");
                Console.ReadKey();
            }
            else if (choice == "0")
            {
                break;
            }
        }
    }

    public static void Network_Hardening()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Сетевая броня (Network Hardening) ===");
            Console.WriteLine("1. Включить (Отключить SMBv1, LLMNR, NetBIOS, RemoteRegistry)");
            Console.WriteLine("2. Откат (Вернуть сетевые параметры и службы по умолчанию)");
            Console.WriteLine("0. Назад");
            Console.Write("\nВыберите действие: ");

            string choice = Console.ReadLine()?.Trim();

            if (choice == "1")
            {
                Console.WriteLine("\n[*] Применение сетевой защиты...");

                // 1. Отключение устаревшего протокола SMBv1
                try
                {
                    RunCmd("powershell -NoProfile -Command \"Disable-WindowsOptionalFeature -Online -FeatureName SMB1Protocol -NoRestart\"");
                    using (RegistryKey smbKey = Registry.LocalMachine.CreateSubKey(@"SYSTEM\CurrentControlSet\Services\LanmanServer\Parameters"))
                    {
                        smbKey?.SetValue("SMB1", 0, RegistryValueKind.DWord);
                    }
                    Console.WriteLine("[+] Протокол SMBv1 отключен.");
                }
                catch (Exception ex) { Console.WriteLine($"[-] Ошибка отключения SMBv1: {ex.Message}"); }

                // 2. Отключение LLMNR (EnableMulticast = 0)
                try
                {
                    using (RegistryKey dnsKey = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Policies\Microsoft\Windows NT\DNSClient"))
                    {
                        dnsKey?.SetValue("EnableMulticast", 0, RegistryValueKind.DWord);
                    }
                    Console.WriteLine("[+] Протокол LLMNR отключен (EnableMulticast = 0).");
                }
                catch (Exception ex) { Console.WriteLine($"[-] Ошибка настройки LLMNR: {ex.Message}"); }

                // 3. Отключение NetBIOS over TCP/IP для всех сетевых интерфейсов (NetbiosOptions = 2)
                try
                {
                    using (RegistryKey interfacesKey = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\NetBT\Parameters\Interfaces", true))
                    {
                        if (interfacesKey != null)
                        {
                            foreach (string subKeyName in interfacesKey.GetSubKeyNames())
                            {
                                using (RegistryKey adapterKey = interfacesKey.OpenSubKey(subKeyName, true))
                                {
                                    adapterKey?.SetValue("NetbiosOptions", 2, RegistryValueKind.DWord);
                                }
                            }
                        }
                    }
                    Console.WriteLine("[+] NetBIOS over TCP/IP отключен на всех адаптерах.");
                }
                catch (Exception ex) { Console.WriteLine($"[-] Ошибка отключения NetBIOS: {ex.Message}"); }

                // 4. Остановка и отключение службы RemoteRegistry
                try
                {
                    RunCmd("sc stop RemoteRegistry");
                    RunCmd("sc config RemoteRegistry start= disabled");
                    Console.WriteLine("[+] Служба удаленного реестра (RemoteRegistry) отключена.");
                }
                catch (Exception ex) { Console.WriteLine($"[-] Ошибка отключения RemoteRegistry: {ex.Message}"); }

                Console.WriteLine("\nСетевая броня активирована (для полного применения может потребоваться перезагрузка). Нажмите любую клавишу...");
                Console.ReadKey();
            }
            else if (choice == "2")
            {
                Console.WriteLine("\n[*] Выполняется откат сетевых параметров...");

                // 1. Возврат SMBv1 по умолчанию
                try
                {
                    using (RegistryKey smbKey = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\LanmanServer\Parameters", true))
                    {
                        smbKey?.DeleteValue("SMB1", false);
                    }
                    Console.WriteLine("[+] Параметры SMBv1 в реестре сброшены.");
                }
                catch (Exception ex) { Console.WriteLine($"[-] Ошибка отката SMBv1: {ex.Message}"); }

                // 2. Возврат LLMNR по умолчанию
                try
                {
                    using (RegistryKey dnsKey = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Policies\Microsoft\Windows NT\DNSClient", true))
                    {
                        dnsKey?.DeleteValue("EnableMulticast", false);
                    }
                    Console.WriteLine("[+] Параметр LLMNR (EnableMulticast) удален (включен по умолчанию).");
                }
                catch (Exception ex) { Console.WriteLine($"[-] Ошибка отката LLMNR: {ex.Message}"); }

                // 3. Возврат NetBIOS over TCP/IP по умолчанию (NetbiosOptions = 0)
                try
                {
                    using (RegistryKey interfacesKey = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\NetBT\Parameters\Interfaces", true))
                    {
                        if (interfacesKey != null)
                        {
                            foreach (string subKeyName in interfacesKey.GetSubKeyNames())
                            {
                                using (RegistryKey adapterKey = interfacesKey.OpenSubKey(subKeyName, true))
                                {
                                    adapterKey?.SetValue("NetbiosOptions", 0, RegistryValueKind.DWord);
                                }
                            }
                        }
                    }
                    Console.WriteLine("[+] NetBIOS over TCP/IP возвращен в режим по умолчанию (DHCP).");
                }
                catch (Exception ex) { Console.WriteLine($"[-] Ошибка отката NetBIOS: {ex.Message}"); }

                // 4. Возврат службы RemoteRegistry в стандартный режим (запуск вручную / demand)
                try
                {
                    RunCmd("sc config RemoteRegistry start= demand");
                    Console.WriteLine("[+] Служба RemoteRegistry возвращена в режим запуска 'Вручную'.");
                }
                catch (Exception ex) { Console.WriteLine($"[-] Ошибка отката RemoteRegistry: {ex.Message}"); }

                Console.WriteLine("\nОткат завершен. Нажмите любую клавишу...");
                Console.ReadKey();
            }
            else if (choice == "0")
            {
                break;
            }
        }
    }

    public static void Stealth_Mode()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Режим Паранойя (Stealth Mode) ===");
            Console.WriteLine("1. Включить ПОЛНОСТЬЮ (Камера, микрофон, Bluetooth и скрытие в сети)");
            Console.WriteLine("2. Включить БЕЗ Bluetooth (Камера, микрофон и скрытие в сети)");
            Console.WriteLine("3. Откат (Вернуть доступ ко всем устройствам, Bluetooth и сети)");
            Console.WriteLine("0. Назад");
            Console.Write("\nВыберите действие: ");

            string choice = Console.ReadLine()?.Trim();

            if (choice == "1" || choice == "2")
            {
                bool disableBluetooth = (choice == "1");
                Console.WriteLine(disableBluetooth
                    ? "\n[*] Активация ПОЛНОГО режима невидимости..."
                    : "\n[*] Активация режима невидимости (Bluetooth оставлен активным)...");

                // 1. Блокировка микрофона и веб-камеры через CapabilityAccessManager\ConsentStore
                try
                {
                    string[] devices = { "microphone", "webcam" };
                    foreach (string device in devices)
                    {
                        using (RegistryKey lmKey = Registry.LocalMachine.CreateSubKey($@"SOFTWARE\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\{device}"))
                        {
                            lmKey?.SetValue("Value", "Deny", RegistryValueKind.String);
                        }
                        using (RegistryKey cuKey = Registry.CurrentUser.CreateSubKey($@"SOFTWARE\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\{device}"))
                        {
                            cuKey?.SetValue("Value", "Deny", RegistryValueKind.String);
                        }
                    }
                    Console.WriteLine("[+] Доступ к микрофону и веб-камере заблокирован (Deny).");
                }
                catch (Exception ex) { Console.WriteLine($"[-] Ошибка блокировки камеры/микрофона: {ex.Message}"); }

                // 2. Остановка и отключение службы Bluetooth (только если выбран полный режим)
                if (disableBluetooth)
                {
                    try
                    {
                        RunCmd("sc stop bthserv");
                        RunCmd("sc config bthserv start= disabled");
                        Console.WriteLine("[+] Служба Bluetooth (bthserv) остановлена и отключена.");
                    }
                    catch (Exception ex) { Console.WriteLine($"[-] Ошибка отключения Bluetooth: {ex.Message}"); }
                }
                else
                {
                    Console.WriteLine("[~] Служба Bluetooth пропущена (оставлена без изменений).");
                }

                // 3. Отключение сетевого обнаружения (Network Discovery) через брандмауэр
                try
                {
                    RunCmd("netsh advfirewall firewall set rule group=\"Network Discovery\" new enable=No");
                    RunCmd("netsh advfirewall firewall set rule group=\"Сетевое обнаружение\" new enable=No");
                    Console.WriteLine("[+] Сетевое обнаружение отключено (ПК скрыт в локальной сети).");
                }
                catch (Exception ex) { Console.WriteLine($"[-] Ошибка настройки брандмауэра: {ex.Message}"); }

                Console.WriteLine("\nРежим Паранойя включен. Нажмите любую клавишу...");
                Console.ReadKey();
            }
            else if (choice == "3")
            {
                Console.WriteLine("\n[*] Выполняется полный откат режима Паранойя...");

                // 1. Разблокировка микрофона и веб-камеры (Allow)
                try
                {
                    string[] devices = { "microphone", "webcam" };
                    foreach (string device in devices)
                    {
                        using (RegistryKey lmKey = Registry.LocalMachine.CreateSubKey($@"SOFTWARE\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\{device}"))
                        {
                            lmKey?.SetValue("Value", "Allow", RegistryValueKind.String);
                        }
                        using (RegistryKey cuKey = Registry.CurrentUser.CreateSubKey($@"SOFTWARE\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\{device}"))
                        {
                            cuKey?.SetValue("Value", "Allow", RegistryValueKind.String);
                        }
                    }
                    Console.WriteLine("[+] Доступ к микрофону и веб-камере разрешен (Allow).");
                }
                catch (Exception ex) { Console.WriteLine($"[-] Ошибка разблокировки камеры/микрофона: {ex.Message}"); }

                // 2. Возврат службы Bluetooth (bthserv) в режим запуска вручную и запуск
                try
                {
                    RunCmd("sc config bthserv start= demand");
                    RunCmd("sc start bthserv");
                    Console.WriteLine("[+] Служба Bluetooth возвращена в исходное состояние.");
                }
                catch (Exception ex) { Console.WriteLine($"[-] Ошибка возврата Bluetooth: {ex.Message}"); }

                // 3. Включение сетевого обнаружения обратно
                try
                {
                    RunCmd("netsh advfirewall firewall set rule group=\"Network Discovery\" new enable=Yes");
                    RunCmd("netsh advfirewall firewall set rule group=\"Сетевое обнаружение\" new enable=Yes");
                    Console.WriteLine("[+] Сетевое обнаружение снова разрешено.");
                }
                catch (Exception ex) { Console.WriteLine($"[-] Ошибка возврата правил брандмауэра: {ex.Message}"); }

                Console.WriteLine("\nОткат завершен. Нажмите любую клавишу...");
                Console.ReadKey();
            }
            else if (choice == "0")
            {
                break;
            }
        }
    }

    public static void Kill_The_Updates()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=======================================================");
            Console.WriteLine("   // NO FUTURE FOR WINDOWS UPDATE // (v.333)          ");
            Console.WriteLine("=======================================================");
            Console.WriteLine("[1] Тотальный блэкаут (Убить ВСЕ обновы в ноль)");
            Console.WriteLine("[2] Панк-компромисс (Снести хлам, оставить патчи защиты)");
            Console.WriteLine("[3] Сдать позиции (Откат всего к заводским настройкам)");
            Console.WriteLine("[0] Свалить назад в меню");
            Console.Write("\nТвой выбор, анархист > ");

            string choice = Console.ReadLine()?.Trim();

            if (choice == "1")
            {
                Console.WriteLine("\n[*] Вырубаем рубильник Центру обновлений...");

                // 1. Блокировка через политики Windows Update (AU)
                try
                {
                    using (RegistryKey auKey = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Policies\Microsoft\Windows\WindowsUpdate\AU"))
                    {
                        auKey?.SetValue("NoAutoUpdate", 1, RegistryValueKind.DWord);
                        auKey?.SetValue("AUOptions", 1, RegistryValueKind.DWord);
                    }
                    Console.WriteLine("[+] Запрет прописан в мозги реестра. Автообновы в ауте.");
                }
                catch (Exception ex) { Console.WriteLine($"[-] Система сопротивляется в политиках: {ex.Message}"); }

                // 2. Остановка и отключение служб обновлений (wuauserv, UsoSvc, WaaSMedicSvc)
                try
                {
                    string[] services = { "wuauserv", "UsoSvc" };
                    foreach (string srv in services)
                    {
                        RunCmd($"sc stop {srv}");
                        RunCmd($"sc config {srv} start= disabled");
                    }

                    // Вырубаем WaaSMedicSvc, чтобы система не воскресила обновы сама
                    using (RegistryKey medicKey = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\WaaSMedicSvc", true))
                    {
                        medicKey?.SetValue("Start", 4, RegistryValueKind.DWord);
                    }
                    Console.WriteLine("[+] Службы wuauserv, UsoSvc и крыса-лекарь WaaSMedicSvc задушены.");
                }
                catch (Exception ex) { Console.WriteLine($"[-] Не вышло прибить службы: {ex.Message}"); }

                // 3. Отключение автообновления приложений из Microsoft Store
                try
                {
                    using (RegistryKey storeKey = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Policies\Microsoft\WindowsStore"))
                    {
                        storeKey?.SetValue("AutoDownload", 2, RegistryValueKind.DWord);
                    }
                    Console.WriteLine("[+] Microsoft Store посажен на цепь — сам ничего не качает.");
                }
                catch (Exception ex) { Console.WriteLine($"[-] Store вырвался: {ex.Message}"); }

                Console.WriteLine("\n[OK] Система в полном оффлайне от Майков. Жми любую клавишу...");
                Console.ReadKey();
            }
            else if (choice == "2")
            {
                Console.WriteLine("\n[*] Включаем фильтр: только броня, никакого мусора...");

                // 1. Реанимируем службы, если до этого жали полный блэкаут
                try
                {
                    RunCmd("sc config wuauserv start= demand");
                    RunCmd("sc config UsoSvc start= demand");
                    using (RegistryKey medicKey = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\WaaSMedicSvc", true))
                    {
                        medicKey?.SetValue("Start", 3, RegistryValueKind.DWord);
                    }
                }
                catch { }

                // 2. Режем крупные апдейты и дрова, оставляем секьюрити-патчи
                try
                {
                    using (RegistryKey wuKey = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Policies\Microsoft\Windows\WindowsUpdate"))
                    {
                        wuKey?.SetValue("ExcludeWUDriversInQualityUpdate", 1, RegistryValueKind.DWord);
                        wuKey?.SetValue("DeferFeatureUpdates", 1, RegistryValueKind.DWord);
                        wuKey?.SetValue("DeferFeatureUpdatesPeriodInDays", 365, RegistryValueKind.DWord);
                        wuKey?.SetValue("DeferQualityUpdates", 1, RegistryValueKind.DWord);
                        wuKey?.SetValue("DeferQualityUpdatesPeriodInDays", 0, RegistryValueKind.DWord);
                    }

                    using (RegistryKey auKey = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Policies\Microsoft\Windows\WindowsUpdate\AU"))
                    {
                        auKey?.SetValue("NoAutoUpdate", 0, RegistryValueKind.DWord);
                        auKey?.SetValue("AUOptions", 3, RegistryValueKind.DWord);
                    }

                    Console.WriteLine("[+] Кривые дрова и жирные апдейты отправлены в бан на год.");
                    Console.WriteLine("[+] Заплатки безопасности оставлены (без внезапных ребутов).");
                }
                catch (Exception ex) { Console.WriteLine($"[-] Ошибка настройки фильтра: {ex.Message}"); }

                Console.WriteLine("\n[OK] Режим «Без лишнего хлама» активен. Жми любую клавишу...");
                Console.ReadKey();
            }
            else if (choice == "3")
            {
                Console.WriteLine("\n[*] Откатываем анархию, возвращаем всё как было...");

                // 1. Сносим наши ветки политик
                try
                {
                    Registry.LocalMachine.DeleteSubKeyTree(@"SOFTWARE\Policies\Microsoft\Windows\WindowsUpdate", false);
                    using (RegistryKey storeKey = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Policies\Microsoft\WindowsStore", true))
                    {
                        storeKey?.DeleteValue("AutoDownload", false);
                    }
                    Console.WriteLine("[+] Следы в реестре зачищены.");
                }
                catch (Exception ex) { Console.WriteLine($"[-] Ошибка зачистки реестра: {ex.Message}"); }

                // 2. Возвращаем службы в сток
                try
                {
                    RunCmd("sc config wuauserv start= demand");
                    RunCmd("sc start wuauserv");

                    RunCmd("sc config UsoSvc start= delayed-auto");
                    RunCmd("sc start UsoSvc");

                    using (RegistryKey medicKey = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\WaaSMedicSvc", true))
                    {
                        medicKey?.SetValue("Start", 3, RegistryValueKind.DWord);
                    }
                    Console.WriteLine("[+] Все службы обновлений воскрешены и работают в стоке.");
                }
                catch (Exception ex) { Console.WriteLine($"[-] Ошибка воскрешения служб: {ex.Message}"); }

                Console.WriteLine("\n[OK] Полный откат выполнен. Жми любую клавишу...");
                Console.ReadKey();
            }
            else if (choice == "0")
            {
                break;
            }
        }
    }

    public static void Remove_Microsoft_Store()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=======================================================");
            Console.WriteLine("   // MICROSOFT STORE DESTROYER // (With Rollback)     ");
            Console.WriteLine("=======================================================");
            Console.WriteLine("[1] Снести Microsoft Store (Кэш системы останется целым)");
            Console.WriteLine("[2] Откат (Вернуть Microsoft Store обратно в систему)");
            Console.WriteLine("[0] Назад в главный пульт");
            Console.Write("\nВыберите действие > ");

            string choice = Console.ReadLine()?.Trim();

            if (choice == "1")
            {
                Console.WriteLine("\n[*] Зачистка Microsoft Store...");
                try
                {
                    // Удаляем только пакет приложения (без Remove-AppxProvisionedPackage, чтобы сохранить установочные файлы в системе)
                    RunCmd("powershell -NoProfile -ExecutionPolicy Bypass -Command \"Get-AppxPackage *WindowsStore* | Remove-AppxPackage\"");

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("[+] Microsoft Store успешно выпилен из системы.");
                    Console.ResetColor();
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"[-] Ошибка при удалении Store: {ex.Message}");
                    Console.ResetColor();
                }

                Console.WriteLine("\nНажмите любую клавишу для возврата...");
                Console.ReadKey();
            }
            else if (choice == "2")
            {
                Console.WriteLine("\n[*] Воскрешаем Microsoft Store из системного кэша...");
                try
                {
                    // Перерегистрируем манифест магазина из локального хранилища WindowsApps
                    RunCmd("powershell -NoProfile -ExecutionPolicy Bypass -Command \"Get-AppxPackage -AllUsers *WindowsStore* | Foreach {Add-AppxPackage -DisableDevelopmentMode -Register \\\"$($_.InstallLocation)\\AppXManifest.xml\\\"}\"");

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("[+] Microsoft Store восстановлен! Если иконка не появилась сразу — перезагрузите ПК.");
                    Console.ResetColor();
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"[-] Ошибка при восстановлении Store: {ex.Message}");
                    Console.ResetColor();
                }

                Console.WriteLine("\nНажмите любую клавишу для возврата...");
                Console.ReadKey();
            }
            else if (choice == "0")
            {
                Console.Clear();
                break;
            }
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