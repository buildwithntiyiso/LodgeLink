
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace LodgeLink
{
    public class PaymentRepository
    {
        // Load confirmed bookings
        public List<Booking> GetConfirmedBookings()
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
                    WHERE Status = 'Confirmed'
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
                            bookings.Add(new Booking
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
                            });
                        }
                    }
                }
            }

            return bookings;
        }

        // Calculate outstanding balance
        public decimal GetOutstandingBalance(int bookingId)
        {
            using (SqlConnection connection =
                DatabaseHelper.GetConnection())
            {
                string query = @"
                    SELECT
                        b.TotalAmount -
                        ISNULL(
                            SUM(
                                CASE
                                    WHEN p.Status = 'Completed'
                                    THEN p.Amount
                                    ELSE 0
                                END
                            ), 0
                        )
                    FROM Bookings b
                    LEFT JOIN Payments p
                        ON b.BookingId = p.BookingId
                    WHERE b.BookingId = @BookingId
                    GROUP BY b.TotalAmount";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@BookingId", SqlDbType.Int).Value =
                        bookingId;

                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                        return 0;

                    return Math.Max(0, Convert.ToDecimal(result));
                }
            }
        }

        // Load payment history
        public List<Payment> GetAllPayments()
        {
            List<Payment> payments = new List<Payment>();

            using (SqlConnection connection =
                DatabaseHelper.GetConnection())
            {
                string query = @"
                    SELECT PaymentId, BookingId, Amount,
                           PaymentDate, PaymentMethod,
                           ReferenceNumber, Status
                    FROM Payments
                    ORDER BY PaymentId DESC";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader =
                        command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            payments.Add(new Payment
                            {
                                PaymentId = reader.GetInt32(0),
                                BookingId = reader.GetInt32(1),
                                Amount = reader.GetDecimal(2),
                                PaymentDate = reader.GetDateTime(3),
                                PaymentMethod = reader.GetString(4),
                                ReferenceNumber = reader.IsDBNull(5)
                                    ? null
                                    : reader.GetString(5),
                                Status = reader.GetString(6)
                            });
                        }
                    }
                }
            }

            return payments;
        }

        // Record payment and update booking status
        public int AddPayment(Payment payment)
        {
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
                        decimal totalAmount;
                        decimal totalPaid;

                        string balanceQuery = @"
                            SELECT
                                b.TotalAmount,
                                ISNULL(
                                    SUM(
                                        CASE
                                            WHEN p.Status = 'Completed'
                                            THEN p.Amount
                                            ELSE 0
                                        END
                                    ), 0
                                )
                            FROM Bookings b WITH (UPDLOCK, HOLDLOCK)
                            LEFT JOIN Payments p
                                ON b.BookingId = p.BookingId
                            WHERE b.BookingId = @BookingId
                            AND b.Status = 'Confirmed'
                            GROUP BY b.TotalAmount";

                        using (SqlCommand command =
                            new SqlCommand(
                                balanceQuery,
                                connection,
                                transaction))
                        {
                            command.Parameters.Add(
                                "@BookingId", SqlDbType.Int).Value =
                                payment.BookingId;

                            using (SqlDataReader reader =
                                command.ExecuteReader())
                            {
                                if (!reader.Read())
                                {
                                    throw new InvalidOperationException(
                                        "The selected booking could not be found.");
                                }

                                totalAmount = reader.GetDecimal(0);
                                totalPaid = reader.GetDecimal(1);
                            }
                        }

                        decimal outstanding =
                            totalAmount - totalPaid;

                        if (payment.Amount <= 0)
                        {
                            throw new InvalidOperationException(
                                "Payment amount must be greater than zero.");
                        }

                        if (payment.Amount > outstanding)
                        {
                            throw new InvalidOperationException(
                                "Payment exceeds the outstanding balance of R" +
                                Math.Max(0, outstanding).ToString("0.00"));
                        }

                        // Insert payment
                        string insertQuery = @"
                            INSERT INTO Payments
                            (
                                BookingId,
                                Amount,
                                PaymentDate,
                                PaymentMethod,
                                ReferenceNumber,
                                Status
                            )
                            OUTPUT INSERTED.PaymentId
                            VALUES
                            (
                                @BookingId,
                                @Amount,
                                @PaymentDate,
                                @PaymentMethod,
                                @ReferenceNumber,
                                @Status
                            )";

                        int paymentId;

                        using (SqlCommand command =
                            new SqlCommand(
                                insertQuery,
                                connection,
                                transaction))
                        {
                            command.Parameters.Add(
                                "@BookingId", SqlDbType.Int).Value =
                                payment.BookingId;

                            SqlParameter amountParameter =
                                command.Parameters.Add(
                                    "@Amount", SqlDbType.Decimal);

                            amountParameter.Precision = 10;
                            amountParameter.Scale = 2;
                            amountParameter.Value = payment.Amount;

                            command.Parameters.Add(
                                "@PaymentDate", SqlDbType.DateTime2).Value =
                                payment.PaymentDate;

                            command.Parameters.Add(
                                "@PaymentMethod", SqlDbType.NVarChar, 30).Value =
                                payment.PaymentMethod;

                            command.Parameters.Add(
                                "@ReferenceNumber", SqlDbType.NVarChar, 100).Value =
                                string.IsNullOrWhiteSpace(payment.ReferenceNumber)
                                    ? (object)DBNull.Value
                                    : payment.ReferenceNumber;

                            command.Parameters.Add(
                                "@Status", SqlDbType.NVarChar, 30).Value =
                                "Completed";

                            paymentId = Convert.ToInt32(
                                command.ExecuteScalar());
                        }

                        // Update booking payment status
                        decimal newTotalPaid =
                            totalPaid + payment.Amount;

                        string newStatus =
                            newTotalPaid >= totalAmount
                                ? "Paid"
                                : "Partially Paid";

                        string updateQuery = @"
                            UPDATE Bookings
                            SET PaymentStatus = @PaymentStatus
                            WHERE BookingId = @BookingId";

                        using (SqlCommand command =
                            new SqlCommand(
                                updateQuery,
                                connection,
                                transaction))
                        {
                            command.Parameters.Add(
                                "@PaymentStatus", SqlDbType.NVarChar, 30).Value =
                                newStatus;

                            command.Parameters.Add(
                                "@BookingId", SqlDbType.Int).Value =
                                payment.BookingId;

                            command.ExecuteNonQuery();
                        }

                        transaction.Commit();

                        return paymentId;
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
