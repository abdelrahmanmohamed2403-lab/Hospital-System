using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

namespace ConsoleApp1
{
    public class Patient
    {
        public int PatientID { get; set; }
        public string Name { get; set; }
        public string NationalID { get; set; }
        public int Age { get; set; }
        public string Phone { get; set; }
        public string Emailadd { get; set; }
        public string Password { get; set; }
        public string History { get; set; }

        public static Patient Login(string email, string password)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                string query = "SELECT PatientID, Name FROM Patients WHERE Email = @e AND Password = @p";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@e", email);
                cmd.Parameters.AddWithValue("@p", password);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new Patient
                    {
                        PatientID = (int)reader["PatientID"],
                        Name = reader["Name"].ToString()
                    };
                }
            }
            return null;
        }

        public void SignUp(string nationalId, string name, int age, string phone, string email, string password, string history)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();

                SqlCommand checkNid = new SqlCommand("SELECT COUNT(*) FROM Patients WHERE NationalID = @n", conn);
                checkNid.Parameters.AddWithValue("@n", nationalId);
                if ((int)checkNid.ExecuteScalar() > 0)
                    throw new Exception("This National ID is already registered!");

                SqlCommand checkEmail = new SqlCommand("SELECT COUNT(*) FROM Patients WHERE Email = @e", conn);
                checkEmail.Parameters.AddWithValue("@e", email);
                if ((int)checkEmail.ExecuteScalar() > 0)
                    throw new Exception("This email is already registered!");

                string query = @"INSERT INTO Patients (NationalID, Name, Age, Phone, Email, Password, History)
                                 VALUES (@nid, @name, @age, @phone, @email, @pass, @history);
                                 SELECT SCOPE_IDENTITY();";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@nid", nationalId);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@age", age);
                cmd.Parameters.AddWithValue("@phone", phone);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@pass", password);
                cmd.Parameters.AddWithValue("@history", history);
                PatientID = Convert.ToInt32(cmd.ExecuteScalar());
                Name = name;
            }
        }

        public bool HasBookedToday(int doctorId)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                string query = @"SELECT COUNT(*) FROM Reservations
                                 WHERE PatientID = @pid AND DoctorID = @did
                                 AND CAST(ReservationDate AS DATE) = CAST(GETDATE() AS DATE)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@pid", PatientID);
                cmd.Parameters.AddWithValue("@did", doctorId);
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public void BookReservation(int doctorId, string paymentMethod, string paymentStatus)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                string query = @"INSERT INTO Reservations (PatientID, DoctorID, PaymentMethod, PaymentStatus)
                                 VALUES (@pid, @did, @pm, @ps)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@pid", PatientID);
                cmd.Parameters.AddWithValue("@did", doctorId);
                cmd.Parameters.AddWithValue("@pm", paymentMethod);
                cmd.Parameters.AddWithValue("@ps", paymentStatus);
                cmd.ExecuteNonQuery();
            }
        }

        public List<(string DoctorName, string Specialization, string WorkTime, string Price,
                     string PaymentMethod, string PaymentStatus, string Date)> GetHistory()
        {
            var result = new List<(string, string, string, string, string, string, string)>();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                string query = @"
                    SELECT d.Name, d.Specialization, d.WorkTime, d.Price,
                           r.PaymentMethod, r.PaymentStatus, r.ReservationDate
                    FROM Reservations r
                    INNER JOIN Doctors d ON r.DoctorID = d.DoctorID
                    WHERE r.PatientID = @pid";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@pid", PatientID);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    result.Add((
                        reader["Name"].ToString(),
                        reader["Specialization"].ToString(),
                        reader["WorkTime"].ToString(),
                        reader["Price"].ToString(),
                        reader["PaymentMethod"].ToString(),
                        reader["PaymentStatus"].ToString(),
                        Convert.ToDateTime(reader["ReservationDate"]).ToString("dd/MM/yyyy hh:mm tt")
                    ));
                }
            }
            return result;
        }
    }
}