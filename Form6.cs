using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace proiect_PAW
{
    public partial class Form6 : Form
    {

        private void Form6_Load(object sender, EventArgs e)
        {

        }

        public int[] RezervariPeLuna;
        public Form6()
        {
            InitializeComponent();
            this.Paint += new PaintEventHandler(panel1_Paint);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Pen creion = new Pen(Color.Black, 2);
            Brush brush = Brushes.DeepSkyBlue;

            int vl = 50, vr = this.ClientSize.Width - 50;
            int vt = 50, vb = this.ClientSize.Height - 50;

            g.DrawRectangle(creion, vl, vt, vr - vl, vb - vt);

            int max = RezervariPeLuna.Max();
            int scara = (vb - vt) / (max + 1);
            int lat = (vr - vl) / 12;

            for (int i = 0; i < RezervariPeLuna.Length; i++)
            {
                int inaltime = RezervariPeLuna[i] * scara;
                g.FillRectangle(brush, vl + i * lat, vb - inaltime, lat - 10, inaltime);
                g.DrawString(RezervariPeLuna[i].ToString(), this.Font, Brushes.Black, vl + i * lat, vb - inaltime - 20);
            }

            string[] luni = { "Ian", "Feb", "Mart", "Apr", "Mai", "Iun", "Iul", "Aug", "Sept", "Oct", "Nov", "Dec" };

            for (int i = 0; i < luni.Length; i++)
            {
                g.DrawString(luni[i], this.Font, Brushes.Black, vl + i * lat, vb + 10);
            }

            g.DrawString("Rezervări - Hotel Venus", new Font("Times New Roman", 16, FontStyle.Bold), Brushes.Black, (vr - vl) / 2, 10);
        }
    }
}
