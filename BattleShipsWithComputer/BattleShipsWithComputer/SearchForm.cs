using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.LinkLabel;
using System.Drawing.Text;

namespace BattleShipsWithComputer
{
    public partial class SearchForm : Form
    {
        private string resultPath = @"C:\VisualStudio_Projects_TXT\BoatResult.txt";
        private bool sortAsc = true;

        public SearchForm()
        {
            InitializeComponent();
        }

        private void SearchForm_Load(object sender, EventArgs e)
        {
            listBox1.SelectionMode = SelectionMode.MultiExtended;
            ShowAllResults();
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Enter a nickname!");
                return;
            }

            NameSearch(name);
        }

     
        private void NameSearch(string name)
        {
            listBox1.Items.Clear();

            string[] lines = File.ReadAllLines(resultPath);
            bool found = false;

            foreach (string line in lines)
            {
                if (line.IndexOf(name, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    listBox1.Items.Add(line);
                    found = true;
                }
            }

            if (!found)
            {
                listBox1.Items.Add("Nothing found!");
            }
        }
        private void ScoreSearch(string score) 
        {
            listBox1.Items.Clear();

            string[] lines = File.ReadAllLines(resultPath);
            bool found = false;

            foreach(string line in lines)
            {
                if (line.IndexOf(score, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    listBox1.Items.Add(line);
                    found = true;
                }
            }
            if (!found)
            {
                listBox1.Items.Add("Nothing found for this time! ");
            }

        }

        // Отображение всех результатов
        private void ShowAllResults()
        {
            listBox1.Items.Clear();

            if (File.Exists(resultPath))
            {
                var allLines = File.ReadAllLines(resultPath);
                foreach (var line in allLines)
                {
                    listBox1.Items.Add(line);
                }
            }
            else
            {
                listBox1.Items.Add("Results file not found.");
            }
        }
        private int TimeToSeconds(string input)
        {
            string[] parts = input.Split(':');
            int minutes = int.Parse(parts[0]);
            
            int seconds = int.Parse(parts[1]);
            return minutes * 60 + seconds;  
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string fromInput = textBox2.Text.Trim(); // от
            string toInput = textBox3.Text.Trim();   // до

            if (!fromInput.Contains(":") || !toInput.Contains(":"))
            {
                MessageBox.Show("Enter time in format M:SS or MM:SS!");
                return;
            }

            string[] fromParts = fromInput.Split(':');
            string[] toParts = toInput.Split(':');

            if (fromParts.Length != 2 || toParts.Length != 2)
            {
                MessageBox.Show("Invalid time format!");
                return;
            }

            int fromMin = int.Parse(fromParts[0]);
            int fromSec = int.Parse(fromParts[1]);
            int toMin = int.Parse(toParts[0]);
            int toSec = int.Parse(toParts[1]);

            int fromTotal = fromMin * 60 + fromSec;
            int toTotal = toMin * 60 + toSec;

            if (fromTotal > toTotal)
            {
                MessageBox.Show("'From' time must be less than or equal to 'To' time!");
                return;
            }

            listBox1.Items.Clear();
            string[] lines = File.ReadAllLines(resultPath);
            bool found = false;

            foreach (string line in lines)
            {
                string[] parts = line.Split(' ');
                if (parts.Length >= 2 && parts[parts.Length - 1].Contains(":"))
                {
                    string[] timeParts = parts[parts.Length - 1].Split(':');

                    if (timeParts.Length == 2)
                    {
                        int min = int.Parse(timeParts[0]);
                        int sec = int.Parse(timeParts[1]);
                        int total = min * 60 + sec;

                        if (total >= fromTotal && total <= toTotal)
                        {
                            listBox1.Items.Add(line);
                            found = true;
                        }
                    }
                }
            }

            if (!found)
            {
                listBox1.Items.Add("Nothing found for this time!");
            }
        }

        //Сделать сортировку по убыванию. 


        private void button3_Click(object sender, EventArgs e)
        {
            //Пузырь
           // listBox1.Items.Clear();

            //Реверс списка. И названия кнопки. Сортировка по убыванию
            //
            //Удаление выделиных элиментов. Выделение имён и по кнопке удалить.
            
            string[] lines = File.ReadAllLines(resultPath);
            int n = lines.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++) 
                {
                    string[] parts1 = lines[j].Split(' ');
                    string[] parts2 = lines[j + 1].Split(' ');
                    /*
                    if (parts1.Length < 2 || parts2.Length < 2)
                    {
                        continue;
                    } */
                    // string[] time1Parts = parts1[parts1.Length - 1].Split(':');
                    //  string[] time2Parts = parts2[parts2.Length - 1].Split(':');
                    string time1 = parts1[parts1.Length - 1];
                    string time2 = parts2[parts1.Length - 1];


                    string[] t1 = time1.Split(':');
                    string[] t2 = time2.Split(':');


                   // if (time1Parts.Length != 2 || time2Parts.Length != 2)
                   // {
                    //    continue;
                   // }
                   if(t1.Length == 2 && t2.Length == 2)
                    {
                        int min1 = int.Parse(t1[0]);
                        int sec1 = int.Parse(t1[1]);
                        int total1 = min1 * 60 + sec1;
                        int min2 = int.Parse(t2[0]);
                        int sec2 = int.Parse(t2[1]);
                        int total2 = min2 * 60 + sec2;
                        // bool NeedSwap = sortAsc ? total1 > total2;

                        bool NeedSwap = false;
                        if (sortAsc)
                        {
                           // NeedSawp = total1 > total2;
                           if (total1 > total2)
                            {
                                NeedSwap = true;
                            }
                        }
                        else
                        {
                            //NeedSawp = total1 < total2;
                            //reverse
                            if (total1 < total2)
                            {
                                NeedSwap = true;
                            }
                        } 
                        if (NeedSwap)
                        {
                            string TMP = lines[j];
                            lines[j] = lines[j + 1];
                            lines[j + 1] = TMP;
                        }
                        /*
                        if (total1 > total2)
                        {
                            string TMP = lines[j];
                            lines[j] = lines[j + 1];
                            lines[j + 1] = TMP;
                        } */
                    }

                }
            }
            listBox1.Items.Clear();
            foreach (string line in lines)
            {
                listBox1.Items.Add(line);
            }
            sortAsc = !sortAsc;
            button3.Text = sortAsc ? "Sort ascending" : "Sort descending";
        }

        private void button4_Click(object sender, EventArgs e)
        {

            if(listBox1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Select items first, then press!");
                return;
            }
            List<string> lines = File.ReadAllLines(resultPath).ToList();
            foreach (string selectedItem in listBox1.SelectedItems)
            {
                string selectedLine = selectedItem.ToString();
                lines.Remove(selectedLine);
            }
            File.WriteAllLines(resultPath, lines);
            listBox1.Items.Clear();
            foreach (string line in lines)
            {
                listBox1.Items.Add(line);
            }
            MessageBox.Show("Deleted!");

        }

        //Поиск по рекордам. Времени. Минутам и секундам.
        //
    }

}
