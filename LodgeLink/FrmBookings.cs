
using System;
using System.Drawing;
using System.Linq;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Forms;

namespace LodgeLink
{
    public class FrmBookings : Form
    {
        private ComboBox cmbGuest;
        private ComboBox cmbRoom;

        private DateTimePicker dtpCheckIn;
        private DateTimePicker dtpCheckOut;

        private NumericUpDown nudGuests;

        private Label lblTotal;
        private Label lblFeedback;

        private DataGridView dgvBookings;

        private readonly GuestRepository guestRepository =
            new GuestRepository();

        private readonly BookingRepository bookingRepository =
            new BookingRepository();

        private BindingList<Booking> bookings =
            new BindingList<Booking>();

        private bool suppressEvents = false;

        public FrmBookings()
        {
            InitializeBookingForm();
        }

        private void InitializeBookingForm()
        {
            Text = "Booking Management";
            Size = new Size(900, 550);
            BackColor = Color.FromArgb(245, 247, 250);

            CreateBookingForm();
            CreateBookingTable();

            LoadGuests();
            RefreshAvailableRooms();
            CalculateTotal();
            RefreshBookingGrid();
        }

        private void CreateBookingForm()
        {
            Label heading = new Label
            {
                Text = "Create New Booking",
                Font = new Font("Segoe UI", 17, FontStyle.Bold),
                Location = new Point(20, 15),
                AutoSize = true
            };

            Controls.Add(heading);

            Panel formPanel = new Panel
            {
                Location = new Point(20, 55),
                Size = new Size(840, 220),
                BackColor = Color.White
            };

            Controls.Add(formPanel);

            AddLabel(formPanel, "Select Guest", 20, 15);

            cmbGuest = new ComboBox
            {
                Location = new Point(20, 40),
                Size = new Size(350, 32),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };

            formPanel.Controls.Add(cmbGuest);

            AddLabel(formPanel, "Select Room", 420, 15);

            cmbRoom = new ComboBox
            {
                Location = new Point(420, 40),
                Size = new Size(350, 32),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };

            formPanel.Controls.Add(cmbRoom);

            AddLabel(formPanel, "Check-in Date", 20, 85);

            dtpCheckIn = new DateTimePicker
            {
                Location = new Point(20, 110),
                Size = new Size(170, 30),
                Format = DateTimePickerFormat.Short,
                MinDate = DateTime.Today,
                Value = DateTime.Today
            };

            formPanel.Controls.Add(dtpCheckIn);

            AddLabel(formPanel, "Check-out Date", 220, 85);

            dtpCheckOut = new DateTimePicker
            {
                Location = new Point(220, 110),
                Size = new Size(170, 30),
                Format = DateTimePickerFormat.Short,
                MinDate = DateTime.Today.AddDays(1),
                Value = DateTime.Today.AddDays(1)
            };

            formPanel.Controls.Add(dtpCheckOut);

            AddLabel(formPanel, "Number of Guests", 420, 85);

            nudGuests = new NumericUpDown
            {
                Location = new Point(420, 110),
                Size = new Size(120, 30),
                Minimum = 1,
                Maximum = 10,
                Value = 1
            };

            formPanel.Controls.Add(nudGuests);

            lblTotal = new Label
            {
                Text = "Estimated Total: R0.00",
                Location = new Point(20, 165),
                Size = new Size(300, 30),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(37, 99, 235)
            };

            formPanel.Controls.Add(lblTotal);

            Button btnCreate = new Button
            {
                Text = "Create Booking",
                Location = new Point(420, 160),
                Size = new Size(160, 40),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btnCreate.FlatAppearance.BorderSize = 0;
            btnCreate.Click += BtnCreate_Click;

            formPanel.Controls.Add(btnCreate);

            lblFeedback = new Label
            {
                Text = "",
                Location = new Point(590, 160),
                Size = new Size(235, 45),
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            formPanel.Controls.Add(lblFeedback);

            cmbRoom.SelectedIndexChanged += (s, e) =>
            {
                CalculateTotal();
            };

            dtpCheckIn.ValueChanged += (s, e) =>
            {
                if (!suppressEvents)
                    DateChanged();
            };

            dtpCheckOut.ValueChanged += (s, e) =>
            {
                if (!suppressEvents)
                    DateChanged();
            };

            nudGuests.ValueChanged += (s, e) =>
            {
                if (!suppressEvents)
                {
                    RefreshAvailableRooms();
                    ClearFeedback();
                }
            };
        }

        private void CreateBookingTable()
        {
            Label tableHeading = new Label
            {
                Text = "Booking Records",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                Location = new Point(20, 295),
                AutoSize = true
            };

            Controls.Add(tableHeading);

            dgvBookings = new DataGridView
            {
                Location = new Point(20, 330),
                Size = new Size(840, 190),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                AutoGenerateColumns = true,
                Font = new Font("Segoe UI", 9),
                AllowUserToResizeRows = false
            };

            dgvBookings.EnableHeadersVisualStyles = false;

            dgvBookings.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(37, 99, 235);

            dgvBookings.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvBookings.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            dgvBookings.ColumnHeadersHeight = 35;

            dgvBookings.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(219, 234, 254);

            dgvBookings.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(30, 41, 59);

            dgvBookings.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(248, 250, 252);

            dgvBookings.CellFormatting +=
                DgvBookings_CellFormatting;

            dgvBookings.DataBindingComplete +=
                DgvBookings_DataBindingComplete;

            Controls.Add(dgvBookings);
        }

        private void LoadGuests()
        {
            try
            {
                cmbGuest.DataSource = null;
                cmbGuest.DisplayMember = "FullName";
                cmbGuest.DataSource = guestRepository.GetAllGuests();
            }
            catch (Exception ex)
            {
                ShowFeedback(
                    "Could not load guests: " + ex.Message,
                    false);
            }
        }

        private bool RefreshAvailableRooms()
        {
            try
            {
                int previousRoomId =
                    cmbRoom.SelectedItem is Room selectedRoom
                        ? selectedRoom.RoomId
                        : -1;

                var availableRooms =
                    bookingRepository.GetAvailableRooms(
                        dtpCheckIn.Value.Date,
                        dtpCheckOut.Value.Date,
                        (int)nudGuests.Value);

                cmbRoom.DataSource = null;
                cmbRoom.DisplayMember = "RoomNumber";
                cmbRoom.DataSource = availableRooms;

                if (previousRoomId != -1)
                {
                    cmbRoom.SelectedItem = availableRooms
                        .FirstOrDefault(r =>
                            r.RoomId == previousRoomId);
                }

                CalculateTotal();

                return true;
            }
            catch (Exception ex)
            {
                // Clear old room data so an outdated selection
                // cannot accidentally be used.
                cmbRoom.DataSource = null;
                lblTotal.Text = "Estimated Total: R0.00";

                ShowFeedback(
                    "Could not load available rooms: " + ex.Message,
                    false);

                return false;
            }
        }

        private void DateChanged()
        {
            suppressEvents = true;

            try
            {
                DateTime minimumCheckout =
                    dtpCheckIn.Value.Date.AddDays(1);

                dtpCheckOut.MinDate = minimumCheckout;

                if (dtpCheckOut.Value.Date <=
                    dtpCheckIn.Value.Date)
                {
                    dtpCheckOut.Value = minimumCheckout;
                }
            }
            finally
            {
                suppressEvents = false;
            }

            RefreshAvailableRooms();
            ClearFeedback();
        }

        private void CalculateTotal()
        {
            if (cmbRoom != null &&
                lblTotal != null &&
                cmbRoom.SelectedItem is Room room)
            {
                int nights =
                    (dtpCheckOut.Value.Date -
                     dtpCheckIn.Value.Date).Days;

                decimal total =
                    room.PricePerNight * nights;

                lblTotal.Text =
                    "Estimated Total: " +
                    total.ToString(
                        "C2",
                        CultureInfo.GetCultureInfo("en-ZA"));
            }
            else if (lblTotal != null)
            {
                lblTotal.Text = "Estimated Total: R0.00";
            }
        }

        private void BtnCreate_Click(object sender, EventArgs e)
        {
            if (!(cmbGuest.SelectedItem is Guest guest))
            {
                ShowFeedback(
                    "Please select a guest.",
                    false);
                return;
            }

            if (!(cmbRoom.SelectedItem is Room room))
            {
                ShowFeedback(
                    "Please select an available room.",
                    false);
                return;
            }

            if (dtpCheckOut.Value.Date <=
                dtpCheckIn.Value.Date)
            {
                ShowFeedback(
                    "Check-out date must be after check-in date.",
                    false);
                return;
            }

            if (nudGuests.Value > room.Capacity)
            {
                ShowFeedback(
                    "The selected room cannot accommodate that number of guests.",
                    false);
                return;
            }

            int nights =
                (dtpCheckOut.Value.Date -
                 dtpCheckIn.Value.Date).Days;

            Booking newBooking = new Booking
            {
                GuestId = guest.GuestId,
                RoomId = room.RoomId,
                CheckInDate = dtpCheckIn.Value.Date,
                CheckOutDate = dtpCheckOut.Value.Date,
                NumberOfGuests = (int)nudGuests.Value,
                TotalAmount = room.PricePerNight * nights,
                Status = "Confirmed",
                PaymentStatus = "Unpaid"
            };

            try
            {
                // Save the booking first.
                newBooking.BookingId =
                    bookingRepository.AddBooking(newBooking);

                // Refresh the booking records.
                bool bookingsRefreshed =
                    RefreshBookingGrid();

                // Reset the form and refresh available rooms.
                bool roomsRefreshed =
                    ResetBookingInputs();

                if (bookingsRefreshed && roomsRefreshed)
                {
                    ShowFeedback(
                        "Booking created successfully! ID: " +
                        newBooking.BookingId,
                        true);
                }
                else
                {
                    ShowFeedback(
                        "Booking saved successfully! ID: " +
                        newBooking.BookingId +
                        ". However, a screen refresh failed. Please refresh the module.",
                        false);
                }
            }
            catch (InvalidOperationException ex)
            {
                ShowFeedback(ex.Message, false);
            }
            catch (Exception ex)
            {
                ShowFeedback(
                    "Could not create booking: " + ex.Message,
                    false);
            }
        }

        private bool ResetBookingInputs()
        {
            suppressEvents = true;

            try
            {
                cmbGuest.SelectedIndex = -1;

                dtpCheckIn.Value = DateTime.Today;

                dtpCheckOut.MinDate =
                    DateTime.Today.AddDays(1);

                dtpCheckOut.Value =
                    DateTime.Today.AddDays(1);

                nudGuests.Value = 1;
            }
            finally
            {
                suppressEvents = false;
            }

            CalculateTotal();

            return RefreshAvailableRooms();
        }

        private bool RefreshBookingGrid()
        {
            try
            {
                bookings = new BindingList<Booking>(
                    bookingRepository.GetAllBookings());

                dgvBookings.DataSource = null;
                dgvBookings.DataSource = bookings;

                FormatBookingGrid();

                return true;
            }
            catch (Exception ex)
            {
                ShowFeedback(
                    "Could not refresh booking records: " +
                    ex.Message,
                    false);

                return false;
            }
        }

        private void FormatBookingGrid()
        {
            // Hide internal database IDs.
            if (dgvBookings.Columns.Contains("GuestId"))
                dgvBookings.Columns["GuestId"].Visible = false;

            if (dgvBookings.Columns.Contains("RoomId"))
                dgvBookings.Columns["RoomId"].Visible = false;

            if (dgvBookings.Columns.Contains("BookingId"))
            {
                dgvBookings.Columns["BookingId"].HeaderText =
                    "Booking ID";
            }

            if (dgvBookings.Columns.Contains("CheckInDate"))
            {
                dgvBookings.Columns["CheckInDate"].HeaderText =
                    "Check-in";

                dgvBookings.Columns["CheckInDate"].DefaultCellStyle
                    .Format = "dd MMM yyyy";
            }

            if (dgvBookings.Columns.Contains("CheckOutDate"))
            {
                dgvBookings.Columns["CheckOutDate"].HeaderText =
                    "Check-out";

                dgvBookings.Columns["CheckOutDate"].DefaultCellStyle
                    .Format = "dd MMM yyyy";
            }

            if (dgvBookings.Columns.Contains("NumberOfGuests"))
            {
                dgvBookings.Columns["NumberOfGuests"].HeaderText =
                    "Guests";
            }

            if (dgvBookings.Columns.Contains("TotalAmount"))
            {
                dgvBookings.Columns["TotalAmount"].HeaderText =
                    "Total";

                dgvBookings.Columns["TotalAmount"].DefaultCellStyle
                    .Format = "C2";

                dgvBookings.Columns["TotalAmount"].DefaultCellStyle
                    .FormatProvider =
                    CultureInfo.GetCultureInfo("en-ZA");
            }

            if (dgvBookings.Columns.Contains("PaymentStatus"))
            {
                dgvBookings.Columns["PaymentStatus"].HeaderText =
                    "Payment Status";
            }

            if (dgvBookings.Columns.Contains("Status"))
            {
                dgvBookings.Columns["Status"].HeaderText =
                    "Booking Status";
            }
        }

        private void DgvBookings_DataBindingComplete(
            object sender,
            DataGridViewBindingCompleteEventArgs e)
        {
            FormatBookingGrid();
        }

        private void DgvBookings_CellFormatting(
            object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            string columnName =
                dgvBookings.Columns[e.ColumnIndex].Name;

            if (columnName == "Status" &&
                e.Value != null)
            {
                string status = e.Value.ToString();

                if (status == "Confirmed")
                {
                    e.CellStyle.ForeColor =
                        Color.FromArgb(22, 128, 61);

                    e.CellStyle.Font =
                        new Font("Segoe UI", 9, FontStyle.Bold);
                }
                else if (status == "Cancelled")
                {
                    e.CellStyle.ForeColor =
                        Color.FromArgb(220, 38, 38);

                    e.CellStyle.Font =
                        new Font("Segoe UI", 9, FontStyle.Bold);
                }
                else if (status == "Completed")
                {
                    e.CellStyle.ForeColor =
                        Color.FromArgb(37, 99, 235);

                    e.CellStyle.Font =
                        new Font("Segoe UI", 9, FontStyle.Bold);
                }
            }

            if (columnName == "PaymentStatus" &&
                e.Value != null)
            {
                string paymentStatus = e.Value.ToString();

                if (paymentStatus == "Paid")
                {
                    e.CellStyle.ForeColor =
                        Color.FromArgb(22, 128, 61);
                }
                else if (paymentStatus == "Unpaid")
                {
                    e.CellStyle.ForeColor =
                        Color.FromArgb(220, 38, 38);
                }
                else if (paymentStatus == "Partially Paid")
                {
                    e.CellStyle.ForeColor =
                        Color.FromArgb(217, 119, 6);
                }

                e.CellStyle.Font =
                    new Font("Segoe UI", 9, FontStyle.Bold);
            }
        }

        private void ShowFeedback(
            string message,
            bool success)
        {
            lblFeedback.Text = message;

            lblFeedback.ForeColor = success
                ? Color.FromArgb(22, 128, 61)
                : Color.FromArgb(220, 38, 38);
        }

        private void ClearFeedback()
        {
            lblFeedback.Text = "";
        }

        private void AddLabel(
            Panel parent,
            string text,
            int x,
            int y)
        {
            Label label = new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Bold)
            };

            parent.Controls.Add(label);
        }
    }
}
