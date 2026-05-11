using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ConsoleApp1
{
    public class AdminLoginForm : Form
    {
        private TextBox txtUsername, txtPassword;
        private int attempts = 0;
        private const string ADMIN_USER = "Admin";
        private const string ADMIN_PASS = "admin1234";

        public AdminLoginForm()
        {
            this.Text = "Admin Login";
            this.Size = new Size(420, 320);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(15, 32, 65);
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
                Text = "Admin Login",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 200, 255),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            panel.Controls.Add(title, 0, 0);
            panel.SetColumnSpan(title, 2);

            panel.Controls.Add(MakeLabel("Username:"), 0, 1);
            txtUsername = MakeTextBox(); panel.Controls.Add(txtUsername, 1, 1);

            panel.Controls.Add(MakeLabel("Password:"), 0, 2);
            txtPassword = MakeTextBox(isPassword: true); panel.Controls.Add(txtPassword, 1, 2);

            Button btnLogin = MakeButton("Login", Color.FromArgb(30, 100, 200));
            btnLogin.Click += BtnLogin_Click;
            panel.Controls.Add(btnLogin, 0, 3);
            panel.SetColumnSpan(btnLogin, 2);

            this.Controls.Add(panel);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == ADMIN_USER && txtPassword.Text == ADMIN_PASS)
            {
                new AdminDashboard().ShowDialog();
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

        internal static Label MakeLabel(string text)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(180, 210, 240),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 8, 0)
            };
        }

        internal static TextBox MakeTextBox(bool isPassword = false)
        {
            return new TextBox
            {
                UseSystemPasswordChar = isPassword,
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(30, 55, 100),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 4, 0, 4)
            };
        }

        internal static Button MakeButton(string text, Color color)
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

    public class AdminDashboard : Form
    {
        public AdminDashboard()
        {
            this.Text = "Admin Dashboard";
            this.Size = new Size(500, 380);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(15, 32, 65);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Label title = new Label
            {
                Text = "Admin Management",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 200, 255),
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 60
            };

            FlowLayoutPanel flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                Padding = new Padding(70, 10, 70, 20),
                WrapContents = false
            };

            var btnAdd = DashBtn("Add Doctor", Color.FromArgb(20, 140, 80));
            var btnFire = DashBtn("Fire Doctor", Color.FromArgb(180, 50, 50));
            var btnEdit = DashBtn("Edit Schedule", Color.FromArgb(160, 120, 20));
            var btnView = DashBtn("View Doctors", Color.FromArgb(30, 100, 180));

            btnAdd.Click += (s, e) => new AddDoctorForm().ShowDialog();
            btnFire.Click += (s, e) => new FireDoctorForm().ShowDialog();
            btnEdit.Click += (s, e) => new EditScheduleForm().ShowDialog();
            btnView.Click += (s, e) => new ViewDoctorsForm().ShowDialog();

            flow.Controls.AddRange(new Control[] { btnAdd, btnFire, btnEdit, btnView });
            this.Controls.Add(flow);
            this.Controls.Add(title);
        }

        private Button DashBtn(string text, Color color)
        {
            var btn = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = color,
                FlatStyle = FlatStyle.Flat,
                Width = 340,
                Height = 52,
                Margin = new Padding(0, 6, 0, 6),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }
    }

    public class AddDoctorForm : Form
    {
        private TextBox txtName, txtSpec, txtTime, txtPhone, txtPrice, txtUser, txtPass;

        public AddDoctorForm()
        {
            this.Text = "Add Doctor";
            this.Size = new Size(480, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(15, 32, 65);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.AutoScroll = true;

            var panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 9,
                Padding = new Padding(25, 15, 25, 15)
            };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));

            Label title = new Label
            {
                Text = "Add New Doctor",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 200, 255),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 45
            };
            panel.Controls.Add(title, 0, 0);
            panel.SetColumnSpan(title, 2);

            string[] labels = { "Name:", "Specialization:", "Work Time:", "Phone (11 digits):", "Price (EGP):", "Username:", "Password:" };
            TextBox[] boxes = new TextBox[7];
            for (int i = 0; i < labels.Length; i++)
            {
                bool isPwd = labels[i] == "Password:";
                panel.Controls.Add(AdminLoginForm.MakeLabel(labels[i]), 0, i + 1);
                boxes[i] = AdminLoginForm.MakeTextBox(isPwd);
                panel.Controls.Add(boxes[i], 1, i + 1);
            }
            txtName = boxes[0]; txtSpec = boxes[1]; txtTime = boxes[2];
            txtPhone = boxes[3]; txtPrice = boxes[4]; txtUser = boxes[5]; txtPass = boxes[6];

            Button btnSave = AdminLoginForm.MakeButton("Save Doctor", Color.FromArgb(20, 140, 80));
            btnSave.Click += BtnSave_Click;
            panel.Controls.Add(btnSave, 0, 8);
            panel.SetColumnSpan(btnSave, 2);

            this.Controls.Add(panel);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (txtPhone.Text.Length != 11 || !txtPhone.Text.All(char.IsDigit))
            { MessageBox.Show("Phone must be exactly 11 digits!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            if (!int.TryParse(txtPrice.Text, out int price))
            { MessageBox.Show("Price must be a number!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            try
            {
                new Doctor().AddDoctor(txtName.Text, txtSpec.Text, txtTime.Text, txtPhone.Text, price, txtUser.Text, txtPass.Text);
                MessageBox.Show($"Doctor '{txtName.Text}' added successfully! ", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
    public class ViewDoctorsForm : Form
    {
        public ViewDoctorsForm()
        {
            this.Text = "All Doctors";
            this.Size = new Size(750, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(15, 32, 65);

            var grid = BuildGrid();
            grid.Dock = DockStyle.Fill;
            var doctors = Doctor.GetDoctorsFromDB();
            foreach (var d in doctors)
                grid.Rows.Add(d.Name, d.Specialization, d.Time, d.dr_Phone, d.Price + "EGP");

            Label title = new Label
            {
                Text = "Doctor List",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 200, 255),
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 45
            };
            this.Controls.Add(grid);
            this.Controls.Add(title);
        }

        internal static DataGridView BuildGrid(params string[] extraCols)
        {
            var grid = new DataGridView
            {
                BackgroundColor = Color.FromArgb(20, 45, 80),
                ForeColor = Color.White,
                GridColor = Color.FromArgb(50, 80, 130),
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = new Font("Segoe UI", 9),
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 100, 180);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            grid.DefaultCellStyle.BackColor = Color.FromArgb(25, 50, 90);
            grid.DefaultCellStyle.ForeColor = Color.White;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(60, 130, 220);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(30, 60, 110);

            grid.Columns.Add("Name", "Doctor Name");
            grid.Columns.Add("Spec", "Specialization");
            grid.Columns.Add("Time", "Work Time");
            grid.Columns.Add("Phone", "Phone");
            grid.Columns.Add("Price", "Price");
            foreach (var col in extraCols)
                grid.Columns.Add(col, col);
            return grid;
        }
    }

    public class FireDoctorForm : Form
    {
        private DataGridView grid;
        private List<Doctor> doctors;

        public FireDoctorForm()
        {
            this.Text = "Fire Doctor";
            this.Size = new Size(750, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(15, 32, 65);

            Label title = new Label
            {
                Text = "Select Doctor to Remove",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 100, 100),
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 45
            };

            grid = ViewDoctorsForm.BuildGrid();
            grid.Dock = DockStyle.Fill;
            LoadDoctors();

            Button btnDelete = AdminLoginForm.MakeButton("Fire Selected Doctor", Color.FromArgb(180, 50, 50));
            btnDelete.Dock = DockStyle.Bottom;
            btnDelete.Height = 45;
            btnDelete.Click += BtnDelete_Click;

            this.Controls.Add(grid);
            this.Controls.Add(btnDelete);
            this.Controls.Add(title);
        }

        private void LoadDoctors()
        {
            grid.Rows.Clear();
            doctors = Doctor.GetDoctorsFromDB();
            foreach (var d in doctors)
                grid.Rows.Add(d.Name, d.Specialization, d.Time, d.dr_Phone, d.Price + "EGP");
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (grid.SelectedRows.Count == 0) { MessageBox.Show("Please select a doctor!"); return; }
            int idx = grid.SelectedRows[0].Index;
            string name = doctors[idx].Name;
            var confirm = MessageBox.Show($"Are you sure you want to fire Dr. {name}?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.Yes)
            {
                new Doctor().DeleteDoctor(doctors[idx].DoctorID);
                MessageBox.Show($"Dr. {name} removed. ");
                LoadDoctors();
            }
        }
    }

    public class EditScheduleForm : Form
    {
        private DataGridView grid;
        private List<Doctor> doctors;
        private TextBox txtNewTime;

        public EditScheduleForm()
        {
            this.Text = "Edit Doctor Schedule";
            this.Size = new Size(750, 560);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(15, 32, 65);

            Label title = new Label
            {
                Text = "Edit Work Schedule",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 200, 60),
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 45
            };

            grid = ViewDoctorsForm.BuildGrid();
            grid.Dock = DockStyle.Fill;
            doctors = Doctor.GetDoctorsFromDB();
            foreach (var d in doctors)
                grid.Rows.Add(d.Name, d.Specialization, d.Time, d.dr_Phone, d.Price + "EGP");

            Panel bottomPanel = new Panel { Dock = DockStyle.Bottom, Height = 80, BackColor = Color.FromArgb(20, 45, 80) };
            Label lbl = new Label { Text = "New Time:", ForeColor = Color.White, Font = new Font("Segoe UI", 10), Left = 15, Top = 25, Width = 80 };
            txtNewTime = new TextBox { Left = 100, Top = 22, Width = 200, Font = new Font("Segoe UI", 10), BackColor = Color.FromArgb(30, 60, 110), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            Button btnSave = new Button
            {
                Text = "Update",
                Left = 320,
                Top = 18,
                Width = 120,
                Height = 36,
                BackColor = Color.FromArgb(160, 120, 20),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            bottomPanel.Controls.AddRange(new Control[] { lbl, txtNewTime, btnSave });

            this.Controls.Add(grid);
            this.Controls.Add(bottomPanel);
            this.Controls.Add(title);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (grid.SelectedRows.Count == 0) { MessageBox.Show("Please select a doctor!"); return; }
            if (string.IsNullOrWhiteSpace(txtNewTime.Text)) { MessageBox.Show("Please enter the new time!"); return; }
            int idx = grid.SelectedRows[0].Index;
            new Doctor().EditSchedule(doctors[idx].DoctorID, txtNewTime.Text);
            MessageBox.Show("Schedule updated! ");
            this.Close();
        }
    }
}