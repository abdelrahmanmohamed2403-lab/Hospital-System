using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

namespace ConsoleApp1
{
    public class Doctor
    {
        public int DoctorID { get; set; }
        public string Name { get; set; }
        public string Specialization { get; set; }
        public string Time { get; set; }
        public string dr_Phone { get; set; }
        public int Price { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }

        public static List<Doctor> GetDoctorsFromDB()
        {
            List<Doctor> list = new List<Doctor>();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                string query = "SELECT DoctorID, Name, Specialization, WorkTime, Phone, Price, Username, Password FROM Doctors";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new Doctor
                    {
                        DoctorID = (int)reader["DoctorID"],
                        Name = reader["Name"].ToString(),
                        Specialization = reader["Specialization"].ToString(),
                        Time = reader["WorkTime"].ToString(),
                        dr_Phone = reader["Phone"].ToString(),
                        Price = (int)reader["Price"],
                        Username = reader["Username"].ToString(),
                        Password = reader["Password"].ToString()
                    });
                }
            }
            return list;
        }

        public static Doctor LoginDoctor(string username, string password)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                string query = "SELECT DoctorID, Name FROM Doctors WHERE Username = @u AND Password = @p";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new Doctor
                    {
                        DoctorID = (int)reader["DoctorID"],
                        Name = reader["Name"].ToString()
                    };
                }
            }
            return null;
        }

        public void AddDoctor(string name, string spec, string time, string phone, int price, string username, string password)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Doctors WHERE Username = @u", conn);
                checkCmd.Parameters.AddWithValue("@u", username);
                int count = (int)checkCmd.ExecuteScalar();
                if (count > 0)
                    throw new Exception("A doctor with this username already exists!");

                string query = @"INSERT INTO Doctors (Name, Specialization, WorkTime, Phone, Price, Username, Password)
                                 VALUES (@name, @spec, @time, @phone, @price, @username, @password)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@spec", spec);
                cmd.Parameters.AddWithValue("@time", time);
                cmd.Parameters.AddWithValue("@phone", phone);
                cmd.Parameters.AddWithValue("@price", price);
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteDoctor(int doctorId)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM Doctors WHERE DoctorID = @id", conn);
                cmd.Parameters.AddWithValue("@id", doctorId);
                cmd.ExecuteNonQuery();
            }
        }

        public void EditSchedule(int doctorId, string newTime)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Doctors SET WorkTime = @t WHERE DoctorID = @id", conn);
                cmd.Parameters.AddWithValue("@t", newTime);
                cmd.Parameters.AddWithValue("@id", doctorId);
                cmd.ExecuteNonQuery();
            }
        }

        public List<(string PatientName, string NationalID, string Age, string Phone, string History,
                     string PaymentMethod, string PaymentStatus, string Date)> GetMyPatients()
        {
            var result = new List<(string, string, string, string, string, string, string, string)>();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                string query = @"
                    SELECT p.Name, p.NationalID, p.Age, p.Phone, p.History,
                           r.PaymentMethod, r.PaymentStatus, r.ReservationDate
                    FROM Patients p
                    INNER JOIN Reservations r ON p.PatientID = r.PatientID
                    WHERE r.DoctorID = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", DoctorID);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    result.Add((
                        reader["Name"].ToString(),
                        reader["NationalID"].ToString(),
                        reader["Age"].ToString(),
                        reader["Phone"].ToString(),
                        reader["History"].ToString(),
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