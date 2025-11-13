using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace SnakeGame
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.CursorVisible = false;
            var game = new SnakeGame();
            game.Run();
        }
    }

    enum Direction { Up, Down, Left, Right }
    enum Difficulty { Easy, Medium, Hard }

    class SnakeGame
    {
        private const int Width = 40;
        private const int Height = 20;
        private int score = 0;
        private Direction currentDirection = Direction.Right;
        private LinkedList<Position> snake = new LinkedList<Position>();
        private Position food;
        private Random random = new Random();
        private bool gameOver = false;
        private Difficulty difficulty;
        private int speed;

        public void Run()
        {
            SelectDifficulty();
            InitializeGame();
            GameLoop();
        }

        private void SelectDifficulty()
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║          SNAKE GAME                    ║");
            Console.WriteLine("╚════════════════════════════════════════╝");
            Console.WriteLine();
            Console.WriteLine("Select Difficulty:");
            Console.WriteLine("1. Easy   (Slow speed)");
            Console.WriteLine("2. Medium (Normal speed)");
            Console.WriteLine("3. Hard   (Fast speed)");
            Console.WriteLine();
            Console.Write("Enter your choice (1-3): ");

            while (true)
            {
                var key = Console.ReadKey(true).KeyChar;
                switch (key)
                {
                    case '1':
                        difficulty = Difficulty.Easy;
                        speed = 150;
                        return;
                    case '2':
                        difficulty = Difficulty.Medium;
                        speed = 100;
                        return;
                    case '3':
                        difficulty = Difficulty.Hard;
                        speed = 50;
                        return;
                }
            }
        }

        private void InitializeGame()
        {
            Console.Clear();
            snake.Clear();
            snake.AddFirst(new Position(Width / 2, Height / 2));
            snake.AddFirst(new Position(Width / 2 + 1, Height / 2));
            snake.AddFirst(new Position(Width / 2 + 2, Height / 2));
            currentDirection = Direction.Right;
            score = 0;
            gameOver = false;
            GenerateFood();
            DrawBorder();
        }

        private void GameLoop()
        {
            DateTime lastUpdate = DateTime.Now;

            while (!gameOver)
            {
                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true).Key;
                    ChangeDirection(key);
                }

                if ((DateTime.Now - lastUpdate).TotalMilliseconds >= speed)
                {
                    Update();
                    Draw();
                    lastUpdate = DateTime.Now;
                }

                Thread.Sleep(10);
            }

            GameOver();
        }

        private void ChangeDirection(ConsoleKey key)
        {
            switch (key)
            {
                case ConsoleKey.UpArrow:
                    if (currentDirection != Direction.Down)
                        currentDirection = Direction.Up;
                    break;
                case ConsoleKey.DownArrow:
                    if (currentDirection != Direction.Up)
                        currentDirection = Direction.Down;
                    break;
                case ConsoleKey.LeftArrow:
                    if (currentDirection != Direction.Right)
                        currentDirection = Direction.Left;
                    break;
                case ConsoleKey.RightArrow:
                    if (currentDirection != Direction.Left)
                        currentDirection = Direction.Right;
                    break;
            }
        }

        private void Update()
        {
            var head = snake.First.Value;
            Position newHead = currentDirection switch
            {
                Direction.Up => new Position(head.X, head.Y - 1),
                Direction.Down => new Position(head.X, head.Y + 1),
                Direction.Left => new Position(head.X - 1, head.Y),
                Direction.Right => new Position(head.X + 1, head.Y),
                _ => head
            };

            // Check collision with walls
            if (newHead.X <= 0 || newHead.X >= Width - 1 || newHead.Y <= 0 || newHead.Y >= Height - 1)
            {
                gameOver = true;
                return;
            }

            // Check collision with self
            if (snake.Any(s => s.X == newHead.X && s.Y == newHead.Y))
            {
                gameOver = true;
                return;
            }

            snake.AddFirst(newHead);

            // Check if food is eaten
            if (newHead.X == food.X && newHead.Y == food.Y)
            {
                score += 10;
                GenerateFood();
            }
            else
            {
                snake.RemoveLast();
            }
        }

        private void Draw()
        {
            // Draw snake
            foreach (var segment in snake)
            {
                Console.SetCursorPosition(segment.X, segment.Y);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("█");
            }

            // Draw food
            Console.SetCursorPosition(food.X, food.Y);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("●");

            // Draw score and difficulty
            Console.ForegroundColor = ConsoleColor.White;
            Console.SetCursorPosition(Width + 3, 2);
            Console.Write($"Score: {score}     ");
            Console.SetCursorPosition(Width + 3, 4);
            Console.Write($"Difficulty: {difficulty}");
            Console.SetCursorPosition(Width + 3, 6);
            Console.Write($"Length: {snake.Count}");

            Console.ResetColor();
        }

        private void DrawBorder()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            
            // Top and bottom borders
            for (int x = 0; x < Width; x++)
            {
                Console.SetCursorPosition(x, 0);
                Console.Write("═");
                Console.SetCursorPosition(x, Height - 1);
                Console.Write("═");
            }

            // Left and right borders
            for (int y = 0; y < Height; y++)
            {
                Console.SetCursorPosition(0, y);
                Console.Write("║");
                Console.SetCursorPosition(Width - 1, y);
                Console.Write("║");
            }

            // Corners
            Console.SetCursorPosition(0, 0);
            Console.Write("╔");
            Console.SetCursorPosition(Width - 1, 0);
            Console.Write("╗");
            Console.SetCursorPosition(0, Height - 1);
            Console.Write("╚");
            Console.SetCursorPosition(Width - 1, Height - 1);
            Console.Write("╝");

            Console.ResetColor();
        }

        private void GenerateFood()
        {
            do
            {
                food = new Position(random.Next(1, Width - 1), random.Next(1, Height - 1));
            } while (snake.Any(s => s.X == food.X && s.Y == food.Y));
        }

        private void GameOver()
        {
            Console.SetCursorPosition(Width / 2 - 8, Height / 2 - 2);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("╔═══════════════╗");
            Console.SetCursorPosition(Width / 2 - 8, Height / 2 - 1);
            Console.Write("║  GAME OVER!   ║");
            Console.SetCursorPosition(Width / 2 - 8, Height / 2);
            Console.Write($"║  Score: {score,-6}║");
            Console.SetCursorPosition(Width / 2 - 8, Height / 2 + 1);
            Console.Write("╚═══════════════╝");
            Console.ResetColor();

            Console.SetCursorPosition(Width / 2 - 15, Height / 2 + 3);
            Console.Write("Press R to restart or Q to quit");

            while (true)
            {
                var key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.R)
                {
                    Run();
                    return;
                }
                else if (key == ConsoleKey.Q)
                {
                    Console.Clear();
                    Console.CursorVisible = true;
                    Environment.Exit(0);
                }
            }
        }
    }

    struct Position
    {
        public int X { get; }
        public int Y { get; }

        public Position(int x, int y)
        {
            X = x;
            Y = y;
        }
    }
}
