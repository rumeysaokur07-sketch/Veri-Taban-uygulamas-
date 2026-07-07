using Microsoft.Data.Sqlite;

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
            Ram INTEGER
        );
    ";

    command.ExecuteNonQuery();
}

while (true)
{
    Console.WriteLine("\n1 - Veri Ekle");
    Console.WriteLine("2 - Verileri Listele");
    Console.WriteLine("3 - Çıkış");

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

        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText =
        @"
            INSERT INTO Cihazlar (CihazAdi, Cpu, Ram)
            VALUES ($ad, $cpu, $ram);
        ";

        command.Parameters.AddWithValue("$ad", cihazAdi);
        command.Parameters.AddWithValue("$cpu", cpu);
        command.Parameters.AddWithValue("$ram", ram);

        command.ExecuteNonQuery();

        Console.WriteLine("Veri kaydedildi.");
    }
    else if (secim == "2")
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText =
        @"
            SELECT * FROM Cihazlar;
        ";

        using var reader = command.ExecuteReader();

        Console.WriteLine("\n--- Kayıtlar ---");

        while (reader.Read())
        {
            Console.WriteLine(
                $"{reader["Id"]} - {reader["CihazAdi"]} - CPU:%{reader["Cpu"]} - RAM:%{reader["Ram"]}");
        }
    }
    else if (secim == "3")
    {
        break;
    }
}
