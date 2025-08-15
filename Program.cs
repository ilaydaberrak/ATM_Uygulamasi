using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static Dictionary<string, string> users = new Dictionary<string, string>()
    {
        { "user1", "1234" },
        { "user2", "5678" }
    };

    // decimal olduğunu vurgulamak için m ekledim
    static Dictionary<string, decimal> balances = new Dictionary<string, decimal>()
    {
        { "user1", 1000m },
        { "user2", 5678m }
    };

    static List<string> transactionLogs = new List<string>();
    static List<string> failedLoginLogs = new List<string>();

    static void Main()
    {
        Console.WriteLine("ATM Uygulamasına Hoşgeldiniz!");

        string? currentUser = Login();   // artık nullable
        if (currentUser == null)
        {
            Console.WriteLine("Giriş yapılamadı. Program sonlandırılıyor.");
            return;
        }

        bool exit = false;
        while (!exit)
        {
            Console.WriteLine("\nYapmak istediğiniz işlemi seçin:");
            Console.WriteLine("1 - Para Çekme");
            Console.WriteLine("2 - Para Yatırma");
            Console.WriteLine("3 - Ödeme Yapma");
            Console.WriteLine("4 - Gün Sonu");
            Console.WriteLine("5 - Çıkış");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Withdraw(currentUser);
                    break;
                case "2":
                    Deposit(currentUser);
                    break;
                case "3":
                    Payment(currentUser);
                    break;
                case "4":
                    EndOfDay();
                    break;
                case "5":
                    exit = true;
                    Console.WriteLine("Çıkış yapılıyor...");
                    break;
                default:
                    Console.WriteLine("Geçersiz seçim!");
                    break;
            }
        }
    }

    // Dönüş tipi artık nullable
    static string? Login()
    {
        int attempts = 0;
        while (attempts < 3)
        {
            Console.Write("Kullanıcı adınızı giriniz: ");
            string? username = Console.ReadLine();

            Console.Write("Şifrenizi giriniz: ");
            string? password = Console.ReadLine();

            // null/boş kontrolü + TryGetValue ile güvenli erişim
            if (!string.IsNullOrWhiteSpace(username) &&
                !string.IsNullOrWhiteSpace(password) &&
                users.TryGetValue(username, out var pwd) &&
                pwd == password)
            {
                Console.WriteLine("Giriş başarılı!");
                return username;
            }

            Console.WriteLine("Hatalı kullanıcı adı veya şifre!");
            failedLoginLogs.Add($"{DateTime.Now}: Hatalı giriş - {username ?? "(boş)"}");
            attempts++;
        }

        Console.WriteLine("Çok fazla hatalı giriş denemesi!");
        return null;
    }

    static void Withdraw(string username)
    {
        Console.Write("Çekmek istediğiniz miktarı girin: ");
        if (decimal.TryParse(Console.ReadLine(), out decimal amount) && amount > 0)
        {
            if (balances[username] >= amount)
            {
                balances[username] -= amount;
                transactionLogs.Add($"{DateTime.Now}: {username} {amount} TL çekti.");
                Console.WriteLine($"{amount} TL çekildi. Kalan bakiye: {balances[username]} TL");
            }
            else
            {
                Console.WriteLine("Yetersiz bakiye!");
            }
        }
        else
        {
            Console.WriteLine("Geçersiz miktar!");
        }
    }

    static void Deposit(string username)
    {
        Console.Write("Yatırmak istediğiniz miktarı girin: ");
        if (decimal.TryParse(Console.ReadLine(), out decimal amount) && amount > 0)
        {
            balances[username] += amount;
            transactionLogs.Add($"{DateTime.Now}: {username} {amount} TL yatırdı.");
            Console.WriteLine($"{amount} TL yatırıldı. Yeni bakiye: {balances[username]} TL");
        }
        else
        {
            Console.WriteLine("Geçersiz miktar!");
        }
    }

    static void Payment(string username)
    {
        Console.Write("Ödemek istediğiniz miktarı giriniz: ");
        if (decimal.TryParse(Console.ReadLine(), out decimal amount) && amount > 0)
        {
            if (balances[username] >= amount)
            {
                balances[username] -= amount;
                transactionLogs.Add($"{DateTime.Now}: {username} {amount} TL ödeme yaptı.");
                Console.WriteLine($"{amount} TL ödeme yapıldı. Kalan bakiye: {balances[username]} TL");
            }
            else
            {
                Console.WriteLine("Yetersiz bakiye!");
            }
        }
        else
        {
            Console.WriteLine("Geçersiz miktar!");
        }
    }

    static void EndOfDay()
    {
        string fileName = $"EOD_{DateTime.Now:ddMMyyyy}.txt";
        string filePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
            fileName
        );

        using (StreamWriter writer = new StreamWriter(filePath))
        {
            writer.WriteLine("=== Gün Sonu Raporu ===");
            writer.WriteLine("\n--- İşlem Logları ---");
            foreach (var log in transactionLogs)
                writer.WriteLine(log);

            writer.WriteLine("\n--- Hatalı Giriş Logları ---");
            foreach (var log in failedLoginLogs)
                writer.WriteLine(log);
        }

        Console.WriteLine($"Gün sonu raporu oluşturuldu: {filePath}");
    }
}
