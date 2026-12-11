using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MySqlConnector;
public static class DbController
{
    private static readonly string server = "localhost";
    private static readonly string DBusername = "root";
    private static readonly string DBpassword = "";
    private static readonly string database = "milliomos";
    public static async Task<(bool correctLogin, string errorMessage)> Login(string username, string password) {
        string connectionString = $"Server={server};User ID={DBusername};Password={DBpassword};Database={database}";
        try {
            await using var conn = new MySqlConnection(connectionString);
            await conn.OpenAsync();
            using var command = new MySqlCommand($"SELECT `felhasznalonev`, `jelszo` FROM `bejelentkezes` WHERE felhasznalonev = '{username}' AND jelszo = '{password}'", conn);
            await using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync()) {
                object[] rowValues = new object[reader.FieldCount];
                reader.GetValues(rowValues);
                Console.WriteLine(string.Join(", ", rowValues));
                conn.Close();
                return (true, "");
            } else {
                return (false, "Invalid username or password.");
            }
        }
        catch(Exception e) {
            return (false, e.Message);
        } 
    } 

    public static async Task<(List<Kerdes> Kerdessor, List<RanglistaRekord> Ranglista, string errorMessage)> FetchData() {
        string connectionString = $"Server={server};User ID={DBusername};Password={DBpassword};Database={database}";
        try {
            await using var conn1 = new MySqlConnection(connectionString);
            await conn1.OpenAsync();
            using var command = new MySqlCommand($"SELECT * from kerdesek", conn1);
            await using var reader = await command.ExecuteReaderAsync();
            List<Kerdes> kerdessor = [];

            // System.Console.WriteLine("here");
            List<RanglistaRekord> ranglista = [];

            if(!reader.HasRows) return ([], [], "No data found in kerdesek");

            while (await reader.ReadAsync()) {
                kerdessor.Add(new Kerdes(reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetString(3), reader.GetString(4), reader.GetString(5), reader.GetInt32(6), reader.GetString(7)));
            }
            await conn1.CloseAsync();

            return (kerdessor, ranglista, "");
            await using var conn2 = new MySqlConnection(connectionString);
            await conn2.OpenAsync();
            using var command2 = new MySqlCommand($"SELECT * from ranglista", conn2);
            await using var reader2 = await command2.ExecuteReaderAsync();
            if(!reader2.HasRows) return (kerdessor, [], "No data found in ranglista");
            while (await reader2.ReadAsync())
            {
                ranglista.Add(new RanglistaRekord(reader.GetString(0), reader.GetInt32(1), reader.GetInt32(2)));
            }
            await conn2.CloseAsync();
        }
        catch(Exception e) {
            return ([], [], e.Message);
        } 
    }

    public static async Task UpdateData((List<Kerdes> newRows, List<Kerdes> deletedRows, List<Kerdes> changedRows) data) {
        string connectionString = $"Server={server};User ID={DBusername};Password={DBpassword};Database={database}";
        try {
            await using var conn1 = new MySqlConnection(connectionString);
            await conn1.OpenAsync();
            string comm = "";

            foreach(Kerdes kerdes in data.deletedRows) {
                comm += $"DELETE FROM kerdesek WHERE id={kerdes.id};";
            }

            foreach(Kerdes kerdes in data.changedRows) {
                comm += $"UPDATE `kerdesek` SET `szoveg`='{kerdes.szoveg}',`helyes_valasz`='{kerdes.valaszok[0]}',`rossz_valasz_1`='{kerdes.valaszok[1]}',`rossz_valasz_2`='{kerdes.valaszok[2]}',`rossz_valasz_3`='{kerdes.valaszok[3]}',`nehezsegi_szint`={kerdes.nehezseg},`kepurl`='{kerdes.kepforras}' WHERE id={kerdes.id};";
            }

            foreach(Kerdes kerdes in data.newRows) {
                comm += $"INSERT INTO `kerdesek`(`szoveg`, `helyes_valasz`, `rossz_valasz_1`, `rossz_valasz_2`, `rossz_valasz_3`, `nehezsegi_szint`, `kepurl`) VALUES ('{kerdes.szoveg}','{kerdes.valaszok[0]}','{kerdes.valaszok[1]}','{kerdes.valaszok[2]}','{kerdes.valaszok[3]}',{kerdes.nehezseg},'{kerdes.kepforras}')";
            }

            using var command = new MySqlCommand(comm, conn1);
            await using var reader = await command.ExecuteReaderAsync();
        }
        catch(Exception e) {
            System.Console.WriteLine(e.Message);
        } 
    }
}

