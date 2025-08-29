using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BattleShipsWithComputer
{
    public partial class Form1 : Form
    {

        private int[,] Ships = new int[10, 10];
        private int[,] EnemyShips = new int[10, 10];
        private Button[,] playerField = new Button[10, 10];
        private Button[,] enemyField = new Button[10, 10];
        private Random random = new Random();
        private bool PlayerTurn = true;
        private int[] playerShipSizes = { 4, 3, 3, 2, 2, 2, 1, 1, 1, 1 };
        private int currentShipIndex = 0;
        private List<Point> CurrentShipCells = new List<Point>();
        //Изменить спаун вражеского корябля. Чтобы корабли были не вместе 

        private DateTime StartGameTime;
        private Timer gameTimer;
        private TimeSpan elapTIme;


        public Form1()
        {
            InitializeComponent();
            //  SpawnPlayerShips();
            SpawnEnemyShips();
            ButtonsActions();
            //Раставка кораблей
            //
            gameTimer = new Timer();
            gameTimer.Interval = 1000;
            gameTimer.Tick += Timer_Tick;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            StartGameTime = DateTime.Now;

            //  gameTimer.Start(); 
            for (int x = 0; x < 10; x++)
            {
                for (int y = 0; y < 10; y++)
                {
                    playerField[x, y] = this.Controls.Find($"button{x}{y}", true).FirstOrDefault() as Button;
                    enemyField[x, y] = this.Controls.Find($"buttonEnemy{x}{y}", true).FirstOrDefault() as Button;
                    if (playerField[x, y] != null)
                    {
                        playerField[x, y].Click += new EventHandler(PlayerPlaceShip);
                    }
                }
            }

        }

        private void ButtonsActions()
        {
            foreach (Control control in this.Controls)
            {
                if (control is Button button)
                {
                    if (button.Name.StartsWith("buttonEnemy"))
                    {
                        button.Click += new EventHandler(PlayerAttack);
                        button.Enabled = false;
                    }
                }
            }
        }

        //Если есть попадание - то игрок продолжает стрелять, пока не будет промаха и так же у робота. If()
        private void PlayerAttack(object sender, EventArgs e)
        {
            Button clickedButton = sender as Button;
            string name = clickedButton.Name.Replace("buttonEnemy", "");
            int x = int.Parse(name[0].ToString());
            int y = int.Parse(name[1].ToString());

            if (EnemyShips[x, y] == 1)
            {
                clickedButton.BackColor = Color.Red;
                clickedButton.Text = "X";
                EnemyShips[x, y] = 2;
                clickedButton.Enabled = false;
                WinCheck();
                return;
            }
            else
            {
                clickedButton.BackColor = Color.LightGray;
                clickedButton.Text = "*";
                ComputerAttack();
                clickedButton.Enabled = false;
            }
            // clickedButton.Enabled = false;
        }

        private void ComputerAttack()
        {
            bool shotFire = false;
            int attemps = 0;

            while (!shotFire && attemps < 100)
            {
                int x = random.Next(10);
                int y = random.Next(10);

                string buttonName = $"button{x}{y}";
                Button targetButton = this.Controls.Find(buttonName, true).FirstOrDefault() as Button;
                if (targetButton != null && targetButton.Enabled)
                {
                    if (Ships[x, y] == 1)
                    {
                        targetButton.BackColor = Color.Red;
                        targetButton.Text = "X";
                        Ships[x, y] = 2;
                        targetButton.Enabled = false;
                        continue;
                    }
                    else
                    {
                        targetButton.BackColor = Color.LightGray;
                        targetButton.Text = "*";

                    }
                    targetButton.Enabled = false;
                    shotFire = true;
                }
                attemps++;
            }
            WinCheck();
        }

        private void SpawnPlayerShips()
        {
            int[] shipSizes = { 4, 3, 3, 2, 2, 2, 1, 1, 1, 1 };
            foreach (int size in shipSizes)
            {
                bool placed = false;
                while (!placed)
                {
                    int x = random.Next(10);
                    int y = random.Next(10);
                    bool horizontal = random.Next(2) == 0;
                    if (CanPlaceShip(x, y, size, horizontal, Ships))
                    {
                        PlaceShip(x, y, size, horizontal, Ships);
                        placed = true;
                    }
                }
            }
        }

        private void SpawnEnemyShips()
        {
            int[] shipSizes = { 4, 3, 3, 2, 2, 2, 1, 1, 1, 1 };
            foreach (int size in shipSizes)
            {
                bool placed = false;
                while (!placed)
                {
                    int x = random.Next(10);
                    int y = random.Next(10);
                    bool horizontal = random.Next(2) == 0;
                    if (CanPlaceShip(x, y, size, horizontal, EnemyShips))
                    {
                        PlaceShip(x, y, size, horizontal, EnemyShips);
                        placed = true;
                    }
                }
            }
        }

        private bool CanPlaceShip(int x, int y, int size, bool horizontal, int[,] field)
        {
            for (int i = 0; i < size; i++)
            {
                int X_check = horizontal ? x + i : x;
                int Y_check = horizontal ? y : y + i;
                if (X_check >= 10 || Y_check >= 10 || field[X_check, Y_check] != 0)
                {
                    return false;
                }
                for (int dx = -1; dx <= 1; dx++)
                {
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        // int X_check = horizontal ? x + dx : x;
                        //  int Y_check = horizontal ? y : y + dy;
                        int CheckX = X_check + dx;
                        int CheckY = Y_check + dy;
                        //
                        if (CheckX >= 0 && CheckX < 10 && CheckY >= 0 && CheckY < 10)
                        {
                            if (field[CheckX, CheckY] != 0) //Вне границы
                            {
                                return false;

                            }


                        }


                    }

                }
            }

            return true;
        }

        private void PlaceShip(int x, int y, int size, bool horizontal, int[,] field)
        {
            for (int i = 0; i < size; i++)
            {
                int setX = horizontal ? x + i : x;
                int setY = horizontal ? y : y + i;
                field[setX, setY] = 1;
            }
        }

        private void PlayerPlaceShip(object sender, EventArgs e)
        {
            //Index корабля
            //return
            if (currentShipIndex >= playerShipSizes.Length)
            {
                return;
            }
            Button clickedButton = sender as Button;
            string name = clickedButton.Name.Replace("button", "");
            int x = int.Parse(name[0].ToString());
            int y = int.Parse(name[1].ToString());


            CurrentShipCells.Add(new Point(x, y));
            clickedButton.BackColor = Color.LightBlue;
            Ships[x, y] = 1;

            if (CurrentShipCells.Count == playerShipSizes[currentShipIndex])
            {
                currentShipIndex++;
                CurrentShipCells.Clear();
            }
            if (currentShipIndex >= playerShipSizes.Length)
            {
                foreach (Button button in playerField)
                {
                    if (button != null)
                    {
                        button.Click -= PlayerPlaceShip;
                    }

                }
                foreach (Button button in enemyField)
                {
                    if (button != null)
                    {
                        button.Enabled = true;
                    }
                }
                StartGameTime = DateTime.Now;
                //  gameTimer = new Timer();
                //  gameTimer.Interval = 1000;
                // gameTimer.Tick += Timer_Tick;

                gameTimer.Start();
            }

        }
        //Метод для проверки победы
        private void WinCheck()
        {
            bool EnemyWin = true;
            bool PlayerWin = true;

            for (int x = 0; x < 10; x++)
            {
                for (int y = 0; y < 10; y++)
                {
                    //EnemyWin &= PlayerWin;
                    if (EnemyShips[x, y] == 1)
                    {
                        EnemyWin = false;
                        // gameTimer.Stop();
                    }
                    if (Ships[x, y] == 1)
                    {
                        PlayerWin = false;
                        // gameTimer.Stop();
                    }
                }
            }
            if (PlayerWin)
            {
                if (gameTimer != null)
                {

                    MessageBox.Show("Computer won! In " + elapTIme.Minutes + " min and " + elapTIme.Seconds + " seconds");
                    // bool saved = false;
                    // string Comb = "За " + elapTIme.Minutes + " минут и " + elapTIme.Seconds + " секунд";
                    // while(!saved)
                    //  {

                    // }
                    SaveResults("Computer", elapTIme.Minutes, elapTIme.Seconds);
                    gameTimer.Stop();
                }
                // MessageBox.Show("Комп выиграл! ");
                // gameTimer.Stop();
            }
            if (EnemyWin)
            {
                if (gameTimer != null)
                {


                    MessageBox.Show("The Player wins the hand! In " + elapTIme.Minutes + " min and " + elapTIme.Seconds + " sec");
                    AskName();
                    //SaveResults("Name", elapTIme.Minutes, elapTIme.Seconds);
                    //ВВести название игрока.
                    gameTimer.Stop();
                }
            }
        }
        //Таймер
        private void Timer_Tick(object sender, EventArgs e)
        {
            elapTIme = DateTime.Now - StartGameTime;
            Text = "Sea Battle - time: " + elapTIme.Minutes;
            Text += "\n" + elapTIme.Seconds;
            //  elapTIme = DateTime.Now - StartGameTime;
            Text = $"Sea Battle - time: {elapTIme.Minutes:D2}:{elapTIme.Seconds:D2}";

            //
            /*
              elapTIme = DateTime.Now - StartGameTime;
          Text = $"Морской Бой - Время: {elapTIme.Minutes:D2}:{elapTIme.Seconds:D2}";
             * */

        }

        /*
        private void SaveResults(string PlayerName, int MinutesTime, int SecTime)
        {
            string ResultPath = @"C:\VisualStudio_Projects_TXT\BoatResult.txt";
            string[] Lines = File.ReadAllLines(ResultPath);

            string result = PlayerName+ " закончил за " + MinutesTime +" и " + SecTime + " секунд!";
            File.AppendAllText(ResultPath, result + Environment.NewLine);
            //File.
        } */

        /*
        private bool SaveResults(string playerName, int minutes, int seconds)
        {
            string resultPath = @"C:\VisualStudio_Projects_TXT\BoatResult.txt";

            List<string> existingLines = new List<string>();
            if (File.Exists(resultPath))
            {
                existingLines = File.ReadAllLines(resultPath).ToList();
                bool NameExists = false;
                foreach (string line in existingLines)
                {
                    var parts = line.Split(' ');
                    if (parts.Length == 3 && parts[0].Trim().Equals(playerName, StringComparison.OrdinalIgnoreCase))
                    {
                        NameExists = true;
                        break;
                    }
                }
                if (NameExists)
                {
                    MessageBox.Show("Ник уже существует!!!");
                    return false;
                }
                string newResult = playerName + minutes + seconds;

                existingLines.Add(newResult);


                List<(string Line, int TotalSec)> rec = new List<(string Line, int TotalSec)>();
                foreach (string line in existingLines)
                {
                    var parts = line.Split(' ');
                    if (parts.Length != 3 || !int.TryParse(parts[1], out int m) || !int.TryParse(parts[2], out int s))
                    {
                        rec.Add((line, int.MaxValue));
                    }
                    else
                    {
                        int totalSec = m * 60 + s;
                        rec.Add((line, totalSec));
                    }
                }

                rec.Sort((a, b) => a.TotalSec.CompareTo(b.TotalSec));

                List<string> sortedRes = new List<string>();
                foreach (var record in rec)
                {
                    sortedRes.Add(record.Line);
                }
                File.WriteAllLines(resultPath, sortedRes);

            }
            return true;
        } */
        private bool SaveResults(string playerName, int minutes, int seconds)
        {
            string resultPath = @"C:\VisualStudio_Projects_TXT\BoatResult.txt";

            List<string> existingLines = new List<string>();
            if (File.Exists(resultPath))
            {
                existingLines = File.ReadAllLines(resultPath).ToList();
                foreach (string line in existingLines)
                {
                    var parts = line.Split(' ');
                    if (parts.Length >= 1 && parts[0].Trim().Equals(playerName, StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show("Nickname already exists!!!");
                        return false;
                    }
                }
            }

           
            string newResult = $"{playerName} {minutes}{":"}{seconds}";
            existingLines.Add(newResult);

           
            List<(string Line, int TotalSec)> records = new List<(string Line, int TotalSec)>();
            foreach (string line in existingLines)
            {
                var parts = line.Split(' ');
                if (parts.Length != 3 || !int.TryParse(parts[1], out int m) || !int.TryParse(parts[2], out int s))
                {
                    records.Add((line, int.MaxValue)); 
                }
                else
                {
                    int totalSec = m * 60 + s;
                    records.Add((line, totalSec));
                }
            }

            records.Sort((a, b) => a.TotalSec.CompareTo(b.TotalSec));

            List<string> sortedLines = records.Select(r => r.Line).ToList();
            File.WriteAllLines(resultPath, sortedLines);

            return true;
        }

        /*
        private void SaveResults(string playerName, int minutes, int seconds)
        {
            string resultPath = @"C:\VisualStudio_Projects_TXT\BoatResult.txt";
            List<string> lines = new List<string>();
            if (File.Exists(resultPath))
            {
                lines = File.ReadAllLines(resultPath).ToList();
            }

            Dictionary<string, TimeSpan> results = new Dictionary<string, TimeSpan>();

            foreach (string line in lines)
            {
              
                string[] parts = line.Split(' ');
                if (parts.Length >= 7)
                {
                    string name = parts[0];
                    if (int.TryParse(parts[3], out int m) && int.TryParse(parts[5], out int s))
                    {
                        TimeSpan time = new TimeSpan(0, m, s);
                        if (!results.ContainsKey(name) || time < results[name])
                        {
                            results[name] = time;
                        }
                    }
                }
            }

            //  текущий результат
            TimeSpan newTime = new TimeSpan(0, minutes, seconds);
            if (!results.ContainsKey(playerName) || newTime < results[playerName])
            {
                results[playerName] = newTime;
            }

            // Сортируем по времени (меньше — лучше)
            var sortedResults = results.OrderBy(r => r.Value);

            List<string> output = new List<string>();
            foreach (var result in sortedResults)
            {
                output.Add($"{result.Key} закончил за {result.Value.Minutes} и {result.Value.Seconds} секунд!");
            }

            File.WriteAllLines(resultPath, output);
        } */
        private void AskName()
        {
            string resultPath = @"C:\VisualStudio_Projects_TXT\BoatResult.txt";
            bool saved = false;

            // Считываем уже существующие имена
            HashSet<string> existingNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (File.Exists(resultPath))
            {
                foreach (string line in File.ReadAllLines(resultPath))
                {
                    var parts = line.Split(' ');
                    if (parts.Length >= 1)
                    {
                        existingNames.Add(parts[0].Trim());
                    }
                }
            }

            while (!saved)
            {
                NameFieldForm nameFieldForm = new NameFieldForm();
                if (nameFieldForm.ShowDialog() == DialogResult.OK)
                {
                    string input = nameFieldForm.PlayerName?.Trim();

                    if (string.IsNullOrWhiteSpace(input))
                    {
                        MessageBox.Show("The name cannot be empty.");
                        continue;
                    }

                    if (existingNames.Contains(input))
                    {
                        MessageBox.Show("This name already exists. Enter another one.");
                        continue;
                    }

                    
                    saved = SaveResults(input, elapTIme.Minutes, elapTIme.Seconds);
                }
                else
                {
                    break; // отменил ввод
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string resultPath = @"C:\VisualStudio_Projects_TXT\BoatResult.txt";
            var confirm = MessageBox.Show("Are you sure?", "Confirm", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.Yes)
            {
                File.WriteAllText(resultPath, string.Empty);
                MessageBox.Show("Done!");
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            SearchForm searchForm = new SearchForm();
            searchForm.ShowDialog();
        }
        //Сделать систему анти дубликата и сортировка по крутости скора  

        //Кнопка удаление результатов.
        // Поиск по имени и по диапазону резултаттов. Сначала поиск по имени. 

    }
}
