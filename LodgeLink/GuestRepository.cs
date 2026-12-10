
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace LodgeLink
{
    public class GuestRepository
    {
        // Retrieve all guests from SQL Server
        public List<Guest> GetAllGuests()
        {
            List<Guest> guests = new List<Guest>();

            using (SqlConnection connection =
                DatabaseHelper.GetConnection())
            {
                string query = @"
                    SELECT GuestId, FirstName, LastName,
                           Email, PhoneNumber, DateRegistered
                    FROM Guests
                    ORDER BY GuestId DESC";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader =
                        command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Guest guest = new Guest
                            {
                                GuestId = reader.GetInt32(0),
                                FirstName = reader.GetString(1),
                                LastName = reader.GetString(2),
                                Email = reader.GetString(3),
                                PhoneNumber = reader.GetString(4),
                                DateRegistered = reader.GetDateTime(5)
                            };

                            guests.Add(guest);
                        }
                    }
                }
            }

            return guests;
        }

        // Add a new guest to SQL Server
        public int AddGuest(Guest guest)
        {
            using (SqlConnection connection =
                DatabaseHelper.GetConnection())
            {
                string query = @"
                    INSERT INTO Guests
                    (FirstName, LastName, Email,
                     PhoneNumber, DateRegistered)

                    OUTPUT INSERTED.GuestId

                    VALUES
                    (@FirstName, @LastName, @Email,
                     @PhoneNumber, @DateRegistered)";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@FirstName", guest.FirstName);

                    command.Parameters.AddWithValue(
                        "@LastName", guest.LastName);

                    command.Parameters.AddWithValue(
                        "@Email", guest.Email);

                    command.Parameters.AddWithValue(
                        "@PhoneNumber", guest.PhoneNumber);

                    command.Parameters.AddWithValue(
                        "@DateRegistered", guest.DateRegistered);

                    connection.Open();

                    return (int)command.ExecuteScalar();
                }
            }
        }
    }
}
