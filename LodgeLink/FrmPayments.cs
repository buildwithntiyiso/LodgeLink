using System;
using System.Drawing;
using System.Linq;
using System.ComponentModel;
using System.Windows.Forms;

namespace LodgeLink
{
    public class FrmPayments : Form
    {
        private ComboBox cmbBooking;
        private ComboBox cmbPaymentMethod;
        private TextBox txtReference;
        private NumericUpDown nudAmount;

        private Label lblBookingBalance;
        private Label lblFeedback;

        private DataGridView dgvPayments;
        private readonly PaymentRepository paymentRepository = new PaymentRepository();

        private BindingList<Payment> payments =
            new BindingList<Payment>();

        public FrmPayments()
        {
            InitializePaymentForm();
        }

        private void InitializePaymentForm()
        {
            Text = "Payment Management";
            Size = new Size(900, 550);
            BackColor = Color.FromArgb(245, 247, 250);

            CreatePaymentForm();
            CreatePaymentTable();

            LoadBookings();
            RefreshPaymentGrid();
        }

        private void CreatePaymentForm()
        {
            Panel panel = new Panel
            {
                Location = new Point(20, 20),
                Size = new Size(850, 190),
                BackColor = Color.White
            };

            Label heading = new Label
            {
                Text = "Record Payment",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, 15),
                AutoSize = true
            };

            panel.Controls.Add(heading);

            AddLabel(panel, "Booking", 20, 60);

            cmbBooking = new ComboBox
            {
                Location = new Point(20, 85),
                Size = new Size(250, 30),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cmbBooking.SelectedIndexChanged += BookingChanged;
            panel.Controls.Add(cmbBooking);

            AddLabel(panel, "Payment Method", 300, 60);

            cmbPaymentMethod = new ComboBox
            {
                Location = new Point(300, 85),
                Size = new Size(180, 30),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cmbPaymentMethod.Items.AddRange(new string[]
            {
                "Cash",
                "Card",
                "EFT"
            });

            cmbPaymentMethod.SelectedIndex = 0;
            panel.Controls.Add(cmbPaymentMethod);

            AddLabel(panel, "Amount (R)", 510, 60);

            nudAmount = new NumericUpDown
            {
                Location = new Point(510, 85),
                Size = new Size(140, 30),
                DecimalPlaces = 2,
                Maximum = 1000000,
                Minimum = 0,
                ThousandsSeparator = true
            };

            panel.Controls.Add(nudAmount);

            AddLabel(panel, "Reference Number", 20, 125);

            txtReference = new TextBox
            {
                Location = new Point(150, 122),
                Size = new Size(200, 28)
            };

            panel.Controls.Add(txtReference);

            lblBookingBalance = new Label
            {
                Text = "Outstanding balance: R0.00",
                Location = new Point(370, 127),
                Size = new Size(280, 25),
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            panel.Controls.Add(lblBookingBalance);

            Button btnRecord = new Button
            {
                Text = "Record Payment",
                Location = new Point(680, 85),
                Size = new Size(145, 35),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnRecord.Click += BtnRecord_Click;
            panel.Controls.Add(btnRecord);

            lblFeedback = new Label
            {
                Location = new Point(370, 155),
                Size = new Size(450, 25),
                Font = new Font("Segoe UI", 9)
            };

            panel.Controls.Add(lblFeedback);

            Controls.Add(panel);
        }

        private void CreatePaymentTable()
        {
            Label heading = new Label
            {
                Text = "Payment History",
                Location = new Point(20, 230),
                AutoSize = true,
                Font = new Font("Segoe UI", 14, FontStyle.Bold)
            };

            Controls.Add(heading);

            dgvPayments = new DataGridView
            {
                Location = new Point(20, 270),
                Size = new Size(850, 240),
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White
            };

            Controls.Add(dgvPayments);
        }

        private void LoadBookings()
        {
            try
            {
                cmbBooking.DataSource = null;

                var bookings = paymentRepository.GetConfirmedBookings();

                cmbBooking.DisplayMember = "BookingId";
                cmbBooking.ValueMember = "BookingId";
                cmbBooking.DataSource = bookings;

                if (bookings.Count == 0)
                {
                    lblBookingBalance.Text =
                        "No confirmed bookings available.";
                }
            }
            catch (Exception ex)
            {
                ShowFeedback(
                    "Could not load bookings: " + ex.Message,
                    false);
            }
        }

        private void BookingChanged(object sender, EventArgs e)
        {
            CalculateOutstandingBalance();
        }

        
        
        private decimal GetOutstandingBalance(int bookingId)
        {
            return paymentRepository.GetOutstandingBalance(bookingId);
        }

        private void CalculateOutstandingBalance()
        {
            if (cmbBooking.SelectedItem is Booking)
            {
                Booking booking = (Booking)cmbBooking.SelectedItem;

                try
                {
                    decimal balance =
                        paymentRepository.GetOutstandingBalance(
                            booking.BookingId);

                    lblBookingBalance.Text =
                        "Outstanding balance: R" +
                        balance.ToString("N2");
                }
                catch (Exception ex)
                {
                    ShowFeedback(
                        "Could not calculate balance: " + ex.Message,
                        false);
                }
            }
        }

        private void BtnRecord_Click(object sender, EventArgs e)
        {
            if (!(cmbBooking.SelectedItem is Booking))
            {
                ShowFeedback("Please select a booking.", false);
                return;
            }

            Booking booking = (Booking)cmbBooking.SelectedItem;

            if (nudAmount.Value <= 0)
            {
                ShowFeedback(
                    "Payment amount must be greater than zero.",
                    false);
                return;
            }

            if (cmbPaymentMethod.SelectedItem == null)
            {
                ShowFeedback(
                    "Please select a payment method.",
                    false);
                return;
            }

            try
            {
                Payment payment = new Payment
                {
                    BookingId = booking.BookingId,
                    Amount = nudAmount.Value,
                    PaymentMethod =
                        cmbPaymentMethod.SelectedItem.ToString(),
                    ReferenceNumber = txtReference.Text.Trim(),
                    Status = "Completed"
                };

                int paymentId =
                    paymentRepository.AddPayment(payment);

                RefreshPaymentGrid();
                CalculateOutstandingBalance();

                nudAmount.Value = 0;
                txtReference.Clear();

                ShowFeedback(
                    "Payment #" + paymentId +
                    " recorded successfully!",
                    true);
            }
            catch (InvalidOperationException ex)
            {
                ShowFeedback(ex.Message, false);
            }
            catch (Exception ex)
            {
                ShowFeedback(
                    "Could not record payment: " + ex.Message,
                    false);
            }
        }

        private void RefreshPaymentGrid()
        {
            try
            {
                payments = new BindingList<Payment>(
                    paymentRepository.GetAllPayments());

                dgvPayments.DataSource = null;
                dgvPayments.DataSource = payments;
            }
            catch (Exception ex)
            {
                ShowFeedback(
                    "Could not load payment history: " + ex.Message,
                    false);
            }
        }
        private void ShowFeedback(string message, bool success)
        {
            lblFeedback.Text = message;

            lblFeedback.ForeColor = success
                ? Color.FromArgb(22, 128, 61)
                : Color.FromArgb(220, 38, 38);
        }

        private void AddLabel(
            Panel panel,
            string text,
            int x,
            int y)
        {
            Label label = new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 9)
            };

            panel.Controls.Add(label);
        }
    }
}