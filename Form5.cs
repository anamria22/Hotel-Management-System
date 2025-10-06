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
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            
        }
        public void AdaugaClient(string numeClient, string prenumeClient, int varstaClient, string emailClient)
        {
            ListViewItem item = new ListViewItem(numeClient);
            item.SubItems.Add(prenumeClient);
            item.SubItems.Add(varstaClient.ToString());
            item.SubItems.Add(emailClient);
            listView1.Items.Add(item);
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
