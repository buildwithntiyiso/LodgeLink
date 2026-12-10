
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace LodgeLink
{
    // Dashboard statistics model
    public class ReportSummary
    {
        public int TotalGuests { get; set; }
        public int TotalRooms { get; set; }
        public int TotalBookings { get; set; }
        public decimal RevenueReceived { get; set; }
        public decimal OutstandingPayments { get; set; }
        public int OccupiedRooms { get; set; }
    }

    // Monthly revenue model
    public class MonthlyRevenue
    {
        public DateTime Month { get; set; }
        public decimal Revenue { get; set; }
    }

    // Recent bookings model
    public class RecentBooking
    {
        public int BookingId { get; set; }
        public string GuestName { get; set; }
        public string RoomNumber { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public string Status { get; set; }
    }

    public class ReportRepository
    {
        // Retrieve dashboard statistics
        public ReportSummary GetReportSummary()
        {
            ReportSummary summary = new ReportSummary();

            using (SqlConnection connection =
                DatabaseHelper.GetConnection())
            {
                string query = @"
                    SELECT
                        (SELECT COUNT(*) FROM Guests)
                            AS TotalGuests,

                        (SELECT COUNT(*) FROM Rooms)
                            AS TotalRooms,

                        (SELECT COUNT(*) FROM Bookings)
                            AS TotalBookings,

                        (
                            SELECT ISNULL(SUM(Amount), 0)
                            FROM Payments
                            WHERE Status = 'Completed'
                        ) AS RevenueReceived,

                        (
                            SELECT ISNULL(
                                SUM(
                                    CASE
                                        WHEN b.TotalAmount - p.AmountPaid > 0
                                        THEN b.TotalAmount - p.AmountPaid
                                        ELSE 0
                                    END
                                ), 0
                            )
                            FROM Bookings b
                            OUTER APPLY
                            (
                                SELECT ISNULL(SUM(p.Amount), 0)
                                    AS AmountPaid
                                FROM Payments p
                                WHERE p.BookingId = b.BookingId
                                AND p.Status = 'Completed'
                            ) p
                        ) AS OutstandingPayments,

                        (
                            SELECT COUNT(DISTINCT RoomId)
                            FROM Bookings
                            WHERE Status = 'Confirmed'
                            AND CheckInDate <= @Today
                            AND CheckOutDate > @Today
                        ) AS OccupiedRooms";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@Today", SqlDbType.Date).Value =
                        DateTime.Today;

                    connection.Open();

                    using (SqlDataReader reader =
                        command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            summary.TotalGuests =
                                reader.GetInt32(0);

                            summary.TotalRooms =
                                reader.GetInt32(1);

                            summary.TotalBookings =
                                reader.GetInt32(2);

                            summary.RevenueReceived =
                                reader.GetDecimal(3);

                            summary.OutstandingPayments =
                                reader.GetDecimal(4);

                            summary.OccupiedRooms =
                                reader.GetInt32(5);
                        }
                    }
                }
            }

            return summary;
        }

        // Retrieve revenue for the last six months
        public List<MonthlyRevenue> GetMonthlyRevenue()
        {
            List<MonthlyRevenue> monthlyData =
                new List<MonthlyRevenue>();

            DateTime currentMonth = new DateTime(
                DateTime.Today.Year,
                DateTime.Today.Month,
                1);

            using (SqlConnection connection =
                DatabaseHelper.GetConnection())
            {
                string query = @"
                    WITH Months AS
                    (
                        SELECT @Month0 AS MonthStart
                        UNION ALL SELECT @Month1
                        UNION ALL SELECT @Month2
                        UNION ALL SELECT @Month3
                        UNION ALL SELECT @Month4
                        UNION ALL SELECT @Month5
                    )
                    SELECT
                        m.MonthStart,
                        ISNULL(SUM(p.Amount), 0) AS Revenue
                    FROM Months m
                    LEFT JOIN Payments p
                        ON p.PaymentDate >= m.MonthStart
                        AND p.PaymentDate <
                            DATEADD(MONTH, 1, m.MonthStart)
                        AND p.Status = 'Completed'
                    GROUP BY m.MonthStart
                    ORDER BY m.MonthStart";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    for (int i = 5; i >= 0; i--)
                    {
                        DateTime month =
                            currentMonth.AddMonths(-i);

                        command.Parameters.Add(
                            "@Month" + i,
                            SqlDbType.Date).Value = month;
                    }

                    connection.Open();

                    using (SqlDataReader reader =
                        command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            monthlyData.Add(
                                new MonthlyRevenue
                                {
                                    Month = reader.GetDateTime(0),
                                    Revenue = reader.GetDecimal(1)
                                });
                        }
                    }
                }
            }

            return monthlyData;
        }

        // Retrieve the five most recent bookings
        public List<RecentBooking> GetRecentBookings()
        {
            List<RecentBooking> recentBookings =
                new List<RecentBooking>();

            using (SqlConnection connection =
                DatabaseHelper.GetConnection())
            {
                string query = @"
                    SELECT TOP 5
                        b.BookingId,
                        g.FirstName + ' ' + g.LastName AS GuestName,
                        r.RoomNumber,
                        b.CheckInDate,
                        b.CheckOutDate,
                        b.Status
                    FROM Bookings b
                    INNER JOIN Guests g
                        ON b.GuestId = g.GuestId
                    INNER JOIN Rooms r
                        ON b.RoomId = r.RoomId
                    ORDER BY b.BookingId DESC";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader =
                        command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            recentBookings.Add(
                                new RecentBooking
                                {
                                    BookingId =
                                        reader.GetInt32(0),

                                    GuestName =
                                        reader.GetString(1),

                                    RoomNumber =
                                        reader.GetString(2),

                                    CheckInDate =
                                        reader.GetDateTime(3),

                                    CheckOutDate =
                                        reader.GetDateTime(4),

                                    Status =
                                        reader.GetString(5)
                                });
                        }
                    }
                }
            }

            return recentBookings;
        }
    }
}