
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Globalization;

namespace LodgeLink
{
    public class FrmDashboard : Form
    {
        // Application colours
        private readonly Color sidebarColor =
            Color.FromArgb(30, 41, 59);

        private readonly Color backgroundColor =
            Color.FromArgb(245, 247, 250);

        private readonly Color accentColor =
            Color.FromArgb(37, 99, 235);

        private readonly Color secondaryTextColor =
            Color.FromArgb(100, 116, 139);

        // Dashboard panels
        private Panel pnlSidebar;
        private Panel pnlMain;
        private Panel pnlDashboardContent;
        private Panel pnlModuleHost;

        // Dashboard headings
        private Label lblPageTitle;
        private Label lblPageSubtitle;
        private Label lblDate;

        // Dashboard statistics
        private Label lblGuestCount;
        private Label lblRoomCount;
        private Label lblBookingCount;
        private Label lblRevenue;

        // Recent bookings table
        private DataGridView dgvRecentBookings;

        // Database repository
        private readonly ReportRepository reportRepository =
            new ReportRepository();

        public FrmDashboard()
        {
            InitializeDashboard();

            TestDatabaseConnection();

            SelectSection("Dashboard");
        }

        // Initialise dashboard
        private void InitializeDashboard()
        {
            Text = "LodgeLink | Dashboard";
            Size = new Size(1200, 750);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = backgroundColor;
            MinimumSize = new Size(1000, 650);
            Font = new Font("Segoe UI", 9);

            CreateMainContent();
            CreateSidebar();
        }

        // Create sidebar
        private void CreateSidebar()
        {
            pnlSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 230,
                BackColor = sidebarColor
            };

            Label logo = new Label
            {
                Text = "LodgeLink",
                ForeColor = Color.White,
                Font = new Font(
                    "Segoe UI", 22, FontStyle.Bold),
                Location = new Point(25, 30),
                AutoSize = true
            };

            Label logoSubtitle = new Label
            {
                Text = "GUESTHOUSE MANAGEMENT",
                ForeColor = Color.FromArgb(148, 163, 184),
                Font = new Font(
                    "Segoe UI", 8, FontStyle.Bold),
                Location = new Point(27, 72),
                AutoSize = true
            };

            pnlSidebar.Controls.Add(logo);
            pnlSidebar.Controls.Add(logoSubtitle);

            CreateNavigationButton("Dashboard", 130);
            CreateNavigationButton("Guests", 185);
            CreateNavigationButton("Rooms", 240);
            CreateNavigationButton("Bookings", 295);
            CreateNavigationButton("Payments", 350);
            CreateNavigationButton("Reports", 405);

            Controls.Add(pnlSidebar);
        }

        // Create navigation buttons
        private void CreateNavigationButton(
            string section, int y)
        {
            Button btn = new Button
            {
                Text = section,
                Tag = section,
                Size = new Size(190, 43),
                Location = new Point(20, y),
                Font = new Font(
                    "Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(51, 65, 85),
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0),
                Cursor = Cursors.Hand
            };

            btn.FlatAppearance.BorderSize = 0;

            btn.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(71, 85, 105);

            btn.Click += (sender, e) =>
            {
                SelectSection(section);
            };

            pnlSidebar.Controls.Add(btn);
        }

