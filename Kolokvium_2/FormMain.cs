using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kolokvium_2
{
    public partial class FormMain : Form
    {
        string name;
        string number;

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
            string contact = $"{name}-{number}";
            listBoxAllNumbers.Items.Add(contact);
            textBoxName.Clear();
            textBoxNumber.Clear(); 

        }

        private void textBoxName_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void textBoxNumber_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (listBoxAllNumbers.SelectedItem == null)
                MessageBox.Show("Выберите элемент который хотите удалить");
            var result = MessageBox.Show("Удалить выбранный элемент?", "Подтверждение", MessageBoxButtons.YesNo);

            if (result != DialogResult.Yes)
                return;

            listBoxAllNumbers.Items.Remove(listBoxAllNumbers.SelectedItem);
        }

        private void очиститьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            listBoxAllNumbers.Items.Clear();
        }

        private void buttonFind_Click(object sender, EventArgs e)
        {
            string poisk = buttonFind.Text;
            if (string.IsNullOrWhiteSpace(poisk))
                MessageBox.Show("Введите имя для поиска");
        }

        private void labelCount_Click(object sender, EventArgs e)
        {

        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Телефонный справочник\n" +
            "Позволяет добавлять, искать и удалять контакты.\n" +
            "Разработчик: Гайтов Маирбек\n");
        }
    }   
}
