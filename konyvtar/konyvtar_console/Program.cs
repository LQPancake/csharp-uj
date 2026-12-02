using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.PerformanceData;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using konyvtar_classLibrary;
using MySql.Data.MySqlClient;

namespace konyvtar_console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Felhasználó: ");
            string username = Console.ReadLine();
            Console.Write("jelszó: ");
            string password = Console.ReadLine();
            string connectionString = "server=localhost;database=konyvtar;uid=" + username + ";pwd=" + password + ";";
            try
            {
                MySqlConnection connection = new MySqlConnection(connectionString);
                connection.Open();
                connection.Close();
                Console.WriteLine("kapcsolat működik");
            }
            catch (MySqlException ex)
            {
                Console.WriteLine(ex.Message);
                Console.ReadKey();
                return;
            }
            Console.ReadKey();
            void KolcsonzokListazasa()
            {
                string parancsSelect = "SELECT * FROM kolcsonzok";

                using (MySqlConnection listaCon = new MySqlConnection(connectionString))
                {
                    listaCon.Open();

                    using (MySqlCommand commandSelect = new MySqlCommand(parancsSelect, listaCon))
                    using (MySqlDataReader adatok = commandSelect.ExecuteReader())
                    {
                        while (adatok.Read())
                        {
                            Console.WriteLine($"{adatok["kolcsonzokID"]}, {adatok["kolcsonzoNev"]}, " +
                                $"{adatok["kolcsonzoTelefonSzam"]}, {adatok["kolcsonzoCime"]}, {adatok["kolcsonzoEmail"]}");
                        }
                    }
                }
            }
            bool fut = true;

            while (fut)
            {
                Console.Clear();
                Console.WriteLine("=== FŐMENÜ ===");
                Console.WriteLine("1. Insert");
                Console.WriteLine("2. Select");
                Console.WriteLine("3. Update");
                Console.WriteLine("4. Delete");
                Console.WriteLine("0. Exit");
                Console.Write("Válassz egy menüpontot: ");
                string valasztas = Console.ReadLine();
                switch (valasztas)
                {
                    case "1":
                        Console.WriteLine("Kölcsönző szeméyek adatainak felvitele. ");
                        Console.WriteLine("--------------------------------------\n");
                        while (true)
                        {
                            Console.Write("Kölcsönző neve(*): ");
                            string nev = Console.ReadLine();
                            if (nev == "") break;
                            Console.Write("Kölcsönző telefon száma: ");
                            string telefon = Console.ReadLine();
                            Console.Write("Kölcsönző címe: ");
                            string cim = Console.ReadLine();
                            Console.Write("Kölcsönző email címe: ");
                            string email = Console.ReadLine();
                            string parancsString = $"INSERT INTO kolcsonzok (kolcsonzoNev, kolcsonzoTelefonSzam, kolcsonzoCime," +
                                $" kolcsonzoEmail) VALUES ('{nev}','{telefon}','{cim}','{email}')";

                            try
                            {
                                MySqlConnection beszurasCon = new MySqlConnection(connectionString);
                                beszurasCon.Open();
                                MySqlCommand insertKolcsonzo = new MySqlCommand(parancsString, beszurasCon);
                                insertKolcsonzo.ExecuteNonQuery();
                                beszurasCon.Close();
                            }
                            catch (MySqlException ex)
                            {
                                Console.WriteLine(ex.Message);
                            }
                        }
                        break;
                    case "2":
                        Console.Clear();
                        KolcsonzokListazasa();
                        Console.WriteLine("\nNyomj meg egy gombot a főmenübe való visszatéréshez");
                        Console.ReadKey(true);
                        break;
                    case "3":
                        while (true)
                        {
                            Console.Clear();
                            Console.WriteLine("KÖLCSÖNZŐ MÓDOSÍTÁSA");
                            KolcsonzokListazasa();

                            Console.Write("\nMelyik ID-s sort szeretnéd megváltoztatni? (0 = kilépés): ");
                            if (!int.TryParse(Console.ReadLine(), out int modositas))
                            {
                                Console.WriteLine("Érvénytelen szám");
                                Console.ReadKey(true);
                                continue;
                            }

                            if (modositas == 0)
                                break;

                            Console.Write("Kölcsönző neve(*): ");
                            string nev2 = Console.ReadLine() ?? "";

                            Console.Write("Kölcsönző telefon száma: ");
                            string telefon2 = Console.ReadLine() ?? "";

                            Console.Write("Kölcsönző címe: ");
                            string cim2 = Console.ReadLine() ?? "";

                            Console.Write("Kölcsönző email címe: ");
                            string email2 = Console.ReadLine() ?? "";

                            string parancsUpdate = @"UPDATE kolcsonzok
                                SET kolcsonzoNev = @nev,
                                    kolcsonzoTelefonSzam = @telefon,
                                    kolcsonzoCime = @cim,
                                    kolcsonzoEmail = @email
                                WHERE kolcsonzokID = @id";

                            try
                            {
                                using (MySqlConnection conUpdate = new MySqlConnection(connectionString))
                                {
                                    conUpdate.Open();

                                    using (MySqlCommand cmdUpdate = new MySqlCommand(parancsUpdate, conUpdate))
                                    {
                                        cmdUpdate.Parameters.AddWithValue("@nev", nev2);
                                        cmdUpdate.Parameters.AddWithValue("@telefon", telefon2);
                                        cmdUpdate.Parameters.AddWithValue("@cim", cim2);
                                        cmdUpdate.Parameters.AddWithValue("@email", email2);
                                        cmdUpdate.Parameters.AddWithValue("@id", modositas);

                                        int modositottSorok = cmdUpdate.ExecuteNonQuery();
                                        Console.WriteLine(modositottSorok > 0
                                            ? $"Sikeres módosítás ({modositottSorok})"
                                            : "Nincs ilyen ID-jű kölcsönző");
                                    }
                                }
                            }
                            catch (MySqlException ex)
                            {
                                Console.WriteLine($"Adatbázis hiba: {ex.Message}");
                            }

                            Console.WriteLine("\nNyomj meg egy gombot a folytatáshoz");
                            Console.ReadKey(true);
                        }
                        break;
                    case "4":
                        while (true)
                        {
                            Console.Clear();
                            Console.WriteLine("KÖLCSÖNZŐ TÖRLÉSE");
                            KolcsonzokListazasa();

                            Console.Write("\nMelyik ID sort szeretnéd törölni? (0 = kilépés): ");
                            if (!int.TryParse(Console.ReadLine(), out int torlendoId))
                            {
                                Console.WriteLine("Érvénytelen szám");
                                Console.ReadKey(true);
                                continue;
                            }

                            if (torlendoId == 0)
                                break;

                            string parancsDelete = "DELETE FROM kolcsonzok WHERE kolcsonzokID = @id";

                            try
                            {
                                using (MySqlConnection conDelete = new MySqlConnection(connectionString))
                                {
                                    conDelete.Open();
                                    using (MySqlCommand cmdDelete = new MySqlCommand(parancsDelete, conDelete))
                                    {
                                        cmdDelete.Parameters.AddWithValue("@id", torlendoId);
                                        int toroltSorok = cmdDelete.ExecuteNonQuery();

                                        Console.WriteLine(toroltSorok > 0
                                            ? $"Sikeres törlés ({toroltSorok} sor)."
                                            : "Nem található ilyen ID-jű kölcsönző.");
                                    }
                                }
                            }
                            catch (MySqlException ex)
                            {
                                Console.WriteLine($"Adatbázis hiba: {ex.Message}");
                            }

                            Console.WriteLine("\nNyomj meg egy gombot a folytatáshoz");
                            Console.ReadKey(true);
                        }
                        break;
                }
            }

            Console.ReadKey();


            Console.WriteLine("\nNyomj meg egy gombot a főmenübe való visszatéréshez");
            Console.ReadKey(true);
        }
    }


}