        // Create main dashboard content
        private void CreateMainContent()
        {
            pnlMain = new Panel
            {
                Name = "pnlMain",
                Dock = DockStyle.Fill,
                BackColor = backgroundColor
            };

            // Page title
            lblPageTitle = new Label
            {
                Text = "Dashboard",
                Font = new Font(
                    "Segoe UI", 24, FontStyle.Bold),
                ForeColor = sidebarColor,
                Location = new Point(30, 30),
                AutoSize = true
            };

            // Page subtitle
            lblPageSubtitle = new Label
            {
                Text = "Welcome to LodgeLink Management System",
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.Gray,
                Location = new Point(33, 80),
                AutoSize = true
            };

            // Current date
            lblDate = new Label
            {
                Text = DateTime.Now.ToString(
                    "dddd, dd MMMM yyyy"),
                Font = new Font(
                    "Segoe UI", 10, FontStyle.Bold),
                ForeColor = secondaryTextColor,
                AutoSize = true,
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Right,
                Location = new Point(750, 42)
            };

            pnlMain.Controls.Add(lblPageTitle);
            pnlMain.Controls.Add(lblPageSubtitle);
            pnlMain.Controls.Add(lblDate);

            // Dashboard statistics area
            pnlDashboardContent = new Panel
            {
                Location = new Point(20, 130),
                Size = new Size(900, 450),
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Bottom |
                         AnchorStyles.Left |
                         AnchorStyles.Right,
                BackColor = backgroundColor
            };

            pnlMain.Controls.Add(pnlDashboardContent);

            // Module hosting area
            pnlModuleHost = new Panel
            {
                Location = new Point(20, 130),
                Size = new Size(900, 550),
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Bottom |
                         AnchorStyles.Left |
                         AnchorStyles.Right,
                BackColor = backgroundColor,
                Visible = false
            };

            pnlMain.Controls.Add(pnlModuleHost);

            Controls.Add(pnlMain);

            // Statistics cards
            lblGuestCount = CreateStatCard(
                "TOTAL GUESTS",
                "0",
                "Registered guests",
                10, 20);

            lblRoomCount = CreateStatCard(
                "TOTAL ROOMS",
                "0",
                "Rooms registered",
                230, 20);

            lblBookingCount = CreateStatCard(
                "TOTAL BOOKINGS",
                "0",
                "All reservations",
                450, 20);

            lblRevenue = CreateStatCard(
                "TOTAL REVENUE",
                "R0.00",
                "Recorded payments",
                670, 20);

            // Recent bookings section
            CreateRecentBookingsTable();
        }

