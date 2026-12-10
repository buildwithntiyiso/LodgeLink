
using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace LodgeLink
{
    public class FrmGuests : Form
    {
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtEmail;
        private TextBox txtPhone;
        private TextBox txtSearch;

        private Label lblGuestFeedback;
        private Label lblGuestCount;

        private DataGridView dgvGuests;

        private BindingList<Guest> guests =
            new BindingList<Guest>();

        private readonly GuestRepository guestRepository =
            new GuestRepository();

        public FrmGuests()
        {
            InitializeGuestForm();
        }

        private void InitializeGuestForm()
        {
            Text = "LodgeLink | Guest Management";
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 9);

            MinimumSize = new Size(850, 500);

            CreateGuestForm();
            CreateGuestTable();

            LoadGuests();
        }

        private void CreateGuestForm()
        {
            Label heading = new Label
            {
                Text = "Guest Management",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Location = new Point(24, 15),
                AutoSize = true
            };

            Controls.Add(heading);

            Label subtitle = new Label
            {
                Text = "Register and manage guest information",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(27, 57),
                AutoSize = true
            };

            Controls.Add(subtitle);

            Panel formPanel = new Panel
            {
                Location = new Point(24, 95),
                Size = new Size(852, 160),
                BackColor = Color.White,
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Left |
                         AnchorStyles.Right
            };

            Controls.Add(formPanel);

            CreateInput(
                formPanel,
                "First Name",
                out txtFirstName,
                18,
                15);

            CreateInput(
                formPanel,
                "Last Name",
                out txtLastName,
                290,
                15);

            CreateInput(
                formPanel,
                "Email Address",
                out txtEmail,
                562,
                15);

            CreateInput(
                formPanel,
                "Phone Number",
                out txtPhone,
                18,
                88);

            Button btnAdd = new Button
            {
                Text = "Register Guest",
                Location = new Point(290, 108),
                Size = new Size(165, 35),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += BtnAdd_Click;

            formPanel.Controls.Add(btnAdd);

            lblGuestFeedback = new Label
            {
                Text = "",
                Location = new Point(475, 105),
                Size = new Size(350, 45),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                AutoSize = false
            };

            formPanel.Controls.Add(lblGuestFeedback);

            txtFirstName.TextChanged += ClearGuestFeedback;
            txtLastName.TextChanged += ClearGuestFeedback;
            txtEmail.TextChanged += ClearGuestFeedback;
            txtPhone.TextChanged += ClearGuestFeedback;
        }

        private void CreateInput(
            Panel parent,
            string labelText,
            out TextBox textBox,
            int x,
            int y)
        {
            Label label = new Label
            {
                Text = labelText,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85)
            };

            textBox = new TextBox
            {
                Location = new Point(x, y + 24),
                Size = new Size(245, 28),
                Font = new Font("Segoe UI", 9),
                BorderStyle = BorderStyle.FixedSingle
            };

            parent.Controls.Add(label);
            parent.Controls.Add(textBox);
        }

        private void CreateGuestTable()
        {
            Label tableHeading = new Label
            {
                Text = "Registered Guests",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Location = new Point(24, 278),
                AutoSize = true
            };

            Controls.Add(tableHeading);

            lblGuestCount = new Label
            {
                Text = "0 guests registered",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(27, 305),
                AutoSize = true
            };

            Controls.Add(lblGuestCount);

            txtSearch = new TextBox
            {
                Location = new Point(620, 280),
                Size = new Size(256, 28),
                Font = new Font("Segoe UI", 9),
                BorderStyle = BorderStyle.FixedSingle,
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Right
            };

            txtSearch.TextChanged += TxtSearch_TextChanged;

            Controls.Add(txtSearch);

            dgvGuests = new DataGridView
            {
                Location = new Point(24, 335),
                Size = new Size(852, 190),

                DataSource = guests,

                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,

                AutoGenerateColumns = true,
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,

                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,

                MultiSelect = false,

                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,

                EnableHeadersVisualStyles = false,

                GridColor = Color.FromArgb(226, 232, 240),

                Anchor = AnchorStyles.Top |
                         AnchorStyles.Bottom |
                         AnchorStyles.Left |
                         AnchorStyles.Right
            };

            dgvGuests.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(30, 41, 59);

            dgvGuests.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvGuests.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            dgvGuests.ColumnHeadersDefaultCellStyle.Padding =
                new Padding(5);

            dgvGuests.ColumnHeadersHeight = 38;

            dgvGuests.DefaultCellStyle.Font =
                new Font("Segoe UI", 9);

            dgvGuests.DefaultCellStyle.ForeColor =
                Color.FromArgb(51, 65, 85);

            dgvGuests.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(219, 234, 254);

            dgvGuests.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(30, 41, 59);

            dgvGuests.DefaultCellStyle.Padding =
                new Padding(5);

            dgvGuests.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(248, 250, 252);

            dgvGuests.RowTemplate.Height = 32;

            dgvGuests.DataBindingComplete +=
                DgvGuests_DataBindingComplete;

            Controls.Add(dgvGuests);
        }

        private void DgvGuests_DataBindingComplete(
            object sender,
            DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvGuests.Columns.Contains("GuestId"))
            {
                dgvGuests.Columns["GuestId"].HeaderText =
                    "Guest ID";
            }

            if (dgvGuests.Columns.Contains("FirstName"))
            {
                dgvGuests.Columns["FirstName"].HeaderText =
                    "First Name";
            }

            if (dgvGuests.Columns.Contains("LastName"))
            {
                dgvGuests.Columns["LastName"].HeaderText =
                    "Last Name";
            }

            if (dgvGuests.Columns.Contains("Email"))
            {
                dgvGuests.Columns["Email"].HeaderText =
                    "Email Address";
            }

            if (dgvGuests.Columns.Contains("PhoneNumber"))
            {
                dgvGuests.Columns["PhoneNumber"].HeaderText =
                    "Phone Number";
            }

            if (dgvGuests.Columns.Contains("DateRegistered"))
            {
                dgvGuests.Columns["DateRegistered"].HeaderText =
                    "Date Registered";

                dgvGuests.Columns["DateRegistered"]
                    .DefaultCellStyle.Format = "dd MMM yyyy";
            }

            if (dgvGuests.Columns.Contains("FullName"))
            {
                dgvGuests.Columns["FullName"].Visible = false;
            }
        }

        // Load guests from SQL Server.
        private bool LoadGuests(
            string errorPrefix = "Could not load guests: ")
        {
            try
            {
                guests = new BindingList<Guest>(
                    guestRepository.GetAllGuests());

                TxtSearch_TextChanged(null, EventArgs.Empty);

                return true;
            }
            catch (Exception ex)
            {
                ShowGuestFeedback(
                    errorPrefix + ex.Message,
                    false);

                return false;
            }
        }

        // Register a new guest.
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();

            // Check required fields.
            if (string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(lastName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(phone))
            {
                ShowGuestFeedback(
                    "Please complete all guest details.",
                    false);

                return;
            }

            // Validate email address.
            try
            {
                var emailAddress =
                    new System.Net.Mail.MailAddress(email);

                if (emailAddress.Address != email)
                {
                    ShowGuestFeedback(
                        "Please enter a valid email address.",
                        false);

                    return;
                }
            }
            catch (FormatException)
            {
                ShowGuestFeedback(
                    "Please enter a valid email address.",
                    false);

                return;
            }

            // Validate phone number.
            string digitsOnly = new string(
                phone.Where(char.IsDigit).ToArray());

            if (digitsOnly.Length < 10 ||
                digitsOnly.Length > 15)
            {
                ShowGuestFeedback(
                    "Enter a valid phone number (10–15 digits).",
                    false);

                return;
            }

            // Check for an existing email address.
            bool emailExists = guests.Any(g =>
                string.Equals(
                    g.Email,
                    email,
                    StringComparison.OrdinalIgnoreCase));

            if (emailExists)
            {
                ShowGuestFeedback(
                    "This email address is already registered.",
                    false);

                return;
            }

            Guest newGuest = new Guest
            {
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                PhoneNumber = phone
            };

            // Save the guest to SQL Server.
            try
            {
                newGuest.GuestId =
                    guestRepository.AddGuest(newGuest);
            }
            catch (Exception ex)
            {
                ShowGuestFeedback(
                    "Could not register guest: " + ex.Message,
                    false);

                return;
            }

            // Clear the form after the database insert succeeds.
            ClearInputs();

            // Refresh the guest list and verify that it succeeds.
            if (!LoadGuests(
                "Guest was registered, but the list could not refresh: "))
            {
                return;
            }

            ShowGuestFeedback(
                "Guest registered successfully!",
                true);
        }

        // Display inline feedback.
        private void ShowGuestFeedback(
            string message,
            bool success)
        {
            lblGuestFeedback.Text = message;

            lblGuestFeedback.ForeColor = success
                ? Color.FromArgb(22, 128, 61)
                : Color.FromArgb(220, 38, 38);
        }

        // Clear feedback when the user edits registration fields.
        private void ClearGuestFeedback(
            object sender,
            EventArgs e)
        {
            lblGuestFeedback.Text = "";
        }

        // Clear registration inputs.
        private void ClearInputs()
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();

            txtFirstName.Focus();
        }

        // Search guests by name, email or phone number.
        private void TxtSearch_TextChanged(
            object sender,
            EventArgs e)
        {
            string search = txtSearch.Text.Trim();

            var filteredGuests = guests.Where(g =>
                (g.FirstName ?? "").IndexOf(
                    search,
                    StringComparison.OrdinalIgnoreCase) >= 0 ||

                (g.LastName ?? "").IndexOf(
                    search,
                    StringComparison.OrdinalIgnoreCase) >= 0 ||

                (g.Email ?? "").IndexOf(
                    search,
                    StringComparison.OrdinalIgnoreCase) >= 0 ||

                (g.PhoneNumber ?? "").IndexOf(
                    search,
                    StringComparison.OrdinalIgnoreCase) >= 0
            ).ToList();

            dgvGuests.DataSource = null;

            dgvGuests.DataSource =
                new BindingList<Guest>(filteredGuests);

            lblGuestCount.Text =
                filteredGuests.Count == 1
                    ? "1 guest displayed"
                    : filteredGuests.Count + " guests displayed";
        }
    }
}
