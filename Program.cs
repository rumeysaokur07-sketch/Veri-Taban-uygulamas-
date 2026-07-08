using Microsoft.Data.Sqlite;
using Lextm.SharpSnmpLib;
using Lextm.SharpSnmpLib.Messaging;
using System.Net;

string connectionString = "Data Source=cihazlar.db";

using (var connection = new SqliteConnection(connectionString))
{
    connection.Open();

    var command = connection.CreateCommand();
    command.CommandText =
    @"
        CREATE TABLE IF NOT EXISTS Cihazlar (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            CihazAdi TEXT NOT NULL,
            Cpu INTEGER,
            Ram INTEGER,
            Tarih TEXT
        );
    ";

    command.ExecuteNonQuery();
}

while (true)
{
    Console.WriteLine("\n1 - Veri Ekle");
    Console.WriteLine("2 - Verileri Listele");
    Console.WriteLine("3 - Veri Sil");
    Console.WriteLine("4 - SNMP Oku");
    Console.WriteLine("5 - Çıkış");

    Console.Write("Seçiminiz: ");
    string secim = Console.ReadLine();

    if (secim == "1")
    {
        Console.Write("Cihaz Adı: ");
        string cihazAdi = Console.ReadLine();

        Console.Write("CPU (%): ");
        int cpu = int.Parse(Console.ReadLine());

        Console.Write("RAM (%): ");
        int ram = int.Parse(Console.ReadLine());

        string tarih = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");

        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText =
        @"
            INSERT INTO Cihazlar (CihazAdi, Cpu, Ram, Tarih)
            VALUES ($ad, $cpu, $ram, $tarih);
        ";

        command.Parameters.AddWithValue("$ad", cihazAdi);
        command.Parameters.AddWithValue("$cpu", cpu);
        command.Parameters.AddWithValue("$ram", ram);
        command.Parameters.AddWithValue("$tarih", tarih);

        command.ExecuteNonQuery();

        Console.WriteLine("Veri kaydedildi.");
    }
    else if (secim == "2")
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM Cihazlar;";

        using var reader = command.ExecuteReader();

        Console.WriteLine("\n--- Kayıtlar ---");

        while (reader.Read())
        {
            Console.WriteLine(
                $"{reader["Id"]} - {reader["CihazAdi"]} - CPU:%{reader["Cpu"]} - RAM:%{reader["Ram"]} - {reader["Tarih"]}");
        }
    }
    else if (secim == "3")
    {
        Console.Write("Silinecek ID: ");
        int id = int.Parse(Console.ReadLine());

        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText =
        @"
            DELETE FROM Cihazlar
            WHERE Id = $id;
        ";

        command.Parameters.AddWithValue("$id", id);

        int sonuc = command.ExecuteNonQuery();

        if (sonuc > 0)
            Console.WriteLine("Kayıt silindi.");
        else
            Console.WriteLine("Kayıt bulunamadı.");
    }
    else if (secim == "4")
    {
        try
        {
            var result = Messenger.Get(
                VersionCode.V2,
                new IPEndPoint(IPAddress.Parse("127.0.0.1"), 161),
                new OctetString("public"),
                new List<Variable>
                {
                    new Variable(
                        new ObjectIdentifier("1.3.6.1.2.1.1.5.0"))
                },
                5000);

            Console.WriteLine("\n--- SNMP Sonucu ---");

            foreach (var variable in result)
            {
                Console.WriteLine($"{variable.Id} = {variable.Data}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Hata: {ex.Message}");
        }
    }
    else if (secim == "5")
    {
        break;
    }
    else
    {
        Console.WriteLine("Geçersiz seçim.");
    }
}
