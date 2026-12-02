namespace Presouvacka
{
    public partial class Form1 : Form
    {
        private const int CellSize = 82;

        private readonly BoardShuffler _shuffler = new();
        private readonly Button[,] _buttons = new Button[Board.DefaultSize, Board.DefaultSize];
        private Board _board = new();
        private int _moves;

        public Form1()
        {
            InitializeComponent();
            CreateButtons();
            newGameButton.Click += (s, e) => StartNewGame();
            StartNewGame();
        }

        // Vytvoří 4x4 tlačítek v panelu
        private void CreateButtons()
        {
            for (int row = 0; row < Board.DefaultSize; row++)
            {
                for (int col = 0; col < Board.DefaultSize; col++)
                {
                    var button = new Button
                    {
                        Location = new Point(col * CellSize, row * CellSize),
                        Size = new Size(CellSize - 4, CellSize - 4),
                        Font = new Font("Segoe UI", 20, FontStyle.Bold),
                        Tag = new Position(row, col),
                        TabStop = false
                    };
                    button.Click += TileButton_Click;

                    _buttons[row, col] = button;
                    boardPanel.Controls.Add(button);
                }
            }
        }

        private void StartNewGame()
        {
            _board = _shuffler.CreateShuffledBoard();
            _moves = 0;
            RefreshView();
        }

        // Klik myší na kámen
        private void TileButton_Click(object? sender, EventArgs e)
        {
            if (sender is Button { Tag: Position position })
                AfterMove(_board.TryMoveTile(position));
        }

        // Klávesnice: šipky nebo WASD
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            Direction? direction = keyData switch
            {
                Keys.Up or Keys.W => Direction.Up,
                Keys.Down or Keys.S => Direction.Down,
                Keys.Left or Keys.A => Direction.Left,
                Keys.Right or Keys.D => Direction.Right,
                _ => null
            };

            if (direction is null)
                return base.ProcessCmdKey(ref msg, keyData);

            AfterMove(_board.TryMove(direction.Value));
            return true;
        }

        private void AfterMove(bool moved)
        {
            if (!moved)
                return; // neplatný tah se prostě ignoruje

            _moves++;
            RefreshView();

            if (_board.IsSolved)
                MessageBox.Show($"Složeno na {_moves} tahů!", "Výhra");
        }

        // Překreslí desku podle aktuálního stavu
        private void RefreshView()
        {
            for (int row = 0; row < _board.Size; row++)
            {
                for (int col = 0; col < _board.Size; col++)
                {
                    Tile tile = _board.GetTile(row, col);
                    _buttons[row, col].Text = tile.ToString();
                    _buttons[row, col].Visible = !tile.IsEmpty;
                }
            }

            movesLabel.Text = $"Tahy: {_moves}";
        }
    }
}
