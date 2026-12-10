
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace LodgeLink
{
    public class BookingRepository
    {
        // Retrieve all bookings from SQL Server
        public List<Booking> GetAllBookings()
        {
            List<Booking> bookings = new List<Booking>();

            using (SqlConnection connection =
                DatabaseHelper.GetConnection())
            {
                string query = @"
                    SELECT BookingId, GuestId, RoomId,
                           CheckInDate, CheckOutDate,
                           NumberOfGuests, TotalAmount,
                           Status, PaymentStatus
                    FROM Bookings
                    ORDER BY BookingId DESC";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader =
                        command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Booking booking = new Booking
                            {
                                BookingId = reader.GetInt32(0),
                                GuestId = reader.GetInt32(1),
                                RoomId = reader.GetInt32(2),
                                CheckInDate = reader.GetDateTime(3),
                                CheckOutDate = reader.GetDateTime(4),
                                NumberOfGuests = reader.GetInt32(5),
                                TotalAmount = reader.GetDecimal(6),
                                Status = reader.GetString(7),
                                PaymentStatus = reader.GetString(8)
                            };

                            bookings.Add(booking);
                        }
                    }
                }
            }

            return bookings;
        }

        // Retrieve rooms available for the selected dates
        public List<Room> GetAvailableRooms(
          DateTime checkIn,
          DateTime checkOut,
          int numberOfGuests)
        {
            List<Room> rooms = new List<Room>();

            using (SqlConnection connection =
                DatabaseHelper.GetConnection())
            {
                string query = @"
                    SELECT r.RoomId, r.RoomNumber,
                           r.RoomType, r.Capacity,
                           r.PricePerNight, r.Status
                    FROM Rooms r
                       WHERE r.Status = 'Available'
                       AND r.Capacity >= @NumberOfGuests
                       AND NOT EXISTS
                    (
                        SELECT 1
                        FROM Bookings b
                        WHERE b.RoomId = r.RoomId
                        AND b.Status = 'Confirmed'
                        AND @CheckIn < b.CheckOutDate
                        AND @CheckOut > b.CheckInDate
                    )
                    ORDER BY r.RoomNumber";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@CheckIn", SqlDbType.Date).Value =
                        checkIn.Date;

                    command.Parameters.Add(
                        "@CheckOut", SqlDbType.Date).Value =
                        checkOut.Date;
                    command.Parameters.Add(
                        "@NumberOfGuests", SqlDbType.Int).Value =
                         numberOfGuests;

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

        // Save a booking to SQL Server

        public int AddBooking(Booking booking)
        {
            // Validate booking information
            if (booking == null)
            {
                throw new ArgumentNullException(
                    "booking",
                    "Booking information cannot be empty.");
            }

            if (booking.CheckOutDate.Date <=
                booking.CheckInDate.Date)
            {
                throw new ArgumentException(
                    "Check-out date must be after check-in date.");
            }

            if (booking.NumberOfGuests <= 0)
            {
                throw new ArgumentException(
                    "Number of guests must be greater than zero.");
            }

            if (booking.TotalAmount < 0)
            {
                throw new ArgumentException(
                    "Booking amount cannot be negative.");
            }

            using (SqlConnection connection =
                DatabaseHelper.GetConnection())

            {
                connection.Open();

                using (SqlTransaction transaction =
                    connection.BeginTransaction(
                        IsolationLevel.Serializable))
                {
                    try
                    {
                        // Verify that the room is still available
                        string availabilityQuery = @"
                            SELECT RoomId
                            FROM Rooms WITH (UPDLOCK, HOLDLOCK)
                            WHERE RoomId = @RoomId
                            AND Status = 'Available'
                            AND Capacity >= @NumberOfGuests
                            AND NOT EXISTS
                            (
                                SELECT 1
                                FROM Bookings b
                                WHERE b.RoomId = Rooms.RoomId
                                AND b.Status = 'Confirmed'
                                AND @CheckIn < b.CheckOutDate
                                AND @CheckOut > b.CheckInDate
                            )";

                        using (SqlCommand availabilityCommand =
                            new SqlCommand(
                                availabilityQuery,
                                connection,
                                transaction))
                        {
                            availabilityCommand.Parameters.Add(
                                "@RoomId", SqlDbType.Int).Value =
                                booking.RoomId;

                            availabilityCommand.Parameters.Add(
                                "@NumberOfGuests", SqlDbType.Int).Value =
                                booking.NumberOfGuests;

                            availabilityCommand.Parameters.Add(
                                "@CheckIn", SqlDbType.Date).Value =
                                booking.CheckInDate.Date;

                            availabilityCommand.Parameters.Add(
                                "@CheckOut", SqlDbType.Date).Value =
                                booking.CheckOutDate.Date;

                            object result =
                                availabilityCommand.ExecuteScalar();

                            if (result == null)
                            {
                                throw new InvalidOperationException(
                                    "This room is no longer available " +
                                    "for the selected dates.");
                            }
                        }

                        // Insert the booking
                        string insertQuery = @"
                            INSERT INTO Bookings
                            (
                                GuestId,
                                RoomId,
                                CheckInDate,
                                CheckOutDate,
                                NumberOfGuests,
                                TotalAmount,
                                Status,
                                PaymentStatus
                            )
                            OUTPUT INSERTED.BookingId
                            VALUES
                            (
                                @GuestId,
                                @RoomId,
                                @CheckInDate,
                                @CheckOutDate,
                                @NumberOfGuests,
                                @TotalAmount,
                                @Status,
                                @PaymentStatus
                            )";

                        int bookingId;

                        using (SqlCommand insertCommand =
                            new SqlCommand(
                                insertQuery,
                                connection,
                                transaction))
                        {
                            insertCommand.Parameters.Add(
                                "@GuestId", SqlDbType.Int).Value =
                                booking.GuestId;

                            insertCommand.Parameters.Add(
                                "@RoomId", SqlDbType.Int).Value =
                                booking.RoomId;

                            insertCommand.Parameters.Add(
                                "@CheckInDate", SqlDbType.Date).Value =
                                booking.CheckInDate.Date;

                            insertCommand.Parameters.Add(
                                "@CheckOutDate", SqlDbType.Date).Value =
                                booking.CheckOutDate.Date;

                            insertCommand.Parameters.Add(
                                "@NumberOfGuests", SqlDbType.Int).Value =
                                booking.NumberOfGuests;

                            insertCommand.Parameters.Add(
                                "@TotalAmount", SqlDbType.Decimal).Value =
                                booking.TotalAmount;

                            insertCommand.Parameters.Add(
                                "@Status", SqlDbType.NVarChar, 30).Value =
                                booking.Status;

                            insertCommand.Parameters.Add(
                                "@PaymentStatus", SqlDbType.NVarChar, 30).Value =
                                booking.PaymentStatus;

                            bookingId = Convert.ToInt32(
                                insertCommand.ExecuteScalar());
                        }

                        transaction.Commit();

                        return bookingId;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}

