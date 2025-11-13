using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GAMEP
{
    public partial class GameHard : Form
    {
        private Button[,] tiles = new Button[5, 5];
        private int emptyRow = 4, emptyCol = 4;
        private const int tileSize = 70;
        private const int margin = 5;
        private int moveCount = 0;
        private Label labelMoves;
        private Label timerLabel;
        private Timer gameTimer;
        private TimeSpan timeLeft = TimeSpan.FromMinutes(15);

        public GameHard()
        {
            InitializeComponent();
            InitGame();
        }

        private void InitGame()
        {
            this.Text = "Пятнашки - Сложный уровень";
            this.Controls.Clear();

            moveCount = 0;
            emptyRow = 4;
            emptyCol = 4;
            timeLeft = TimeSpan.FromMinutes(15);

            labelMoves = new Label();
            labelMoves.Font = new Font("Tahoma", 11, FontStyle.Bold);
            labelMoves.Text = "Ходы: 0";
            labelMoves.Left = margin;
            labelMoves.Top = margin;
            labelMoves.AutoSize = true;
            this.Controls.Add(labelMoves);

            timerLabel = new Label();
            timerLabel.Font = new Font("Tahoma", 11, FontStyle.Bold);
            timerLabel.Text = "Осталось: 15:00";
            timerLabel.Left = 120;
            timerLabel.Top = margin;
            timerLabel.AutoSize = true;
            this.Controls.Add(timerLabel);

            int offsetY = labelMoves.Bottom + margin;

            for (int row = 0; row < 5; row++)
            {
                for (int col = 0; col < 5; col++)
                {
                    Button tile = new Button();
                    tile.Font = new Font("Tahoma", 14, FontStyle.Bold);
                    tile.Width = tile.Height = tileSize;
                    tile.Left = col * (tileSize + margin) + margin;
                    tile.Top = row * (tileSize + margin) + offsetY;
                    tile.Click += Tile_Click;

                    int number = row * 5 + col + 1;
                    if (number <= 24)
                    {
                        tile.Text = number.ToString();
                        tile.BackColor = Color.LightSteelBlue;
                    }
                    else
                    {
                        tile.Text = "";
                        emptyRow = row;
                        emptyCol = col;
                    }

                    tiles[row, col] = tile;
                    this.Controls.Add(tile);
                }
            }

            ShuffleTiles();
            StartTimer();
        }

        private void StartTimer()
        {
            gameTimer = new Timer();
            gameTimer.Interval = 1000;
            gameTimer.Tick += GameTimer_Tick;
            gameTimer.Start();
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            timeLeft = timeLeft.Subtract(TimeSpan.FromSeconds(1));
            timerLabel.Text = $"Осталось: {timeLeft:mm\\:ss}";

            if (timeLeft.TotalSeconds <= 0)
            {
                gameTimer.Stop();
                MessageBox.Show("Время вышло! Вы проиграли.", "Поражение", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                
                this.Close();
            }
        }

        private void UpdateMoveLabel()
        {
            labelMoves.Text = $"Ходы: {moveCount}";
        }

        private void Tile_Click(object sender, EventArgs e)
        {
            Button clicked = sender as Button;
            if (clicked == null || clicked.Text == "")
                return;

            int row = 0, col = 0;
            for (int r = 0; r < 5; r++)
            {
                for (int c = 0; c < 5; c++)
                {
                    if (tiles[r, c] == clicked)
                    {
                        row = r;
                        col = c;
                        break;
                    }
                }
            }

            bool moved = false;

            if (row == emptyRow)
            {
                int step = col < emptyCol ? 1 : -1;
                for (int c = emptyCol; c != col; c -= step)
                {
                    SwapTiles(row, c, row, c - step);
                }
                emptyCol = col;
                moved = true;
            }
            else if (col == emptyCol)
            {
                int step = row < emptyRow ? 1 : -1;
                for (int r = emptyRow; r != row; r -= step)
                {
                    SwapTiles(r, col, r - step, col);
                }
                emptyRow = row;
                moved = true;
            }

            if (moved)
            {
                moveCount++;
                UpdateMoveLabel();

                if (IsGameWon())
                {
                    gameTimer.Stop();
                    var result = MessageBox.Show(
                        $"Поздравляем! Вы выиграли за {moveCount} ходов!\n\nНачать заново — Да\nВ меню — Нет",
                        "Победа",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Information);

                    if (result == DialogResult.Yes)
                    {
                        InitGame();
                    }
                    else
                    {
                        Menu menu = new Menu();
                        menu.Show(this);
                        this.Close();
                    }
                }
            }
        }

        private void SwapTiles(int r1, int c1, int r2, int c2)
        {
            string temp = tiles[r1, c1].Text;
            tiles[r1, c1].Text = tiles[r2, c2].Text;
            tiles[r2, c2].Text = temp;
        }

        private void ShuffleTiles()
        {
            Random rand = new Random();
            for (int i = 0; i < 150; i++)
            {
                var moves = new[]
                {
                    new Point(emptyRow - 1, emptyCol),
                    new Point(emptyRow + 1, emptyCol),
                    new Point(emptyRow, emptyCol - 1),
                    new Point(emptyRow, emptyCol + 1)
                };

                var valid = moves.Where(p => p.X >= 0 && p.X < 5 && p.Y >= 0 && p.Y < 5).ToArray();
                var move = valid[rand.Next(valid.Length)];

                SwapTiles(emptyRow, emptyCol, move.X, move.Y);
                emptyRow = move.X;
                emptyCol = move.Y;
            }
        }

        private bool IsGameWon()
        {
            int expected = 1;
            for (int r = 0; r < 5; r++)
            {
                for (int c = 0; c < 5; c++)
                {
                    if (r == 4 && c == 4) return tiles[r, c].Text == "";
                    if (tiles[r, c].Text != expected.ToString()) return false;
                    expected++;
                }
            }
            return true;
        }

        private void GameHard_Load(object sender, EventArgs e) { }
    }
}
