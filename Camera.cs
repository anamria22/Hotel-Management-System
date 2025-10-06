using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proiect_PAW
{
    public class Camera
    {
        public int Numar { get; set; }
        public string Tip { get; set; }
        public decimal PretPerNoapte { get; set; }
        public bool EsteDisponibila { get; set; }

        public Camera(int numar = 0, string tip = "Single", decimal pretPerNoapte = 100m, bool esteDisponibila = true)
        {
            this.Numar = numar;
            this.Tip = tip;
            this.PretPerNoapte = pretPerNoapte;
            this.EsteDisponibila = esteDisponibila;
        }

        public override string ToString()
        {
            return $"Camera {Numar} - {Tip} - {PretPerNoapte:C} - {(EsteDisponibila ? "Disponibila" : "Ocupata")}";
        }

       
    }
}
