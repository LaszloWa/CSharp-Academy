using System.Globalization;
using Microsoft.Data.Sqlite;

namespace HabitLoggerLibrary
{
    /*
    Methods needed:
    - Create DB
    - Read from DB
    - Update DB
    - Delete from DB
    */
    public class HabitLogger
    {
        static readonly string connectionString = "Data Source=habit-tracker.db";

        public static void CreateTable()
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                SqliteCommand tableCmd = connection.CreateCommand();

                tableCmd.CommandText = """
                        CREATE TABLE IF NOT EXISTS drinking_water (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Date TEXT,
                            Quantity INTEGER
                            )
                    """;

                tableCmd.ExecuteNonQuery();

                connection.Close();
            }
        }

        public static void GetUserInput()
        {
            Console.Clear();

            Console.WriteLine("Welcome to your own Habit Logger!");
            Console.WriteLine("Here you can track your habits. ");

            bool exit = false;

            while (exit == false)
            {
                Console.WriteLine("\nMain Menu");
                Console.WriteLine("Pick one of the following options:");
                Console.WriteLine("1. Log habit");
                Console.WriteLine("2. View logged habits");
                Console.WriteLine("3. Update an entry");
                Console.WriteLine("4. Delete an entry");
                Console.WriteLine("5. Delete all entries");
                Console.WriteLine("0. Exit program");
                Console.WriteLine("--------------------------\n");

                string? userInput = Console.ReadLine();

                switch (userInput)
                {
                    case "1":
                    {
                        LogHabit();
                        break;
                    }
                    case "2":
                    {
                        ViewLoggedHabits();
                        break;
                    }
                    case "3":
                    {
                        UpdateEntry();
                        break;
                    }
                    case "4":
                    {
                        DeleteEntry();
                        break;
                    }
                    case "5":
                    {
                        DeleteAllEntries();
                        break;
                    }
                    case "0":
                    {
                        exit = true;
                        break;
                    }
                    default:
                    {
                        Console.WriteLine("Invalid input, please try again.");
                        break;
                    }
                }
            }
        }

        internal static void LogHabit()
        {
            string date = GetDateInput();

            int quantity = GetQuantityInput();

            InsertRow(date, quantity);
        }

        internal static string GetDateInput()
        {
            Console.WriteLine(
                "Please enter the date you want to log the habit on, in the format dd-mm-yy"
            );

            string? dateInput = Console.ReadLine();

            while (
                !DateTime.TryParseExact(
                    dateInput,
                    "dd-MM-yy",
                    new CultureInfo("en-US"),
                    DateTimeStyles.None,
                    out _
                )
            )
            {
                Console.WriteLine(
                    "Invalid date or format (Format: dd-mm-yy). Please enter a date in the correct format."
                );
                dateInput = Console.ReadLine();
            }

            return dateInput;
        }

        internal static int GetQuantityInput()
        {
            Console.WriteLine(
                "Please enter the quantity you would like to log. Quantity has to be an integer (whole number, no decimals)."
            );

            string? quantityInput = Console.ReadLine();
            int quantity;

            while (!int.TryParse(quantityInput, out quantity))
            {
                Console.WriteLine(
                    "Invalid quantity. The quantity needs to be an integer. Please try again."
                );
                quantityInput = Console.ReadLine();
            }

            return quantity;
        }

        internal static void InsertRow(string Date, int Quantity)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                SqliteCommand tableCmd = connection.CreateCommand();

                tableCmd.CommandText = $"""
                        INSERT INTO drinking_water (Date, Quantity) 
                        VALUES('{Date}', {Quantity})
                    """;

                tableCmd.ExecuteNonQuery();

                connection.Close();
            }
        }

        internal static void ViewLoggedHabits()
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                SqliteCommand tableCmd = connection.CreateCommand();

                tableCmd.CommandText = $"""
                        SELECT Id, Date, Quantity
                        FROM drinking_water
                    """;

                var reader = tableCmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        int id = reader.GetInt32(0);
                        string date = reader.GetString(1);
                        int quantity = reader.GetInt32(2);
                        Console.WriteLine($"Id: {id}, Date: {date}, Quantity: {quantity}");
                    }
                }
                else
                {
                    Console.WriteLine("No entries found.");
                }

                connection.Close();
            }
        }

        internal static void UpdateEntry()
        {
            ViewLoggedHabits();

            Console.WriteLine("Please enter the id of the entry you would like to update:");

            string? idInput = Console.ReadLine();
            int cleanIdInput;

            while (!int.TryParse(idInput, out cleanIdInput))
            {
                Console.WriteLine("Invalid input. Please enter a valid id.");
                idInput = Console.ReadLine();
            }

            string newDate = GetDateInput();

            int newQuantity = GetQuantityInput();

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                var sql =
                    "UPDATE drinking_water SET Date = @date, Quantity = @quantity WHERE id = @id";

                SqliteCommand tableCmd = connection.CreateCommand();
                tableCmd.CommandText = sql;

                tableCmd.Parameters.AddWithValue("@id", cleanIdInput);
                tableCmd.Parameters.AddWithValue("@date", newDate);
                tableCmd.Parameters.AddWithValue("@quantity", newQuantity);

                var rowsUpdated = tableCmd.ExecuteNonQuery();

                if (rowsUpdated == 0)
                {
                    Console.WriteLine(
                        "Something went wrong updating the rows. Nothing was updated. Please try again."
                    );
                }
                else
                {
                    Console.WriteLine($"Successfully updated entry with Id {cleanIdInput}");
                }
            }
        }

        internal static void DeleteEntry()
        {
            ViewLoggedHabits();

            Console.WriteLine("Please enter the id of the entry you would like to delete:");

            string? idInput = Console.ReadLine();
            int cleanIdInput;

            while (!int.TryParse(idInput, out cleanIdInput))
            {
                Console.WriteLine("Invalid input. Please enter a valid id.");
                idInput = Console.ReadLine();
            }

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                var sql = "DELETE FROM drinking_water WHERE Id = @id";

                SqliteCommand tableCmd = connection.CreateCommand();
                tableCmd.CommandText = sql;

                tableCmd.Parameters.AddWithValue("@id", cleanIdInput);

                var rowsUpdated = tableCmd.ExecuteNonQuery();

                if (rowsUpdated == 0)
                {
                    Console.WriteLine(
                        "Something went wrong deleting the entry. Nothing was deleted. Please try again."
                    );
                }
                else
                {
                    Console.WriteLine($"Successfully deleted entry with Id {cleanIdInput}");
                }
            }
        }

        internal static void DeleteAllEntries()
        {
            ViewLoggedHabits();

            Console.WriteLine("Are you sure you want to delete all entries? yes/no");

            string? input = Console.ReadLine();

            while (input != "yes" && input != "no")
            {
                Console.WriteLine("Invalid input. Please enter either yes or no");
                input = Console.ReadLine();
            }

            if (input == "no")
            {
                return;
            }

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                var sql = "DELETE FROM drinking_water";

                SqliteCommand tableCmd = connection.CreateCommand();
                tableCmd.CommandText = sql;

                var rowsDeleted = tableCmd.ExecuteNonQuery();

                if (rowsDeleted == 0)
                {
                    Console.WriteLine(
                        "Something went wrong deleting all entries. Nothing was deleted. Please try again."
                    );
                }
                else
                {
                    Console.WriteLine($"Successfully deleted all entries.");
                }
            }
        }
    }
}
