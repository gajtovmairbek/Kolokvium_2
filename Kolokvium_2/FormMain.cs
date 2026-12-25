using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kolokvium_2
{
    public partial class FormMain : Form
    {
        string name;
        string number;
        string[] contacts;

        public FormMain()
        {
            InitializeComponent();
        }

        private void listBoxAllNumbers_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            name = textBoxName.Text;
            number = textBoxNumber.Text;
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(number))
            {
                MessageBox.Show("Введите имя и телефон");
                return;
            }

            textBoxName.Clear();
            textBoxNumber.Clear(); 

        }

        private void textBoxName_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void textBoxNumber_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
