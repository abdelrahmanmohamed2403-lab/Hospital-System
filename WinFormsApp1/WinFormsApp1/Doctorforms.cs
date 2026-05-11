using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ConsoleApp1
{
    public class DoctorLoginForm : Form
    {
        private TextBox txtUsername, txtPassword;
        private int attempts = 0;

        public DoctorLoginForm()
        {
            this.Text = "Doctor Login";
            this.Size = new Size(420, 310);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(15, 40, 35);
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
                Text = "Doctor Login",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 230, 160),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            panel.Controls.Add(title, 0, 0);
            panel.SetColumnSpan(title, 2);

            panel.Controls.Add(MakeLabel("Username:"), 0, 1);
            txtUsername = MakeTextBox();
            panel.Controls.Add(txtUsername, 1, 1);

            panel.Controls.Add(MakeLabel("Password:"), 0, 2);
            txtPassword = MakeTextBox(true);
            panel.Controls.Add(txtPassword, 1, 2);

            Button btnLogin = MakeButton("Login", Color.FromArgb(20, 140, 100));
            btnLogin.Click += BtnLogin_Click;
            panel.Controls.Add(btnLogin, 0, 3);
            panel.SetColumnSpan(btnLogin, 2);

            this.Controls.Add(panel);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            var doctor = Doctor.LoginDoctor(txtUsername.Text, txtPassword.Text);
            if (doctor != null)
            {
                new DoctorPatientsForm(doctor).ShowDialog();
                this.Close();
            }
            else
            {
                attempts++;
                if (attempts >= 3)
                {
                    MessageBox.Show("Too many failed attempts!", "Locked", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                }
                else
                    MessageBox.Show($"Invalid credentials. Attempt {attempts} of 3.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private Label MakeLabel(string text) => new Label
        {
            Text = text,
            Font = new Font("Segoe UI", 10),
            ForeColor = Color.FromArgb(180, 230, 210),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleRight,
            Padding = new Padding(0, 0, 8, 0)
        };

        private TextBox MakeTextBox(bool pwd = false) => new TextBox
        {
            UseSystemPasswordChar = pwd,
            Font = new Font("Segoe UI", 10),
            BackColor = Color.FromArgb(30, 80, 60),
            ForeColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 4, 0, 4)
        };

        private Button MakeButton(string text, Color color)
        {
            var btn = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = color,
                FlatStyle = FlatStyle.Flat,
                Dock = DockStyle.Fill,
                Height = 40,
                Margin = new Padding(0, 10, 0, 0),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }
    }
    public class DoctorPatientsForm : Form
    {
        public DoctorPatientsForm(Doctor doctor)
        {
            this.Text = $"Dr. {doctor.Name}  My Patients";
            this.Size = new Size(900, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(15, 40, 35);

            Label title = new Label
            {
                Text = $"Welcome, Dr. {doctor.Name}  Patient List",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 230, 160),
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 50
            };

            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.FromArgb(20, 55, 45),
                ForeColor = Color.White,
                GridColor = Color.FromArgb(40, 100, 80),
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = new Font("Segoe UI", 9),
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 140, 100);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            grid.DefaultCellStyle.BackColor = Color.FromArgb(25, 65, 50);
            grid.DefaultCellStyle.ForeColor = Color.White;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(40, 180, 120);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(30, 75, 60);

            grid.Columns.Add("Name", "Patient Name");
            grid.Columns.Add("NID", "National ID");
            grid.Columns.Add("Age", "Age");
            grid.Columns.Add("Phone", "Phone");
            grid.Columns.Add("History", "Medical History");
            grid.Columns.Add("Payment", "Payment");
            grid.Columns.Add("Status", "Status");
            grid.Columns.Add("Date", "Date");

            var patients = doctor.GetMyPatients();
            if (patients.Count == 0)
            {
                Label noData = new Label
                {
                    Text = "No patients have booked with you yet.",
                    ForeColor = Color.FromArgb(180, 220, 200),
                    Font = new Font("Segoe UI", 12),
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter
                };
                this.Controls.Add(noData);
            }
            else
            {
                foreach (var p in patients)
                    grid.Rows.Add(p.PatientName, p.NationalID, p.Age, p.Phone, p.History, p.PaymentMethod, p.PaymentStatus, p.Date);
                this.Controls.Add(grid);
            }
            this.Controls.Add(title);
        }
    }
}