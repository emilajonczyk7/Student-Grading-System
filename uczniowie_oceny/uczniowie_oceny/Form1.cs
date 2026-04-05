using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace uczniowie_oceny
{
    public partial class Form1 : Form
    {
        BindingList<Uczen> uczniowie = new BindingList<Uczen>();

        public Form1()
        {
            InitializeComponent();
        }

        private void OdswiezDataGridView()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = uczniowie;
         //   dataGridView1.ReadOnly = true;
        }

        private void button_dodaj_Click(object sender, EventArgs e)
        {
            Uczen nowyUczen = new Uczen(
                textBox_imie.Text,
                (int)numericUpDown_polski.Value,
                (int)numericUpDown_matematyka.Value,
                (int)numericUpDown_historia.Value
                );

            uczniowie.Add(nowyUczen);
            OdswiezDataGridView();
        }

        private void button_sprawdz_Click(object sender, EventArgs e)
        {
            int uczen_bez_ndst = 0 , polski_historia = 0;

            foreach (Uczen uczen in uczniowie)
            {
                if (uczen.Polski>1 && uczen.Matematyka>1 && uczen.Historia>1)
                {
                    uczen_bez_ndst++;
                    if ((uczen.Polski + uczen.Historia) / 2.0 > uczen.Matematyka)
                        polski_historia++;
                }
            }

            if (uczen_bez_ndst == 0)
            {
                MessageBox.Show("Brak klasyfikowanych uczniów");
                return;
            }

            decimal wynik = ((decimal)polski_historia / (decimal)uczen_bez_ndst) * 100;

            textBox_wynik.Text = wynik.ToString("F2") + " % klasyfikowanych uczniów ma wyższą średnią z polskiego i historii niż z matematyki.";
               
        }

        private void button_najlepszy_uczeń_Click(object sender, EventArgs e)
        {
            if (uczniowie.Count == 0)
            {
                MessageBox.Show("Brak uczniów na liście.");
            }

            Uczen najlepszy_uczen = null;
            decimal najwyzsza_srednia = 0;

            foreach (Uczen uczen in uczniowie)
            {
                decimal srednia = (uczen.Polski + uczen.Historia + uczen.Matematyka) / 3m;

                if (srednia > najwyzsza_srednia)
                {
                    najwyzsza_srednia = srednia;
                    najlepszy_uczen = uczen;
                }
            }
            if (najlepszy_uczen != null)
            {
                textBox_najwyzsza_srednia.Text = ("Najlepszy uczeń: " + najlepszy_uczen.Imie + " ze średnią: " + najwyzsza_srednia.ToString("F2"));
            }
        }

        private void button_edytuj_ucznia_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Wybierz ucznia do edycji.");
                return;
            }

            int do_edycji = dataGridView1.SelectedRows[0].Index; //Pobiera pierwszą (i jedyną) zaznaczoną linię //.Index – Pobiera indeks tej linii w DataGridView
            Uczen uczen = uczniowie[do_edycji];  //Pobieramy ucznia z listy uczniowie na podstawie indeksu (do edycji) //Przechowujemy go w zmiennej uczen typu Uczen, aby móc go edytować

            uczen.Imie = textBox_imie.Text;
            uczen.Polski = (int)numericUpDown_polski.Value;
            uczen.Matematyka = (int)numericUpDown_matematyka.Value;
            uczen.Historia = (int)numericUpDown_historia.Value;

            OdswiezDataGridView();
        }

        private void button_usun_ucznia_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Wybierz ucznia do usunięcia.");
                return;
            }

            int do_usuniecia = dataGridView1.SelectedRows[0].Index;
            uczniowie.RemoveAt(do_usuniecia);

            OdswiezDataGridView();

        }
    }
}
