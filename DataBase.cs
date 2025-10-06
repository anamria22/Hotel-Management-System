using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proiect_PAW
{
    public class DataBase
    {
        private string connectionString;

        public DataBase()
        {
            connectionString = ConfigurationManager.ConnectionStrings["Rezervari"].ConnectionString;
        }

        public void AddRezervare(Rezervare rezervare)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Rezervari ( DataCheckIn, DataCheckOut, CameraNumar, NumeClient, PrenumeClient, VarstaClient, EmailClient, TotalDePlata) " +
                               "VALUES (@DataCheckIn, @DataCheckOut, @CameraNumar, @NumeClient, @PrenumeClient, @VarstaClient, @EmailClient, @TotalDePlata)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@DataCheckIn", rezervare.DataCheckIn);
                    command.Parameters.AddWithValue("@DataCheckOut", rezervare.DataCheckOut);
                    command.Parameters.AddWithValue("@CameraNumar", rezervare.CameraRezervata.Numar);
                    command.Parameters.AddWithValue("@NumeClient", rezervare.NumeClient);
                    command.Parameters.AddWithValue("@PrenumeClient", rezervare.PrenumeClient);
                    command.Parameters.AddWithValue("@VarstaClient", rezervare.VarstaClient);
                    command.Parameters.AddWithValue("@EmailClient", rezervare.EmailClient);
                    command.Parameters.AddWithValue("@TotalDePlata", rezervare.TotalDePlata);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        public void UpdateCameraDisponibilitate(int numarCamera, bool esteDisponibila)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "UPDATE Camere SET EsteDisponibila = @EsteDisponibila WHERE Numar = @Numar";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Numar", numarCamera);
                    command.Parameters.AddWithValue("@EsteDisponibila", esteDisponibila);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
