
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace LodgeLink
{
    public class RoomRepository
    {
        // Retrieve all rooms from SQL Server
        public List<Room> GetAllRooms()
        {
            List<Room> rooms = new List<Room>();

            using (SqlConnection connection =
                DatabaseHelper.GetConnection())
            {
                string query = @"
                    SELECT RoomId, RoomNumber, RoomType,
                           Capacity, PricePerNight, Status
                    FROM Rooms
                    ORDER BY RoomId DESC";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader =
                        command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Room room = new Room
                            {
                                RoomId = reader.GetInt32(0),
                                RoomNumber = reader.GetString(1),
                                RoomType = reader.GetString(2),
                                Capacity = reader.GetInt32(3),
                                PricePerNight = reader.GetDecimal(4),
                                Status = reader.GetString(5)
                            };

                            rooms.Add(room);
                        }
                    }
                }
            }

            return rooms;
        }

        // Add a new room to SQL Server
        public int AddRoom(Room room)
        {
            using (SqlConnection connection =
                DatabaseHelper.GetConnection())
            {
                string query = @"
                    INSERT INTO Rooms
                    (RoomNumber, RoomType, Capacity,
                     PricePerNight, Status)

                    OUTPUT INSERTED.RoomId

                    VALUES
                    (@RoomNumber, @RoomType, @Capacity,
                     @PricePerNight, @Status)";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@RoomNumber", room.RoomNumber);

                    command.Parameters.AddWithValue(
                        "@RoomType", room.RoomType);

                    command.Parameters.AddWithValue(
                        "@Capacity", room.Capacity);

                    command.Parameters.AddWithValue(
                        "@PricePerNight", room.PricePerNight);

                    command.Parameters.AddWithValue(
                        "@Status", room.Status);

                    connection.Open();

                    return Convert.ToInt32(
                        command.ExecuteScalar());
                }
            }
        }
    }
}