        // Create recent bookings section
        private void CreateRecentBookingsTable()
        {
            Label heading = new Label
            {
                Text = "Recent Bookings",
                Font = new Font(
                    "Segoe UI", 15, FontStyle.Bold),
                ForeColor = sidebarColor,
                Location = new Point(10, 180),
                AutoSize = true
            };

            Label description = new Label
            {
                Text = "The latest five reservations",
                Font = new Font("Segoe UI", 9),
                ForeColor = secondaryTextColor,
                Location = new Point(12, 207),
                AutoSize = true
            };

            pnlDashboardContent.Controls.Add(heading);
            pnlDashboardContent.Controls.Add(description);

            dgvRecentBookings = new DataGridView
            {
                Location = new Point(10, 235),
                Size = new Size(860, 200),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,

                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,

                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,

                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,

                MultiSelect = false,
                RowHeadersVisible = false,
                AutoGenerateColumns = false,

                Font = new Font("Segoe UI", 9),
                ColumnHeadersHeight = 40,
                RowTemplate = { Height = 32 },

                GridColor = Color.FromArgb(226, 232, 240),
                CellBorderStyle =
                    DataGridViewCellBorderStyle.SingleHorizontal,

                EnableHeadersVisualStyles = false
            };

            // Header styling
            dgvRecentBookings.ColumnHeadersDefaultCellStyle.BackColor =
                accentColor;

            dgvRecentBookings.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvRecentBookings.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            dgvRecentBookings.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            // Cell styling
            dgvRecentBookings.DefaultCellStyle.BackColor =
                Color.White;

            dgvRecentBookings.DefaultCellStyle.ForeColor =
                sidebarColor;

            dgvRecentBookings.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(219, 234, 254);

            dgvRecentBookings.DefaultCellStyle.SelectionForeColor =
                sidebarColor;

            dgvRecentBookings.DefaultCellStyle.Padding =
                new Padding(8, 0, 4, 0);

            dgvRecentBookings.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(248, 250, 252);

            // Booking ID
            dgvRecentBookings.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "BookingId",
                    HeaderText = "Booking ID",
                    DataPropertyName = "BookingId",
                    FillWeight = 75
                });

            // Guest name
            dgvRecentBookings.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "GuestName",
                    HeaderText = "Guest",
                    DataPropertyName = "GuestName",
                    FillWeight = 120
                });

            // Room number
            dgvRecentBookings.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "RoomNumber",
                    HeaderText = "Room",
                    DataPropertyName = "RoomNumber",
                    FillWeight = 65
                });

            // Check-in date
            dgvRecentBookings.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "CheckInDate",
                    HeaderText = "Check-in",
                    DataPropertyName = "CheckInDate",
                    FillWeight = 85,
                    DefaultCellStyle =
                    {
                        Format = "dd MMM yyyy"
                    }
                });

            // Check-out date
            dgvRecentBookings.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "CheckOutDate",
                    HeaderText = "Check-out",
                    DataPropertyName = "CheckOutDate",
                    FillWeight = 85,
                    DefaultCellStyle =
                    {
                        Format = "dd MMM yyyy"
                    }
                });

            // Booking status
            dgvRecentBookings.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "Status",
                    HeaderText = "Status",
                    DataPropertyName = "Status",
                    FillWeight = 75
                });

            // Apply status styling
            dgvRecentBookings.CellFormatting +=
                DgvRecentBookings_CellFormatting;

            pnlDashboardContent.Controls.Add(
                dgvRecentBookings);
        }

        // Style booking status cells
        private void DgvRecentBookings_CellFormatting(
            object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 ||
                dgvRecentBookings.Columns[e.ColumnIndex].Name != "Status")
            {
                return;
            }

            if (e.Value == null)
                return;

            string status = e.Value.ToString();

            if (status.Equals(
                "Confirmed",
                StringComparison.OrdinalIgnoreCase))
            {
                e.CellStyle.ForeColor =
                    Color.FromArgb(22, 101, 52);

                e.CellStyle.BackColor =
                    Color.FromArgb(220, 252, 231);
            }
            else if (status.Equals(
                "Cancelled",
                StringComparison.OrdinalIgnoreCase))
            {
                e.CellStyle.ForeColor =
                    Color.FromArgb(185, 28, 28);

                e.CellStyle.BackColor =
                    Color.FromArgb(254, 226, 226);
            }
            else if (status.Equals(
                "Completed",
                StringComparison.OrdinalIgnoreCase))
            {
                e.CellStyle.ForeColor =
                    Color.FromArgb(29, 78, 216);

                e.CellStyle.BackColor =
                    Color.FromArgb(219, 234, 254);
            }

            e.CellStyle.SelectionForeColor =
                e.CellStyle.ForeColor;

            e.CellStyle.SelectionBackColor =
                e.CellStyle.BackColor;
        }

        // Switch between application sections
        private void SelectSection(string section)
        {
            // Highlight selected navigation button
            foreach (Control control in pnlSidebar.Controls)
            {
                if (control is Button btn)
                {
                    btn.BackColor =
                        btn.Tag.ToString() == section
                        ? accentColor
                        : Color.FromArgb(51, 65, 85);
                }
            }

            lblPageTitle.Text = section;

            // Clear previous module
            foreach (Control control in pnlModuleHost.Controls)
            {
                control.Dispose();
            }

            pnlModuleHost.Controls.Clear();

            // Show selected section
            pnlDashboardContent.Visible =
                section == "Dashboard";

            pnlModuleHost.Visible =
                section != "Dashboard";

            switch (section)
            {
                case "Dashboard":

                    lblPageSubtitle.Text =
                        "Welcome to LodgeLink Management System";

                    lblPageSubtitle.ForeColor = secondaryTextColor;

                    RefreshDashboardStats();

                    LoadRecentBookings();

                    break;

                case "Guests":

                    lblPageSubtitle.Text =
                        "Manage guest information and records";

                    lblPageSubtitle.ForeColor = secondaryTextColor;

                    EmbedModule(new FrmGuests());

                    break;

                case "Rooms":

                    lblPageSubtitle.Text =
                        "Manage rooms and room availability";

                    lblPageSubtitle.ForeColor = secondaryTextColor;

                    EmbedModule(new FrmRooms());

                    break;

                case "Bookings":

                    lblPageSubtitle.Text =
                        "Manage guest reservations";

                    lblPageSubtitle.ForeColor = secondaryTextColor;

                    EmbedModule(new FrmBookings());

                    break;

                case "Payments":

                    lblPageSubtitle.Text =
                        "Manage guest payments and transactions";

                    lblPageSubtitle.ForeColor = secondaryTextColor;

                    EmbedModule(new FrmPayments());

                    break;

                case "Reports":

                    lblPageSubtitle.Text =
                        "View guesthouse performance and financial reports";

                    lblPageSubtitle.ForeColor = secondaryTextColor;

                    EmbedModule(new FrmReports());

                    break;
            }
        }

        // Embed modules inside the dashboard
        private void EmbedModule(Form module)
        {
            module.TopLevel = false;
            module.FormBorderStyle = FormBorderStyle.None;
            module.Dock = DockStyle.Fill;

            pnlModuleHost.Controls.Add(module);

            module.Show();
        }

        // Test SQL Server connection
        private void TestDatabaseConnection()
        {
            bool connected =
                DatabaseHelper.TestConnection(
                    out string message);

            lblPageSubtitle.Text = message;

            lblPageSubtitle.ForeColor = connected
                ? Color.FromArgb(22, 128, 61)
                : Color.FromArgb(220, 38, 38);
        }

        // Load live dashboard statistics
        private void RefreshDashboardStats()
        {
            try
            {
                ReportSummary summary =
                    reportRepository.GetReportSummary();

                lblGuestCount.Text =
                    summary.TotalGuests.ToString();

                lblRoomCount.Text =
                    summary.TotalRooms.ToString();

                lblBookingCount.Text =
                    summary.TotalBookings.ToString();

                lblRevenue.Text =
                    summary.RevenueReceived.ToString(
                        "C2",
                        CultureInfo.GetCultureInfo("en-ZA"));
            }
            catch (Exception ex)
            {
                lblPageSubtitle.Text =
                    "Could not load dashboard statistics: " +
                    ex.Message;

                lblPageSubtitle.ForeColor =
                    Color.FromArgb(220, 38, 38);
            }
        }

        // Load five most recent bookings
        private void LoadRecentBookings()
        {
            try
            {
                List<RecentBooking> recentBookings =
                    reportRepository.GetRecentBookings();

                dgvRecentBookings.DataSource = null;

                dgvRecentBookings.DataSource =
                    recentBookings;
            }
            catch (Exception ex)
            {
                lblPageSubtitle.Text =
                    "Could not load recent bookings: " +
                    ex.Message;

                lblPageSubtitle.ForeColor =
                    Color.FromArgb(220, 38, 38);
            }
        }

        // Create professional dashboard statistic cards
        private Label CreateStatCard(
            string title,
            string value,
            string description,
            int x,
            int y)
        {
            Panel card = new Panel
            {
                Size = new Size(200, 130),
                Location = new Point(x, y),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Blue accent strip
            Panel accentStrip = new Panel
            {
                Size = new Size(5, 128),
                Location = new Point(0, 0),
                BackColor = accentColor
            };

            Label lblTitle = new Label
            {
                Text = title,
                Font = new Font(
                    "Segoe UI", 9, FontStyle.Bold),
                ForeColor = secondaryTextColor,
                Location = new Point(18, 15),
                AutoSize = true
            };

            Label lblValue = new Label
            {
                Text = value,
                Font = new Font(
                    "Segoe UI", 23, FontStyle.Bold),
                ForeColor = sidebarColor,
                Location = new Point(18, 43),
                AutoSize = true
            };

            Label lblDescription = new Label
            {
                Text = description,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(18, 95),
                AutoSize = true
            };

            card.Controls.Add(accentStrip);
            card.Controls.Add(lblTitle);
            card.Controls.Add(lblValue);
            card.Controls.Add(lblDescription);

            pnlDashboardContent.Controls.Add(card);

            return lblValue;
        }
    }
}
