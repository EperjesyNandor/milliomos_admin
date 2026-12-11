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

    public static async Task<(List<Kerdes> Kerdessor, string errorMessage)> FetchData() {
        string connectionString = $"Server={server};User ID={DBusername};Password={DBpassword};Database={database}";
        try {
            await using var conn1 = new MySqlConnection(connectionString);
            await conn1.OpenAsync();
            using var command = new MySqlCommand($"SELECT * from kerdesek", conn1);
            await using var reader = await command.ExecuteReaderAsync();
            List<Kerdes> kerdessor = [];


            if(!reader.HasRows) return ([], "No data found in kerdesek");

            while (await reader.ReadAsync()) {
                kerdessor.Add(new Kerdes(reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetString(3), reader.GetString(4), reader.GetString(5), reader.GetInt32(6), reader.GetString(7)));
            }
            await conn1.CloseAsync();

            return (kerdessor, "");
        }
        catch(Exception e) {
            return ([], e.Message);
        } 
    }

    public static async Task UpdateData((List<Kerdes> newRows, List<Kerdes> deletedRows, List<Kerdes> changedRows) data) {
        string connectionString = $"Server={server};User ID={DBusername};Password={DBpassword};Database={database}";
        try {
            await using var conn1 = new MySqlConnection(connectionString);
            await conn1.OpenAsync();

            foreach (var kerdes in data.deletedRows)
            {
                await using var cmd = new MySqlCommand("DELETE FROM kerdesek WHERE id = @id", conn1);

                cmd.Parameters.AddWithValue("@id", kerdes.id);

                await cmd.ExecuteNonQueryAsync();
            }

            const string updateSql = @"
            UPDATE kerdesek SET
                szoveg = @szoveg,
                helyes_valasz = @helyesValasz,
                rossz_valasz_1 = @rossz1,
                rossz_valasz_2 = @rossz2,
                rossz_valasz_3 = @rossz3,
                nehezsegi_szint = @nehezseg,
                kepurl = @kepurl
            WHERE id = @id";

            foreach (var kerdes in data.changedRows)
            {
                await using var cmd = new MySqlCommand(updateSql, conn1);

                cmd.Parameters.AddWithValue("@szoveg", kerdes.szoveg);
                cmd.Parameters.AddWithValue("@helyesValasz", kerdes.valaszok[0]);
                cmd.Parameters.AddWithValue("@rossz1", kerdes.valaszok[1]);
                cmd.Parameters.AddWithValue("@rossz2", kerdes.valaszok[2]);
                cmd.Parameters.AddWithValue("@rossz3", kerdes.valaszok[3]);
                cmd.Parameters.AddWithValue("@nehezseg", kerdes.nehezseg);
                cmd.Parameters.AddWithValue("@kepurl", kerdes.kepforras);
                cmd.Parameters.AddWithValue("@id", kerdes.id);

                await cmd.ExecuteNonQueryAsync();
            }


            const string insertSql = @"
            INSERT INTO kerdesek
            (
                szoveg,
                helyes_valasz,
                rossz_valasz_1,
                rossz_valasz_2,
                rossz_valasz_3,
                nehezsegi_szint,
                kepurl
            )
            VALUES
            (
                @szoveg,
                @helyesValasz,
                @rossz1,
                @rossz2,
                @rossz3,
                @nehezseg,
                @kepurl
            )";

            foreach (var kerdes in data.newRows)
            {
                await using var cmd = new MySqlCommand(insertSql, conn1);

                cmd.Parameters.AddWithValue("@szoveg", kerdes.szoveg);
                cmd.Parameters.AddWithValue("@helyesValasz", kerdes.valaszok[0]);
                cmd.Parameters.AddWithValue("@rossz1", kerdes.valaszok[1]);
                cmd.Parameters.AddWithValue("@rossz2", kerdes.valaszok[2]);
                cmd.Parameters.AddWithValue("@rossz3", kerdes.valaszok[3]);
                cmd.Parameters.AddWithValue("@nehezseg", kerdes.nehezseg);
                cmd.Parameters.AddWithValue("@kepurl", kerdes.kepforras);

                await cmd.ExecuteNonQueryAsync();
            }
        }
        catch(Exception e) {
            System.Console.WriteLine(e.Message);
        } 
    }
}

