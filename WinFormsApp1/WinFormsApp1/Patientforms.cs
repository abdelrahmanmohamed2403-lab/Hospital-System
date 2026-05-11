using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ConsoleApp1
{
    public class PatientLoginForm : Form
    {
        public PatientLoginForm()
        {
            this.Text = "Patient Portal";
            this.Size = new Size(420, 260);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(30, 20, 55);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Label title = new Label
            {
                Text = "Patient Portal",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(180, 130, 255),
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 60
            };

            FlowLayoutPanel flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                Padding = new Padding(60, 10, 60, 20),
                WrapContents = false
            };

            Button btnLogin = GateBtn("Login", Color.FromArgb(110, 60, 200));
            Button btnSignup = GateBtn("Sign Up", Color.FromArgb(160, 60, 180));

            btnLogin.Click += (s, e) => { new PatientLoginDialog().ShowDialog(); };
            btnSignup.Click += (s, e) => { new PatientSignupForm().ShowDialog(); };

            flow.Controls.AddRange(new Control[] { btnLogin, btnSignup });
            this.Controls.Add(flow);
            this.Controls.Add(title);
        }

        private Button GateBtn(string text, Color color)
        {
            var btn = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = color,
                FlatStyle = FlatStyle.Flat,
                Width = 280,
                Height = 52,
                Margin = new Padding(0, 8, 0, 8),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }
    }
    public class PatientLoginDialog : Form
    {
        private TextBox txtEmail, txtPass;
        private int attempts = 0;

        public PatientLoginDialog()
        {
            this.Text = "Patient Login";
            this.Size = new Size(420, 300);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(30, 20, 55);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 5,
                Padding = new Padding(30, 20, 30, 20)
            };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));

            Label title = new Label
            {
                Text = "Patient Login",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(180, 130, 255),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            panel.Controls.Add(title, 0, 0); panel.SetColumnSpan(title, 2);

            panel.Controls.Add(Lbl("Email:"), 0, 1);
            txtEmail = TB(); panel.Controls.Add(txtEmail, 1, 1);

            panel.Controls.Add(Lbl("Password:"), 0, 2);
            txtPass = TB(true); panel.Controls.Add(txtPass, 1, 2);

            Button btn = Btn("Login", Color.FromArgb(110, 60, 200));
            btn.Click += Btn_Click;
            panel.Controls.Add(btn, 0, 3); panel.SetColumnSpan(btn, 2);

            this.Controls.Add(panel);
        }

        private void Btn_Click(object sender, EventArgs e)
        {
            var patient = Patient.Login(txtEmail.Text, txtPass.Text);
            if (patient != null)
            {
                new PatientMenuForm(patient).ShowDialog();
                this.Close();
            }
            else
            {
                attempts++;
                if (attempts >= 3) { MessageBox.Show("Too many failed attempts!", "Locked", MessageBoxButtons.OK, MessageBoxIcon.Error); this.Close(); }
                else MessageBox.Show($"Invalid credentials. Attempt {attempts} of 3.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private Label Lbl(string t) => new Label { Text = t, Font = new Font("Segoe UI", 10), ForeColor = Color.FromArgb(200, 180, 240), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, Padding = new Padding(0, 0, 8, 0) };
        private TextBox TB(bool pwd = false) => new TextBox { UseSystemPasswordChar = pwd, Font = new Font("Segoe UI", 10), BackColor = Color.FromArgb(50, 35, 90), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Dock = DockStyle.Fill, Margin = new Padding(0, 4, 0, 4) };
        private Button Btn(string t, Color c) { var b = new Button { Text = t, Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.White, BackColor = c, FlatStyle = FlatStyle.Flat, Dock = DockStyle.Fill, Height = 40, Margin = new Padding(0, 10, 0, 0), Cursor = Cursors.Hand }; b.FlatAppearance.BorderSize = 0; return b; }
    }
    public class PatientSignupForm : Form
    {
        private TextBox txtNID, txtName, txtAge, txtPhone, txtEmail, txtPass, txtConfirm, txtHistory;

        public PatientSignupForm()
        {
            this.Text = "Patient Sign Up";
            this.Size = new Size(480, 580);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(30, 20, 55);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.AutoScroll = true;

            var panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 11,
                Padding = new Padding(25, 10, 25, 15)
            };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));

            Label title = new Label
            {
                Text = "New Patient Registration",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(180, 130, 255),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 42
            };
            panel.Controls.Add(title, 0, 0); panel.SetColumnSpan(title, 2);

            var fields = new[] { "National ID (14 digits):", "Full Name:", "Age:", "Phone (11 digits):", "Email:", "Password:", "Confirm Password:", "Medical History:" };
            TextBox[] boxes = new TextBox[fields.Length];
            for (int i = 0; i < fields.Length; i++)
            {
                bool isPwd = fields[i].Contains("Password");
                panel.Controls.Add(Lbl(fields[i]), 0, i + 1);
                boxes[i] = TB(isPwd);
                panel.Controls.Add(boxes[i], 1, i + 1);
            }
            txtNID = boxes[0]; txtName = boxes[1]; txtAge = boxes[2]; txtPhone = boxes[3];
            txtEmail = boxes[4]; txtPass = boxes[5]; txtConfirm = boxes[6]; txtHistory = boxes[7];

            Button btnReg = Btn("Register & Book", Color.FromArgb(110, 60, 200));
            btnReg.Click += BtnReg_Click;
            panel.Controls.Add(btnReg, 0, 9); panel.SetColumnSpan(btnReg, 2);

            this.Controls.Add(panel);
        }

        private void BtnReg_Click(object sender, EventArgs e)
        {
            if (txtNID.Text.Length != 14 || !txtNID.Text.All(char.IsDigit)) { Warn("National ID must be exactly 14 digits!"); return; }
            if (txtPhone.Text.Length != 11 || !txtPhone.Text.All(char.IsDigit)) { Warn("Phone must be exactly 11 digits!"); return; }
            if (!int.TryParse(txtAge.Text, out int age)) { Warn("Age must be a number!"); return; }
            if (txtPass.Text != txtConfirm.Text) { Warn("Passwords do not match!"); return; }
            if (string.IsNullOrWhiteSpace(txtEmail.Text)) { Warn("Email cannot be empty!"); return; }

            try
            {
                var patient = new Patient();
                patient.SignUp(txtNID.Text, txtName.Text, age, txtPhone.Text, txtEmail.Text, txtPass.Text, txtHistory.Text);
                MessageBox.Show($"Welcome, {patient.Name}! Registration successful", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                new PatientMenuForm(patient).ShowDialog();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Warn(string msg) => MessageBox.Show(msg, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        private Label Lbl(string t) => new Label { Text = t, Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(200, 180, 240), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, Padding = new Padding(0, 0, 6, 0) };
        private TextBox TB(bool pwd = false) => new TextBox { UseSystemPasswordChar = pwd, Font = new Font("Segoe UI", 10), BackColor = Color.FromArgb(50, 35, 90), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Dock = DockStyle.Fill, Margin = new Padding(0, 3, 0, 3) };
        private Button Btn(string t, Color c) { var b = new Button { Text = t, Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.White, BackColor = c, FlatStyle = FlatStyle.Flat, Dock = DockStyle.Fill, Height = 42, Margin = new Padding(0, 10, 0, 0), Cursor = Cursors.Hand }; b.FlatAppearance.BorderSize = 0; return b; }
    }
    public class PatientMenuForm : Form
    {
        private Patient _patient;

        public PatientMenuForm(Patient patient)
        {
            _patient = patient;
            this.Text = $"Patient: {patient.Name}";
            this.Size = new Size(420, 300);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(30, 20, 55);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Label title = new Label
            {
                Text = $"Welcome, {patient.Name}!",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(180, 130, 255),
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 55
            };

            FlowLayoutPanel flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                Padding = new Padding(60, 5, 60, 20),
                WrapContents = false
            };

            Button btnBook = MenuBtn("Book Reservation", Color.FromArgb(110, 60, 200));
            Button btnHistory = MenuBtn("View My History", Color.FromArgb(60, 120, 200));

            btnBook.Click += (s, e) => new BookingForm(_patient).ShowDialog();
            btnHistory.Click += (s, e) => new PatientHistoryForm(_patient).ShowDialog();

            flow.Controls.AddRange(new Control[] { btnBook, btnHistory });
            this.Controls.Add(flow);
            this.Controls.Add(title);
        }

        private Button MenuBtn(string text, Color color)
        {
            var btn = new Button { Text = text, Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.White, BackColor = color, FlatStyle = FlatStyle.Flat, Width = 280, Height = 52, Margin = new Padding(0, 8, 0, 8), Cursor = Cursors.Hand };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }
    }

    public class BookingForm : Form
    {
        private Patient _patient;
        private List<Doctor> _doctors;
        private DataGridView grid;

        public BookingForm(Patient patient)
        {
            _patient = patient;
            this.Text = "Book a Reservation";
            this.Size = new Size(800, 560);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(30, 20, 55);

            Label title = new Label
            {
                Text = "Choose Your Doctor",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(180, 130, 255),
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 48
            };

            grid = ViewDoctorsForm.BuildGrid();
            grid.BackgroundColor = Color.FromArgb(35, 25, 65);
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(110, 60, 200);
            grid.DefaultCellStyle.BackColor = Color.FromArgb(40, 28, 75);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(50, 35, 90);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(130, 80, 230);
            grid.Dock = DockStyle.Fill;

            _doctors = Doctor.GetDoctorsFromDB();
            foreach (var d in _doctors)
                grid.Rows.Add(d.Name, d.Specialization, d.Time, d.dr_Phone, d.Price + " EGP");

            Button btnBook = new Button
            {
                Text = "Confirm Booking",
                Dock = DockStyle.Bottom,
                Height = 48,
                BackColor = Color.FromArgb(110, 60, 200),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnBook.FlatAppearance.BorderSize = 0;
            btnBook.Click += BtnBook_Click;

            this.Controls.Add(grid);
            this.Controls.Add(btnBook);
            this.Controls.Add(title);
        }

        private void BtnBook_Click(object sender, EventArgs e)
        {
            if (grid.SelectedRows.Count == 0) { MessageBox.Show("Please select a doctor!"); return; }
            int idx = grid.SelectedRows[0].Index;
            Doctor chosen = _doctors[idx];

            if (_patient.HasBookedToday(chosen.DoctorID))
            { MessageBox.Show("You already booked this doctor today!", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            var confirm = MessageBox.Show(
                $"Book Dr. {chosen.Name}?\nSpecialization: {chosen.Specialization}\nTime: {chosen.Time}\nPrice: {chosen.Price} EGP",
                "Confirm Reservation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                new PaymentForm(_patient, chosen).ShowDialog();
                this.Close();
            }
        }
    }

    public class PaymentForm : Form
    {
        private Patient _patient;
        private Doctor _doctor;
        private RadioButton rbCash, rbInstapay;
        private Panel instapayPanel;
        private TextBox txtInstaacc, txtInstapass, txtBalance;

        public PaymentForm(Patient patient, Doctor doctor)
        {
            _patient = patient;
            _doctor = doctor;
            this.Text = "Payment";
            this.Size = new Size(460, 510);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 235, 255);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Label title = new Label
            {
                Text = $"Payment - {doctor.Price} EGP",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 30, 160),
                BackColor = Color.FromArgb(210, 200, 255),
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 55
            };

            rbCash = new RadioButton
            {
                Text = "Pay at Hospital (Cash)",
                ForeColor = Color.FromArgb(20, 10, 60),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Left = 40,
                Top = 75,
                Width = 360,
                Checked = true
            };

            rbInstapay = new RadioButton
            {
                Text = "Pay via Instapay",
                ForeColor = Color.FromArgb(20, 10, 60),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Left = 40,
                Top = 110,
                Width = 360
            };
            rbInstapay.CheckedChanged += (s, e) => instapayPanel.Visible = rbInstapay.Checked;

            instapayPanel = new Panel
            {
                Left = 30,
                Top = 150,
                Width = 390,
                Height = 220,
                Visible = false,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblAcc = new Label
            {
                Text = "Account Username:",
                ForeColor = Color.FromArgb(60, 30, 140),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Left = 12,
                Top = 12,
                Width = 200,
                Height = 22
            };
            txtInstaacc = new TextBox
            {
                Left = 12,
                Top = 36,
                Width = 360,
                BackColor = Color.FromArgb(248, 245, 255),
                ForeColor = Color.Black,
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblAmt = new Label
            {
                Text = $"Amount (must be exactly {doctor.Price} EGP):",
                ForeColor = Color.FromArgb(60, 30, 140),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Left = 12,
                Top = 135,
                Width = 360,
                Height = 22
            };
            txtBalance = new TextBox
            {
                Left = 12,
                Top = 160,
                Width = 360,
                BackColor = Color.FromArgb(248, 245, 255),
                ForeColor = Color.Black,
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblPass = new Label { Text = "Password:", ForeColor = Color.FromArgb(60, 30, 140), Font = new Font("Segoe UI", 10, FontStyle.Bold), Left = 12, Top = 75, Width = 200, Height = 22 };
            txtInstapass = new TextBox { Left = 12, Top = 99, Width = 360, BackColor = Color.FromArgb(248, 245, 255), ForeColor = Color.Black, Font = new Font("Segoe UI", 11), BorderStyle = BorderStyle.FixedSingle, UseSystemPasswordChar = true };

            instapayPanel.Controls.AddRange(new Control[] { lblAcc, txtInstaacc, lblPass, txtInstapass, lblAmt, txtBalance });

            Button btnPay = new Button
            {
                Text = "Confirm Payment & Book",
                Left = 30,
                Top = 390,
                Width = 390,
                Height = 50,
                BackColor = Color.FromArgb(90, 40, 180),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnPay.FlatAppearance.BorderSize = 0;
            btnPay.Click += BtnPay_Click;

            this.Controls.Add(title);
            this.Controls.Add(rbCash);
            this.Controls.Add(rbInstapay);
            this.Controls.Add(instapayPanel);
            this.Controls.Add(btnPay);
        }

        private void BtnPay_Click(object sender, EventArgs e)
        {
            string method, status;
            if (rbInstapay.Checked)
            {
                if (!int.TryParse(txtBalance.Text, out int bal) || bal != _doctor.Price)
                {
                    MessageBox.Show($"Incorrect amount! Please enter exactly {_doctor.Price} EGP.", "Payment Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                method = "Instapay"; status = "Paid";
                MessageBox.Show("Payment confirmed via Instapay!", "Success");
            }
            else
            {
                method = "Cash"; status = "Pending";
                MessageBox.Show("OK! Please pay at the hospital.", "Cash Selected");
            }
            _patient.BookReservation(_doctor.DoctorID, method, status);
            MessageBox.Show("Reservation confirmed! See you soon.", "Booked");
            this.Close();
        }
    }
    public class PatientHistoryForm : Form
    {
        public PatientHistoryForm(Patient patient)
        {
            this.Text = "My Reservation History";
            this.Size = new Size(850, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(30, 20, 55);

            Label title = new Label
            {
                Text = $"Reservation History - {patient.Name}",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(180, 130, 255),
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 48
            };

            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.FromArgb(35, 25, 65),
                ForeColor = Color.White,
                GridColor = Color.FromArgb(80, 60, 130),
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = new Font("Segoe UI", 9),
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(110, 60, 200);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            grid.DefaultCellStyle.BackColor = Color.FromArgb(40, 28, 75);
            grid.DefaultCellStyle.ForeColor = Color.White;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(130, 80, 230);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(50, 35, 90);

            grid.Columns.Add("Doctor", "Doctor");
            grid.Columns.Add("Spec", "Specialization");
            grid.Columns.Add("Time", "Work Time");
            grid.Columns.Add("Price", "Price");
            grid.Columns.Add("Payment", "Payment Method");
            grid.Columns.Add("Status", "Status");
            grid.Columns.Add("Date", "Date");

            var history = patient.GetHistory();
            if (history.Count == 0)
            {
                Label noData = new Label { Text = "No reservations found.", ForeColor = Color.FromArgb(180, 160, 220), Font = new Font("Segoe UI", 12), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter };
                this.Controls.Add(noData);
            }
            else
            {
                foreach (var r in history)
                    grid.Rows.Add("Dr. " + r.DoctorName, r.Specialization, r.WorkTime, r.Price + " EGP", r.PaymentMethod, r.PaymentStatus, r.Date);
                this.Controls.Add(grid);
            }
            this.Controls.Add(title);
        }
    }
}