
using System;
using System.Drawing; 
using System.Windows.Forms;
using System.Collections.Generic;

namespace LodgeLink
{
    public class FrmReports : Form
    {
        private Label lblTotalGuests;
        private Label lblTotalRooms;
        private Label lblTotalBookings;
        private Label lblRevenue;
        private Label lblOutstanding;
        private Label lblOccupiedRooms;
        private readonly ReportRepository reportRepository = new ReportRepository();

        private DataGridView dgvMonthlyRevenue;

        public FrmReports()
        {
            InitializeReportsForm();
        }

        private void InitializeReportsForm()
        {
            Text = "Reports and Analytics";
            Size = new Size(900, 550);
            BackColor = Color.FromArgb(245, 247, 250);

            CreateReportCards();
            CreateMonthlyRevenueTable();

            RefreshReports();
        }

        private void CreateReportCards()
        {
            CreateStatCard(
                "Total Guests",
                "0",
                20, 20,
                out lblTotalGuests);

            CreateStatCard(
                "Total Rooms",
                "0",
                230, 20,
                out lblTotalRooms);

            CreateStatCard(
                "Total Bookings",
                "0",
                440, 20,
                out lblTotalBookings);

            CreateStatCard(
                "Revenue Received",
                "R0.00",
                650, 20,
                out lblRevenue);

            CreateStatCard(
                "Outstanding Payments",
                "R0.00",
                20, 145,
                out lblOutstanding);

            CreateStatCard(
                "Currently Occupied",
                "0",
                230, 145,
                out lblOccupiedRooms);

            Button btnRefresh = new Button
            {
                Text = "Refresh Reports",
                Location = new Point(650, 180),
                Size = new Size(180, 40),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            btnRefresh.Click += (sender, e) =>
            {
                RefreshReports();
            };

            Controls.Add(btnRefresh);
        }

        private void CreateStatCard(
            string title,
            string value,
            int x,
            int y,
            out Label valueLabel)
        {
            Panel card = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(195, 105),
                BackColor = Color.White
            };

            Label titleLabel = new Label
            {
                Text = title,
                Location = new Point(12, 15),
                Size = new Size(175, 25),
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray
            };

            valueLabel = new Label
            {
                Text = value,
                Location = new Point(12, 48),
                Size = new Size(175, 35),
                Font = new Font("Segoe UI", 17, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59)
            };

            card.Controls.Add(titleLabel);
            card.Controls.Add(valueLabel);

            Controls.Add(card);
        }

        private void CreateMonthlyRevenueTable()
        {
            Label heading = new Label
            {
                Text = "Monthly Revenue Report",
                Location = new Point(20, 285),
                AutoSize = true,
                Font = new Font("Segoe UI", 14, FontStyle.Bold)
            };

            Controls.Add(heading);

            dgvMonthlyRevenue = new DataGridView
            {
                Location = new Point(20, 325),
                Size = new Size(850, 185),
                BackgroundColor = Color.White,
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false
            };

            Controls.Add(dgvMonthlyRevenue);
        }


        private void RefreshReports()
        {
            try
            {
                ReportSummary summary =
                    reportRepository.GetReportSummary();

                // Guest statistics
                lblTotalGuests.Text =
                    summary.TotalGuests.ToString();

                // Room statistics
                lblTotalRooms.Text =
                    summary.TotalRooms.ToString();

                // Booking statistics
                lblTotalBookings.Text =
                    summary.TotalBookings.ToString();

                // Revenue received
                lblRevenue.Text =
                    "R" + summary.RevenueReceived.ToString("N2");

                // Outstanding payments
                lblOutstanding.Text =
                    "R" + summary.OutstandingPayments.ToString("N2");

                // Currently occupied rooms
                lblOccupiedRooms.Text =
                    summary.OccupiedRooms.ToString();

                // Monthly revenue
                LoadMonthlyRevenue();
            }
            catch (Exception ex)
            {
                lblRevenue.Text = "Error";
                lblRevenue.ForeColor = Color.Red;

                lblOutstanding.Text =
                    "Could not load reports.";

                lblOutstanding.ForeColor = Color.Red;

                lblOutstanding.AutoSize = false;
                lblOutstanding.Text =
                    "Report error: " + ex.Message;
            }
        }

        private void LoadMonthlyRevenue()
        {
            try
            {
                List<object> monthlyData = new List<object>();

                List<MonthlyRevenue> revenueRecords =
                    reportRepository.GetMonthlyRevenue();

                foreach (MonthlyRevenue record in revenueRecords)
                {
                    monthlyData.Add(new
                    {
                        Month = record.Month.ToString("MMMM yyyy"),
                        Revenue = "R" + record.Revenue.ToString("N2")
                    });
                }

                dgvMonthlyRevenue.DataSource = null;
                dgvMonthlyRevenue.DataSource = monthlyData;
            }
            catch (Exception ex)
            {
                dgvMonthlyRevenue.DataSource = null;

                lblOutstanding.Text =
                    "Monthly report error: " + ex.Message;

                lblOutstanding.ForeColor = Color.Red;
            }
        }
    }
}