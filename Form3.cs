using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace proiect_PAW
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }


        public List<Camera> camereDisponibile;
        public Rezervare rezervare;
        private int urmatorulID;

        public Form3(List<Camera> camereDisponibile, int ultimulID)
        {
            InitializeComponent();
            this.KeyPreview = true;
            this.KeyDown += new KeyEventHandler(Form3_KeyDown);
            this.camereDisponibile = camereDisponibile;
            this.urmatorulID = ultimulID + 1;
            foreach (var camera in camereDisponibile)
            {
                comboBox1.Items.Add(camera);
            }

            dateTimePicker1.MinDate = DateTime.Today;
            dateTimePicker2.MinDate = DateTime.Today.AddDays(1);
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (dateTimePicker1.Value < DateTime.Today)
            {
                MessageBox.Show("Data de check-in nu poate fi mai veche decât data curentă.");
                return;
            }

            if (dateTimePicker2.Value <= dateTimePicker1.Value)
            {
                MessageBox.Show("Data de check-out trebuie să fie cel puțin cu o zi după data de check-in.");
                return;
            }

            if (comboBox1.SelectedIndex < 0)
            {
                MessageBox.Show("Vă rugăm să selectați o cameră.");
                return;
            }

            Camera cameraAleasa = camereDisponibile[comboBox1.SelectedIndex];
            if (!cameraAleasa.EsteDisponibila)
            {
                MessageBox.Show("Această cameră este deja ocupată. Vă rugăm să alegeți o cameră disponibilă.");
                return;
            }
            int nrNopti = (int)(dateTimePicker2.Value.Date - dateTimePicker1.Value.Date).Days;
            double pretTotal = (double)(nrNopti * cameraAleasa.PretPerNoapte);

            label5.Text = $"Pret Total: {pretTotal} lei";
            label5.Visible = true;
            button2.Visible = true;
            button3.Visible = true;
            label4.Visible = true;
            label10.Visible = true;

            label1.Visible = false;
            dateTimePicker1.Visible = false;
            label2.Visible = false;
            dateTimePicker2.Visible = false;
            label3.Visible = false;
            comboBox1.Visible = false;
            button1.Visible = false;

            label9.Visible = true;
            textBox4.Visible = true;
            label8.Visible = true;
            textBox3.Visible = true;
            label7.Visible = true;
            numericUpDown1.Visible = true;
            label6.Visible = true;
            textBox2.Visible = true;

            button2.Tag = pretTotal;
        }
        
        

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox4.Text) || string.IsNullOrWhiteSpace(textBox3.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Vă rugăm să completați toate câmpurile pentru client.");
                return;
            }

            if (numericUpDown1.Value < 18)
            {
                MessageBox.Show("Vârsta minimă permisă pentru rezervare este de 18 ani.");
                return;
            }

            try
            {
                var addr = new System.Net.Mail.MailAddress(textBox2.Text);
                if (addr.Address != textBox2.Text)
                {
                    throw new Exception();
                }
            }
            catch
            {
                MessageBox.Show("Vă rugăm să introduceți un email valid.");
                return;
            }

            Camera cameraAleasa = camereDisponibile[comboBox1.SelectedIndex]; 
            double pretTotal = (double)button2.Tag; 

            
            cameraAleasa.EsteDisponibila = false;

            rezervare = new Rezervare
            {
                DataCheckIn = dateTimePicker1.Value,
                DataCheckOut = dateTimePicker2.Value,
                CameraRezervata = camereDisponibile[comboBox1.SelectedIndex],
                NumeClient = textBox4.Text,
                PrenumeClient = textBox3.Text,
                VarstaClient = (int)numericUpDown1.Value,
                EmailClient = textBox2.Text,
                TotalDePlata = pretTotal 
            };
            Form5 form5 = new Form5();
            form5.AdaugaClient(textBox4.Text, textBox3.Text, (int)numericUpDown1.Value, textBox2.Text);
            
            DialogResult = DialogResult.OK;
            Close();
        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            dateTimePicker2.MinDate = dateTimePicker1.Value.AddDays(1);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Sunteți sigur că doriți să anulați rezervarea?", "Anulare rezervare", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                MessageBox.Show("Rezervare anulată.", "Anulare rezervare", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void Form3_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && (e.KeyCode == Keys.Down || e.KeyCode == Keys.Up))
            {
                Control focusedControl = this.ActiveControl;

                if (focusedControl != null && (focusedControl is TextBox || focusedControl is ComboBox || focusedControl is NumericUpDown || focusedControl is DateTimePicker))
                {
                    Control nextControl = null;

                    if (e.KeyCode == Keys.Down)
                    {
                        nextControl = GetNextControl(focusedControl, true); 
                    }
                    else if (e.KeyCode == Keys.Up)
                    {
                        nextControl = GetNextControl(focusedControl, false);
                    }

                    while (nextControl != null && !(nextControl is TextBox || nextControl is ComboBox || nextControl is NumericUpDown || nextControl is DateTimePicker))
                    {
                        if (e.KeyCode == Keys.Down)
                        {
                            nextControl = GetNextControl(nextControl, true); 
                        }
                        else if (e.KeyCode == Keys.Up)
                        {
                            nextControl = GetNextControl(nextControl, false);
                        }
                    }

                    if (nextControl != null)
                    {
                        nextControl.Focus();
                        e.Handled = true; 
                    }
                }
            }
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }
    }
}
