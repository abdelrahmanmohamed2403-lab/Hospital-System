using System;
using System.Drawing;
using System.Windows.Forms;

namespace ConsoleApp1
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Hospital Management System";
            this.Size = new Size(650, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(15, 32, 65);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Label lblTitle = new Label
            {
                Text = "Hospital System",
                Font = new Font("Segoe UI", 26, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 200, 255),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 100
            };

            Label lblSubtitle = new Label
            {
                Text = "Please select your role to continue",
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.FromArgb(160, 190, 220),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 35
            };

            Panel btnPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(80, 30, 80, 50)
            };

            Button btnAdmin = CreateMenuButton("Admin Login", Color.FromArgb(30, 100, 200));
            btnAdmin.Top = 20;
            btnAdmin.Click += (s, e) => { new AdminLoginForm().ShowDialog(); };

            Button btnDoctor = CreateMenuButton("Doctor Login", Color.FromArgb(20, 140, 100));
            btnDoctor.Top = 120;
            btnDoctor.Click += (s, e) => { new DoctorLoginForm().ShowDialog(); };

            Button btnPatient = CreateMenuButton("Patient Portal", Color.FromArgb(160, 60, 180));
            btnPatient.Top = 220;
            btnPatient.Click += (s, e) => { new PatientLoginForm().ShowDialog(); };

            btnPanel.Controls.AddRange(new Control[] { btnAdmin, btnDoctor, btnPatient });

            this.Controls.Add(btnPanel);
            this.Controls.Add(lblSubtitle);
            this.Controls.Add(lblTitle);
        }

        private Button CreateMenuButton(string text, Color baseColor)
        {
            var btn = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = baseColor,
                FlatStyle = FlatStyle.Flat,
                Width = 460,
                Height = 70,
                Left = 0,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = ControlPaint.Light(baseColor, 0.2f);
            btn.MouseLeave += (s, e) => btn.BackColor = baseColor;
            return btn;
        }
    }
}