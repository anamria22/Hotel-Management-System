using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace proiect_PAW
{
    public partial class Form2 : Form
    {
        private DataBase database;
        private Form5 form5;
        List<Camera> camereDisponibile;
        List<Rezervare> rezervari;
        private int urmatorulID = 1;
        public Form2()
        {
            InitializeComponent();
            camereDisponibile = new List<Camera>();
            rezervari = new List<Rezervare>();
            database = new DataBase();

            camereDisponibile.Add(new Camera(101, "Single", 100, true));
            camereDisponibile.Add(new Camera(201, "Single", 100, true));
            camereDisponibile.Add(new Camera(301, "Single", 100, true));
            camereDisponibile.Add(new Camera(401, "Single", 100, true));
            camereDisponibile.Add(new Camera(102, "Double", 150, true));
            camereDisponibile.Add(new Camera(202, "Double", 150, true));
            camereDisponibile.Add(new Camera(302, "Double", 150, true));
            camereDisponibile.Add(new Camera(402, "Double", 150, true));
            camereDisponibile.Add(new Camera(103, "Suite", 200, true));
            camereDisponibile.Add(new Camera(203, "Suite", 200, true));
            camereDisponibile.Add(new Camera(303, "Suite", 200, true));
            camereDisponibile.Add(new Camera(403, "Suite", 200, true));

            form5 = new Form5();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void adaugaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var formRezervare = new Form3(camereDisponibile, urmatorulID))
            {
                DialogResult result = formRezervare.ShowDialog();
                if (result == DialogResult.OK)
                {
                    Rezervare rezervareNoua = formRezervare.rezervare;
                    rezervareNoua.ID = urmatorulID++;
                    rezervari.Add(rezervareNoua);
                    AdaugaRezervareInListView(rezervareNoua);
                    form5.AdaugaClient(rezervareNoua.NumeClient, rezervareNoua.PrenumeClient, rezervareNoua.VarstaClient, rezervareNoua.EmailClient);
                }
            }
        }

        private void AdaugaRezervareInListView(Rezervare rezervare)
        {
            ListViewItem item = new ListViewItem(rezervare.ID.ToString());
            item.SubItems.Add($"{rezervare.NumeClient} {rezervare.PrenumeClient}");
            item.SubItems.Add(rezervare.DataCheckIn.ToShortDateString());
            item.SubItems.Add(rezervare.DataCheckOut.ToShortDateString());
            item.SubItems.Add(rezervare.CameraRezervata.Numar.ToString());
            item.SubItems.Add(rezervare.TotalDePlata.ToString("F2")); 
            listView1.Items.Add(item);
            database.AddRezervare(rezervare);
        }

        private void camereToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4(camereDisponibile);
            form4.ShowDialog();
        }

        private void clientiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            form5.ShowDialog();
        }

        private void salveazaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveDataToFile();
        }

        private void SaveDataToFile()
        {
            string filePath = "hotel_data.txt";
            using (StreamWriter writer = new StreamWriter(filePath))
            {

                foreach (var camera in camereDisponibile)
                {
                    string disponibilitate = camera.EsteDisponibila ? "Disponibila" : "Ocupata";
                    writer.WriteLine($"{camera.Numar},{camera.Tip},{camera.PretPerNoapte},{disponibilitate}");
                }

                writer.WriteLine("REZERVARI");

                foreach (var rezervare in rezervari)
                {
                    writer.WriteLine($"{rezervare.ID},{rezervare.DataCheckIn.Date},{rezervare.DataCheckOut.Date},{rezervare.CameraRezervata.Numar},{rezervare.NumeClient},{rezervare.PrenumeClient},{rezervare.VarstaClient},{rezervare.EmailClient},{rezervare.TotalDePlata}");
                }
            }

            MessageBox.Show("Datele au fost salvate cu succes.");
        }

        private void deschideToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadDataFromFile();
        }

        private void LoadDataFromFile()
        {
            string filePath = "hotel_data.txt";
            if (File.Exists(filePath))
            {
                using (StreamReader reader = new StreamReader(filePath))
                {
                    camereDisponibile.Clear();
                    rezervari.Clear();

                    bool isRezervariSection = false;
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        if (line == "REZERVARI")
                        {
                            isRezervariSection = true;
                            continue;
                        }

                        if (!isRezervariSection)
                        {
                            var parts = line.Split(',');
                            bool esteDisponibila = parts[3] == "Disponibila";
                            var camera = new Camera(
                                int.Parse(parts[0]),
                                parts[1],
                                (decimal)double.Parse(parts[2]),
                                esteDisponibila
                            );
                            camereDisponibile.Add(camera);
                        }
                        else
                        {
                            var parts = line.Split(',');
                            var camera = camereDisponibile.FirstOrDefault(c => c.Numar == int.Parse(parts[3]));
                            var rezervare = new Rezervare
                            {
                                ID = int.Parse(parts[0]),
                                DataCheckIn = DateTime.Parse(parts[1]),
                                DataCheckOut = DateTime.Parse(parts[2]),
                                CameraRezervata = camera,
                                NumeClient = parts[4],
                                PrenumeClient = parts[5],
                                VarstaClient = int.Parse(parts[6]),
                                EmailClient = parts[7],
                                TotalDePlata = double.Parse(parts[8])
                            };
                            rezervari.Add(rezervare);
                            AdaugaRezervareInListView(rezervare);
                            form5.AdaugaClient(parts[4], parts[5], int.Parse(parts[6]), parts[7]);
                        }
                    }
                }

                MessageBox.Show("Datele au fost încărcate cu succes.");
            }
            else
            {
                MessageBox.Show("Fișierul de date nu a fost găsit.");
            }
        }

        private void actualizeazaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = listView1.SelectedItems[0];
                int rezervareID = int.Parse(selectedItem.SubItems[0].Text); 
                Rezervare rezervareSelectata = rezervari.FirstOrDefault(r => r.ID == rezervareID);

                if (rezervareSelectata != null)
                {
                    using (var formActualizare = new Form3(camereDisponibile, rezervareID))
                    {
                        DialogResult result = formActualizare.ShowDialog();
                        if (result == DialogResult.OK)
                        {
                            selectedItem.SubItems[1].Text = $"{formActualizare.rezervare.NumeClient} {formActualizare.rezervare.PrenumeClient}";
                            selectedItem.SubItems[2].Text = formActualizare.rezervare.DataCheckIn.ToShortDateString();
                            selectedItem.SubItems[3].Text = formActualizare.rezervare.DataCheckOut.ToShortDateString();
                            selectedItem.SubItems[4].Text = formActualizare.rezervare.CameraRezervata.Tip;
                            selectedItem.SubItems[5].Text = formActualizare.rezervare.TotalDePlata.ToString("F2");
                        }
                    }
                }
            }
        }

        private void listView1_DoubleClick(object sender, EventArgs e)
        {
            actualizeazaToolStripMenuItem.PerformClick();
        }

        private void stergeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = listView1.SelectedItems[0];
                int rezervareId = int.Parse(selectedItem.Text);

                Rezervare rezervareDeSters = rezervari.FirstOrDefault(r => r.ID == rezervareId);
                if (rezervareDeSters != null)
                {
                    rezervareDeSters.CameraRezervata.EsteDisponibila = true;
                    rezervari.Remove(rezervareDeSters);
                    listView1.Items.Remove(selectedItem);
                    MessageBox.Show("Rezervarea a fost ștearsă cu succes.");
                }
                else
                {
                    MessageBox.Show("Rezervarea nu a putut fi găsită.");
                }
                }
            else
            {
                MessageBox.Show("Vă rugăm să selectați o rezervare pentru a șterge.");
            }
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Font fontTitlu = new Font("Times New Roman", 20, FontStyle.Bold);
            Font fontRezervari = new Font("Times New Roman", 12);
            Brush brush = Brushes.Black;

            string titlu = "Rezervari - Hotel Venus";
            g.DrawString(titlu, fontTitlu, brush, new PointF(20, 20));

            float y = 60; 
            float x = 20;
            float width = e.MarginBounds.Width - 40; 
            float height = 30; 

            foreach (Rezervare rezervare in rezervari)
            {
                string str = rezervare.ToString();
                RectangleF rect = new RectangleF(x, y, width, height);
                StringFormat format = new StringFormat();
                format.Alignment = StringAlignment.Near;
                format.LineAlignment = StringAlignment.Near;
                SizeF textSize = g.MeasureString(str, fontRezervari, (int)width);
                if (textSize.Height > height)
                {
                    rect.Height = textSize.Height;
                }
                g.DrawString(str, fontRezervari, brush, rect, format);
                y += rect.Height + 10;
            }
        }

        private void printPreviewDialog1_Load(object sender, EventArgs e)
        {

        }

        private void printToolStripMenuItem_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();
        }

        private void graficToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            int[] rezervariPeLuna = new int[12];

            foreach (var rezervare in rezervari)
            {
                if (rezervare.DataCheckIn.Year == 2024)
                {
                    int luna = rezervare.DataCheckIn.Month - 1;
                    rezervariPeLuna[luna]++;
                }
            }

            Form6 desen = new Form6();
            desen.RezervariPeLuna = rezervariPeLuna;
            desen.ShowDialog();
        }

        private void bazaDeDateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form7 form7 = new Form7();
            form7.Show();
        }
    }
}