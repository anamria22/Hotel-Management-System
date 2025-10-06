using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proiect_PAW
{
    public class Rezervare
    {
        public int ID { get; set; }
        public string NumeClient { get; set; }
        public string PrenumeClient { get; set; }
        public int VarstaClient { get; set; }
        public string EmailClient { get; set; }
        public DateTime DataCheckIn { get; set; }
        public DateTime DataCheckOut { get; set; }
        public Camera CameraRezervata { get; set; }
        public double TotalDePlata { get; internal set; }

        public Rezervare(int id, string numeClient, string prenumeClient, int varstaClient, string emailClient, DateTime dataCheckIn, DateTime dataCheckOut, Camera cameraRezervata)
        {
            this.ID = id;
            this.NumeClient = numeClient;
            this.PrenumeClient = prenumeClient;
            this.VarstaClient = varstaClient;
            this.EmailClient = emailClient;
            this.DataCheckIn = dataCheckIn;
            this.DataCheckOut = dataCheckOut;
            this.CameraRezervata = cameraRezervata;
        }

        public Rezervare()
        {
        }

        public double CalculeazaPretTotal()
        {
            int nopti = (DataCheckOut - DataCheckIn).Days;
            return (double)(nopti * CameraRezervata.PretPerNoapte);
        }

        public override string ToString()
        {
            return $"Rezervarea cu ID-ul {ID} pentru {NumeClient} {PrenumeClient}, Varsta: {VarstaClient}, Email: {EmailClient}, Camera: {CameraRezervata}, Check-in: {DataCheckIn.ToShortDateString()}, Check-out: {DataCheckOut.ToShortDateString()}, Pret total: {CalculeazaPretTotal()}";
        }

        public static void SaveToDatabase(List<Rezervare> rezervari)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["Rezervari"].ConnectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                foreach (var rezervare in rezervari)
                {
                    string query = "INSERT INTO Rezervari (DataCheckIn, DataCheckOut, CameraNumar, NumeClient, PrenumeClient, VarstaClient, EmailClient, TotalDePlata) " +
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
                        command.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}
