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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {

        }

        private List<Camera> toateCamerele;

        public Form4(List<Camera> camere)
        {
            InitializeComponent();
            toateCamerele = camere;
            AfiseazaToateCamerele();
        }

        public void AfiseazaToateCamerele()
        {
            foreach (var camera in toateCamerele)
            {
                ListViewItem item = new ListViewItem(camera.Numar.ToString());
                item.SubItems.Add(camera.Tip);
                item.SubItems.Add(camera.PretPerNoapte.ToString("C"));
                item.SubItems.Add(camera.EsteDisponibila ? "Disponibila" : "Ocupata");
                listView1.Items.Add(item);
            }
        }
    }
}
