
using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace LodgeLink
{
    public class FrmRooms : Form
    {
        private TextBox txtRoomNumber;
        private ComboBox cmbRoomType;
        private NumericUpDown nudCapacity;
        private NumericUpDown nudPrice;
        private ComboBox cmbStatus;
        private TextBox txtSearch;

        private Label lblRoomFeedback;
        private Label lblRoomCount;

        private DataGridView dgvRooms;

        private BindingList<Room> rooms =
            new BindingList<Room>();

        private readonly RoomRepository roomRepository =
            new RoomRepository();

        public FrmRooms()
        {
            InitializeRoomForm();
        }

        private void InitializeRoomForm()
        {
            Text = "LodgeLink | Room Management";
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 9);

            MinimumSize = new Size(850, 500);

            CreateRoomForm();
            CreateRoomTable();

            LoadRooms();
        }

        // Load rooms from SQL Server.
        private bool LoadRooms(
            string errorPrefix = "Could not load rooms: ")
        {
            try
            {
                rooms = new BindingList<Room>(
                    roomRepository.GetAllRooms());

                RefreshRoomGrid();

                return true;
            }
            catch (Exception ex)
            {
                ShowRoomFeedback(
                    errorPrefix + ex.Message,
                    false);

                return false;
            }
        }

        private void CreateRoomForm()
        {
            Label heading = new Label
            {
                Text = "Room Management",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Location = new Point(24, 15),
                AutoSize = true
            };

            Controls.Add(heading);

            Label subtitle = new Label
            {
                Text = "Register and manage accommodation rooms",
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

            // Room number.
            AddLabel(formPanel, "Room Number", 18, 15);

            txtRoomNumber = AddTextBox(
                formPanel,
                18,
                39,
                245);

            // Room type.
            AddLabel(formPanel, "Room Type", 290, 15);

            cmbRoomType = new ComboBox
            {
                Location = new Point(290, 39),
                Size = new Size(245, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9)
            };

            cmbRoomType.Items.AddRange(new string[]
            {
                "Standard",
                "Deluxe",
                "Suite",
                "Family Room"
            });

            cmbRoomType.SelectedIndex = 0;

            formPanel.Controls.Add(cmbRoomType);

            // Capacity.
            AddLabel(formPanel, "Capacity", 562, 15);

            nudCapacity = new NumericUpDown
            {
                Location = new Point(562, 39),
                Size = new Size(245, 28),
                Minimum = 1,
                Maximum = 10,
                Value = 2,
                Font = new Font("Segoe UI", 9)
            };

            formPanel.Controls.Add(nudCapacity);

            // Price per night.
            AddLabel(formPanel, "Price Per Night (R)", 18, 88);

            nudPrice = new NumericUpDown
            {
                Location = new Point(18, 112),
                Size = new Size(245, 28),
                Minimum = 1,
                Maximum = 100000,
                DecimalPlaces = 2,
                Increment = 50,
                Value = 850,
                ThousandsSeparator = true,
                Font = new Font("Segoe UI", 9)
            };

            formPanel.Controls.Add(nudPrice);

            // Room status.
            AddLabel(formPanel, "Room Status", 290, 88);

            cmbStatus = new ComboBox
            {
                Location = new Point(290, 112),
                Size = new Size(245, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9)
            };

            cmbStatus.Items.AddRange(new string[]
            {
                "Available",
                "Occupied",
                "Maintenance"
            });

            cmbStatus.SelectedIndex = 0;

            formPanel.Controls.Add(cmbStatus);

            // Add room button.
            Button btnAddRoom = new Button
            {
                Text = "Register Room",
                Location = new Point(562, 108),
                Size = new Size(160, 35),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btnAddRoom.FlatAppearance.BorderSize = 0;
            btnAddRoom.Click += BtnAddRoom_Click;

            formPanel.Controls.Add(btnAddRoom);

            // Inline feedback.
            lblRoomFeedback = new Label
            {
                Text = "",
                Location = new Point(24, 260),
                Size = new Size(852, 25),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                AutoSize = false
            };

            Controls.Add(lblRoomFeedback);

            // Clear feedback when inputs change.
            txtRoomNumber.TextChanged += ClearRoomFeedback;
            cmbRoomType.SelectedIndexChanged += ClearRoomFeedback;
            cmbStatus.SelectedIndexChanged += ClearRoomFeedback;
            nudCapacity.ValueChanged += ClearRoomFeedback;
            nudPrice.ValueChanged += ClearRoomFeedback;
        }

        private void CreateRoomTable()
        {
            Label tableHeading = new Label
            {
                Text = "Registered Rooms",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Location = new Point(24, 290),
                AutoSize = true
            };

            Controls.Add(tableHeading);

            lblRoomCount = new Label
            {
                Text = "0 rooms displayed",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(27, 317),
                AutoSize = true
            };

            Controls.Add(lblRoomCount);

            txtSearch = new TextBox
            {
                Location = new Point(620, 292),
                Size = new Size(256, 28),
                Font = new Font("Segoe UI", 9),
                BorderStyle = BorderStyle.FixedSingle,
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Right
            };

            txtSearch.TextChanged += TxtSearch_TextChanged;

            Controls.Add(txtSearch);

            dgvRooms = new DataGridView
            {
                Location = new Point(24, 342),
                Size = new Size(852, 185),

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

            // Table header styling.
            dgvRooms.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(30, 41, 59);

            dgvRooms.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvRooms.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            dgvRooms.ColumnHeadersDefaultCellStyle.Padding =
                new Padding(5);

            dgvRooms.ColumnHeadersHeight = 38;

            // Table row styling.
            dgvRooms.DefaultCellStyle.Font =
                new Font("Segoe UI", 9);

            dgvRooms.DefaultCellStyle.ForeColor =
                Color.FromArgb(51, 65, 85);

            dgvRooms.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(219, 234, 254);

            dgvRooms.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(30, 41, 59);

            dgvRooms.DefaultCellStyle.Padding =
                new Padding(5);

            dgvRooms.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(248, 250, 252);

            dgvRooms.RowTemplate.Height = 32;

            dgvRooms.DataBindingComplete +=
                DgvRooms_DataBindingComplete;

            dgvRooms.CellFormatting +=
                DgvRooms_CellFormatting;

            Controls.Add(dgvRooms);

            RefreshRoomGrid();
        }

        // Format table column headings.
        private void DgvRooms_DataBindingComplete(
            object sender,
            DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvRooms.Columns.Contains("RoomId"))
            {
                dgvRooms.Columns["RoomId"].HeaderText =
                    "Room ID";
            }

            if (dgvRooms.Columns.Contains("RoomNumber"))
            {
                dgvRooms.Columns["RoomNumber"].HeaderText =
                    "Room Number";
            }

            if (dgvRooms.Columns.Contains("RoomType"))
            {
                dgvRooms.Columns["RoomType"].HeaderText =
                    "Room Type";
            }

            if (dgvRooms.Columns.Contains("Capacity"))
            {
                dgvRooms.Columns["Capacity"].HeaderText =
                    "Capacity";
            }

            if (dgvRooms.Columns.Contains("PricePerNight"))
            {
                dgvRooms.Columns["PricePerNight"].HeaderText =
                    "Price Per Night (R)";

                dgvRooms.Columns["PricePerNight"]
                    .DefaultCellStyle.Format = "N2";
            }

            if (dgvRooms.Columns.Contains("Status"))
            {
                dgvRooms.Columns["Status"].HeaderText =
                    "Room Status";
            }
        }

        // Colour-code room statuses.
        private void DgvRooms_CellFormatting(
            object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 ||
                dgvRooms.Columns[e.ColumnIndex].Name != "Status")
            {
                return;
            }

            string status = Convert.ToString(e.Value);

            if (string.Equals(
                status,
                "Available",
                StringComparison.OrdinalIgnoreCase))
            {
                e.CellStyle.ForeColor =
                    Color.FromArgb(22, 128, 61);

                e.CellStyle.Font =
                    new Font("Segoe UI", 9, FontStyle.Bold);
            }
            else if (string.Equals(
                status,
                "Occupied",
                StringComparison.OrdinalIgnoreCase))
            {
                e.CellStyle.ForeColor =
                    Color.FromArgb(37, 99, 235);

                e.CellStyle.Font =
                    new Font("Segoe UI", 9, FontStyle.Bold);
            }
            else if (string.Equals(
                status,
                "Maintenance",
                StringComparison.OrdinalIgnoreCase))
            {
                e.CellStyle.ForeColor =
                    Color.FromArgb(217, 119, 6);

                e.CellStyle.Font =
                    new Font("Segoe UI", 9, FontStyle.Bold);
            }
        }

        // Register a new room.
        private void BtnAddRoom_Click(
            object sender,
            EventArgs e)
        {
            string roomNumber = txtRoomNumber.Text.Trim();

            // Validate room number.
            if (string.IsNullOrWhiteSpace(roomNumber))
            {
                ShowRoomFeedback(
                    "Please enter a room number.",
                    false);

                txtRoomNumber.Focus();

                return;
            }

            // Check for duplicate room numbers.
            bool roomExists = rooms.Any(r =>
                string.Equals(
                    r.RoomNumber,
                    roomNumber,
                    StringComparison.OrdinalIgnoreCase));

            if (roomExists)
            {
                ShowRoomFeedback(
                    "This room number already exists.",
                    false);

                txtRoomNumber.Focus();

                return;
            }

            // Create room record.
            Room newRoom = new Room
            {
                RoomNumber = roomNumber,
                RoomType = cmbRoomType.Text,
                Capacity = (int)nudCapacity.Value,
                PricePerNight = nudPrice.Value,
                Status = cmbStatus.Text
            };

            // Save room to SQL Server.
            try
            {
                newRoom.RoomId =
                    roomRepository.AddRoom(newRoom);
            }
            catch (Exception ex)
            {
                ShowRoomFeedback(
                    "Could not register room: " + ex.Message,
                    false);

                return;
            }

            ClearInputs();

            // Refresh the room list.
            if (!LoadRooms(
                "Room was registered, but the list could not refresh: "))
            {
                return;
            }

            ShowRoomFeedback(
                "Room registered successfully!",
                true);
        }

        // Display inline feedback.
        private void ShowRoomFeedback(
            string message,
            bool success)
        {
            lblRoomFeedback.Text = message;

            lblRoomFeedback.ForeColor = success
                ? Color.FromArgb(22, 128, 61)
                : Color.FromArgb(220, 38, 38);
        }

        // Clear feedback when inputs change.
        private void ClearRoomFeedback(
            object sender,
            EventArgs e)
        {
            lblRoomFeedback.Text = "";
        }

        // Search rooms.
        private void TxtSearch_TextChanged(
            object sender,
            EventArgs e)
        {
            RefreshRoomGrid();
        }

        private void RefreshRoomGrid()
        {
            string search = txtSearch?.Text.Trim() ?? "";

            var filteredRooms = rooms.Where(r =>
                (r.RoomNumber ?? "").IndexOf(
                    search,
                    StringComparison.OrdinalIgnoreCase) >= 0 ||

                (r.RoomType ?? "").IndexOf(
                    search,
                    StringComparison.OrdinalIgnoreCase) >= 0 ||

                (r.Status ?? "").IndexOf(
                    search,
                    StringComparison.OrdinalIgnoreCase) >= 0
            ).ToList();

            dgvRooms.DataSource = null;

            dgvRooms.DataSource =
                new BindingList<Room>(filteredRooms);

            lblRoomCount.Text =
                filteredRooms.Count == 1
                    ? "1 room displayed"
                    : filteredRooms.Count + " rooms displayed";
        }

        // Clear registration inputs.
        private void ClearInputs()
        {
            txtRoomNumber.Clear();

            cmbRoomType.SelectedIndex = 0;
            nudCapacity.Value = 2;
            nudPrice.Value = 850;
            cmbStatus.SelectedIndex = 0;

            txtRoomNumber.Focus();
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
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85)
            };

            parent.Controls.Add(label);
        }

        private TextBox AddTextBox(
            Panel parent,
            int x,
            int y,
            int width)
        {
            TextBox textBox = new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(width, 28),
                Font = new Font("Segoe UI", 9),
                BorderStyle = BorderStyle.FixedSingle
            };

            parent.Controls.Add(textBox);

            return textBox;
        }
    }
}
