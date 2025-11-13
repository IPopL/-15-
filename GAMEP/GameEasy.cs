using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GAMEP
{
    public partial class GameEasy : Form
    {
        private Button[,] tiles = new Button[4, 4];
        private int emptyRow = 3, emptyCol = 3;
        private const int tileSize = 80;
        private const int margin = 5;
        private int moveCount = 0;
        private Label label1;

        public GameEasy()
        {
            InitializeComponent();
            InitGame();
        }

        private void InitGame()
        {
            this.Text = "Пятнашки - Легкий уровень";

            // Если label1 уже есть (например, после перезапуска), удалим его
            var existingLabel = this.Controls.Find("label1", true).FirstOrDefault();
            if (existingLabel != null)
                this.Controls.Remove(existingLabel);

            label1 = new Label();
            label1.Name = "label1";
            label1.Text = "Ходы: 0";
            label1.Font = new Font("Tahoma", 12, FontStyle.Bold);
            label1.AutoSize = true;
            label1.Top = margin;
            label1.Left = margin;
            this.Controls.Add(label1);

            int offsetY = label1.Bottom + margin;

            // Удаляем старые кнопки плиток, если есть (например при рестарте)
            foreach (var c in this.Controls.OfType<Button>().ToList())
            {
                this.Controls.Remove(c);
            }

            int num = 1;

            for (int row = 0; row < 4; row++)
            {
                for (int col = 0; col < 4; col++)
                {
                    Button tile = new Button();
                    tile.Font = new Font("Tahoma", 18, FontStyle.Bold);
                    tile.Width = tile.Height = tileSize;
                    tile.Left = col * (tileSize + margin) + margin;
                    tile.Top = row * (tileSize + margin) + offsetY;
                    tile.Click += Tile_Click;

                    if (num <= 15)
                    {
                        tile.Text = num.ToString();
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
                    num++;
                }
            }

            moveCount = 0;
            UpdateMoveCountLabel();

            ShuffleTiles();
        }

        private void UpdateMoveCountLabel()
        {
            if (label1 != null)
            {
                label1.Text = $"Ходы: {moveCount}";
            }
        }

        private void Tile_Click(object sender, EventArgs e)
        {
            Button clicked = sender as Button;

            if (clicked == null || clicked.Text == "")
                return;

            int row = 0, col = 0;

            // Найти позицию нажатой кнопки
            for (int r = 0; r < 4; r++)
            {
                for (int c = 0; c < 4; c++)
                {
                    if (tiles[r, c] == clicked)
                    {
                        row = r;
                        col = c;
                    }
                }
            }

            // Проверка на соседство с пустой ячейкой
            if ((Math.Abs(row - emptyRow) == 1 && col == emptyCol) ||
                (Math.Abs(col - emptyCol) == 1 && row == emptyRow))
            {
                SwapTiles(row, col, emptyRow, emptyCol);
                emptyRow = row;
                emptyCol = col;
                moveCount++;
                UpdateMoveCountLabel();

                if (IsGameWon())
                {
                    var result = MessageBox.Show(
                        $"Поздравляем! Вы выиграли за {moveCount} ходов!\n\nНачать заново - Да\nВ меню - Нет",
                        "Победа",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        InitGame();  // Перезапускаем игру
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

        private bool IsGameWon()
        {
            int expected = 1;
            for (int r = 0; r < 4; r++)
                for (int c = 0; c < 4; c++)
                {
                    if (r == 3 && c == 3) return tiles[r, c].Text == "";
                    if (tiles[r, c].Text != expected.ToString()) return false;
                    expected++;
                }
            return true;
        }

        private void GameEasy_Load(object sender, EventArgs e)
        {

        }

        private void ShuffleTiles()
        {
            Random rand = new Random();
            for (int i = 0; i < 100; i++)
            {
                var moves = new[]
                {
                    new Point(emptyRow - 1, emptyCol),
                    new Point(emptyRow + 1, emptyCol),
                    new Point(emptyRow, emptyCol - 1),
                    new Point(emptyRow, emptyCol + 1)
                };

                var valid = moves.Where(p => p.X >= 0 && p.X < 4 && p.Y >= 0 && p.Y < 4).ToArray();
                var move = valid[rand.Next(valid.Length)];

                SwapTiles(emptyRow, emptyCol, move.X, move.Y);
                emptyRow = move.X;
                emptyCol = move.Y;
            }
        }
    }
}
