using System;
using System.IO;
using System.Threading;

namespace CarGame
{
    class Program
    {
        // Constants (so that their values cannot be changed)
        const int SCREEN_WIDTH = 90;    // whole area width
        const int SCREEN_HEIGHT = 26;
        const int WIN_WIDTH = 70;       // area where game is played
        const int LANE_WIDTH = 6;
        const int MAX_LANES = 5;
        const int BORDER_THICKNESS = 15;
        const int LANE_OFFSET = 1; 
        const int PLAY_AREA_START = (BORDER_THICKNESS + 2);

        // Global Variables
        static int[] enemyX = new int[3];  // x for column
        static int[] enemyY = new int[3];  // y for row
        static bool[] enemyFlag = new bool[3]; // check activeness of enemy

        static char[,] car = new char[4, 4] {
            { ' ', 'O', 'O', ' ' },
            { '+', '+', '+', '+' },
            { ' ', 'O', 'O', ' ' },
            { '+', '+', '+', '+' }
        };

        static int carPos; // x position of cars
        static int currentLane = 2; 
        static int score = 0;
        static int speed = 100;  // delay between frames
        static int health = 3;
        static Random rand = new Random();

        // Main Function
        static void Main(string[] args)
        {
            Console.CursorVisible = false; // hide blinking cursor
            
            // Adjust console size if supported (Windows)
            if (OperatingSystem.IsWindows())
            {
                try {
                    Console.WindowWidth = SCREEN_WIDTH;
                    Console.WindowHeight = SCREEN_HEIGHT + 1;
                    Console.BufferWidth = SCREEN_WIDTH;
                    Console.BufferHeight = SCREEN_HEIGHT + 1;
                } catch { } // Ignore if terminal doesn't support resizing
            }

            while (true)
            {
                Console.ResetColor(); // Default white
                Console.Clear();
                
                SetCursorPosition(10, 5);
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("==========================================");
                
                SetCursorPosition(10, 6);
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("-----------------");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("CAR GAME");
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("-----------------");
                
                SetCursorPosition(10, 7);
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("==========================================");
                
                SetCursorPosition(10, 9);
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine(" 1. START GAME");
                
                SetCursorPosition(10, 10);
                Console.WriteLine(" 2. INSTRUCTIONS");
                
                SetCursorPosition(10, 11);
                Console.WriteLine(" 3. QUIT");
                
                SetCursorPosition(10, 13);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("SELECT OPTION: ");
                
                ConsoleKeyInfo key = Console.ReadKey(true);
                char op = key.KeyChar;

                if (op == '1')
                    Play();
                else if (op == '2')
                    Instructions();
                else if (op == '3')
                    Environment.Exit(0);
            }
        }

        // Function Definitions

        static void SetCursorPosition(int x, int y)
        {
            // Protect against out-of-bounds cursor positions
            if (x >= 0 && y >= 0 && x < Console.BufferWidth && y < Console.BufferHeight)
            {
                Console.SetCursorPosition(x, y);
            }
        }

        static void DrawBorder()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            for (int i = 0; i < SCREEN_HEIGHT; i++)
            {
                // left border
                for (int j = 0; j < BORDER_THICKNESS; j++)
                {
                    SetCursorPosition(j, i);
                    Console.Write("▓"); // Equivalent to \xB2
                }
                // right border
                for (int j = 0; j < BORDER_THICKNESS; j++)
                {
                    SetCursorPosition(WIN_WIDTH - j, i);
                    Console.Write("▓"); 
                }
            }
        }

        static void DrawRoad(int offset)
        {
            Console.ForegroundColor = ConsoleColor.White;
            for (int i = 0; i < SCREEN_HEIGHT; i++)
            {
                for (int l = 1; l < MAX_LANES; l++)
                {
                    int x = PLAY_AREA_START + l * LANE_WIDTH;
                    SetCursorPosition(x, i);

                    if ((i + offset) % 4 != 0)
                    {
                        Console.Write("|");
                    }
                    else
                    {
                        Console.Write(" ");
                    }
                }
            }
        }

        static void UpdateScore()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            SetCursorPosition(WIN_WIDTH + 7, 5);
            Console.WriteLine("SCORE: " + score + "   "); // Spaces to clean up old digits
            
            Console.ForegroundColor = ConsoleColor.Cyan;
            SetCursorPosition(WIN_WIDTH + 7, 6);
            Console.WriteLine("SPEED: " + (200 - speed) + " km/h   ");
            
            Console.ForegroundColor = ConsoleColor.Red;
            SetCursorPosition(WIN_WIDTH + 7, 7);
            Console.Write("HEALTH: ");
            for (int i = 0; i < health; i++) Console.Write("O ");
            Console.WriteLine("  ");
        }

        static void GenEnemy(int ind)
        {
            int lane = rand.Next(0, MAX_LANES);
            enemyX[ind] = PLAY_AREA_START + lane * LANE_WIDTH + LANE_OFFSET;
        }

        static void DrawEnemy(int ind)
        {
            if (enemyFlag[ind])
            {
                Console.ForegroundColor = ConsoleColor.Magenta;
                SetCursorPosition(enemyX[ind], enemyY[ind]);
                Console.Write("****");
                SetCursorPosition(enemyX[ind], enemyY[ind] + 1);
                Console.Write(" ** ");
                SetCursorPosition(enemyX[ind], enemyY[ind] + 2);
                Console.Write("****");
                SetCursorPosition(enemyX[ind], enemyY[ind] + 3);
                Console.Write(" ** ");
            }
        }

        static void EraseEnemy(int ind)
        {
            if (enemyFlag[ind])
            {
                SetCursorPosition(enemyX[ind], enemyY[ind]);
                Console.Write("    ");
                SetCursorPosition(enemyX[ind], enemyY[ind] + 1);
                Console.Write("    ");
                SetCursorPosition(enemyX[ind], enemyY[ind] + 2);
                Console.Write("    ");
                SetCursorPosition(enemyX[ind], enemyY[ind] + 3);
                Console.Write("    ");
            }
        }

        static void ResetEnemy(int ind)
        {
            EraseEnemy(ind);
            enemyY[ind] = 1;
            GenEnemy(ind);
        }

        static void DrawCar()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    if (car[i, j] != ' ')
                    {
                        SetCursorPosition(j + carPos, i + 22);
                        Console.Write(car[i, j]);
                    }
                }
            }
        }

        static void EraseCar()
        {
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    if (car[i, j] != ' ')
                    {
                        SetCursorPosition(j + carPos, i + 22);
                        Console.Write(" ");
                    }
                }
            }
        }

        static int Collision()
        {
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    if (car[i, j] != ' ')
                    {
                        for (int k = 0; k < 3; k++)
                        {
                            if (enemyFlag[k])
                            {
                                int currentCarX = j + carPos;
                                int currentCarY = i + 22;
                                
                                // Direct collision detection checking boundaries, removing 
                                // the need for Windows-specific ReadConsoleOutputCharacter API.
                                if (currentCarX >= enemyX[k] && currentCarX < enemyX[k] + 4 &&
                                    currentCarY >= enemyY[k] && currentCarY < enemyY[k] + 4)
                                {
                                    return k;
                                }
                            }
                        }
                    }
                }
            }
            return -1;
        }

        static void GameOver()
        {
            Console.ResetColor();
            Console.Clear();
            int highscore = GetHighScore();
            Console.WriteLine();
            
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\t\t--------------------------------------------------------------");
            
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write("\t\t---------------------------");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("GAME OVER");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("--------------------------");
            
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\t\t--------------------------------------------------------------");
            
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\t\t Final Score: " + score);
            Console.WriteLine("\t\t High Score : " + highscore);
            Console.WriteLine();
            
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\t\tPRESS ANY KEY TO RETURN TO MENU");
            Console.ReadKey(true);
        }

        static void Instructions()
        {
            Console.ResetColor();
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("------------------INSTRUCTIONS-----------------------");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Avoid cars by moving left or right.");
            Console.WriteLine("Press 'a' or LEFT ARROW to move left.");
            Console.WriteLine("Press 'd' or RIGHT ARROW to move right.");
            Console.WriteLine("Press 'escape' to exit the game.");
            Console.WriteLine("You have 3 Lives.");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Press 'ANY KEY' to go back to menu.");
            Console.ReadKey(true);
        }

        static void Play()
        {
            currentLane = 2;
            carPos = PLAY_AREA_START + currentLane * LANE_WIDTH + LANE_OFFSET;
            score = 0;
            speed = 100;
            health = 3;
            
            enemyFlag[0] = true;
            enemyFlag[1] = false;
            enemyFlag[2] = false; 
            enemyY[0] = enemyY[1] = enemyY[2] = 1;
            
            int roadAnimation = 0;

            Console.Clear();
            DrawBorder();
            UpdateScore();
            GenEnemy(0);
            GenEnemy(1);
            GenEnemy(2);

            SetCursorPosition(WIN_WIDTH + 7, 2);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("CAR GAME");
            
            SetCursorPosition(WIN_WIDTH + 6, 4);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("---------------");
            
            SetCursorPosition(WIN_WIDTH + 5, 8);
            Console.WriteLine("---------------");
            
            SetCursorPosition(WIN_WIDTH + 7, 12);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(" CONTROL");
            
            SetCursorPosition(WIN_WIDTH + 7, 13);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("---------------");
            
            SetCursorPosition(WIN_WIDTH + 2, 14);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(" A / < --- LEFT");
            
            SetCursorPosition(WIN_WIDTH + 2, 15);
            Console.WriteLine(" D / > --- RIGHT");

            SetCursorPosition(18, 5);
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(" Press any key to start");
            Console.ReadKey(true);
            SetCursorPosition(18, 5);
            Console.Write("                       ");

            while (true)
            {
                if (Console.KeyAvailable)
                {
                    ConsoleKeyInfo key = Console.ReadKey(true);
                    char ch = key.KeyChar;
                    
                    if ((ch == 'a' || ch == 'A' || key.Key == ConsoleKey.LeftArrow) && currentLane > 0)
                    {
                        EraseCar();
                        currentLane--;
                        carPos = PLAY_AREA_START + currentLane * LANE_WIDTH + LANE_OFFSET;
                    }
                    if ((ch == 'd' || ch == 'D' || key.Key == ConsoleKey.RightArrow) && currentLane < MAX_LANES - 1)
                    {
                        EraseCar();
                        currentLane++;
                        carPos = PLAY_AREA_START + currentLane * LANE_WIDTH + LANE_OFFSET;
                    }
                    if (key.Key == ConsoleKey.Escape)
                    {
                        break;
                    }
                }

                DrawEnemy(0);
                DrawEnemy(1);
                DrawEnemy(2);
                
                int collisionIndex = Collision();
                if (collisionIndex != -1)
                {
                    health--;
                    UpdateScore();
                    ResetEnemy(collisionIndex); 

                    if (health <= 0)
                    {
                        SaveHighScore(score);
                        Thread.Sleep(500);
                        GameOver();
                        return;
                    }
                }

                DrawCar();
                DrawRoad(roadAnimation);
                
                roadAnimation++;
                if (roadAnimation > 3) roadAnimation = 0;

                Thread.Sleep(speed);
                
                EraseCar();
                EraseEnemy(0);
                EraseEnemy(1);
                EraseEnemy(2);

                if (enemyY[0] == 10 && !enemyFlag[1]) enemyFlag[1] = true;
                if (enemyY[1] == 10 && !enemyFlag[2]) enemyFlag[2] = true;
                if (enemyY[2] == 10 && !enemyFlag[0]) enemyFlag[0] = true;

                if (enemyFlag[0]) enemyY[0]++;
                if (enemyFlag[1]) enemyY[1]++;
                if (enemyFlag[2]) enemyY[2]++;

                if (enemyY[0] > SCREEN_HEIGHT - 4)
                {
                    ResetEnemy(0);
                    score++;
                    UpdateScore();
                    if (score % 5 == 0 && speed > 20) speed -= 3;
                }
                if (enemyY[1] > SCREEN_HEIGHT - 4)
                {
                    ResetEnemy(1);
                    score++;
                    UpdateScore();
                    if (score % 5 == 0 && speed > 20) speed -= 3;
                }
                if (enemyY[2] > SCREEN_HEIGHT - 4)
                {
                    ResetEnemy(2);
                    score++;
                    UpdateScore();
                    if (score % 5 == 0 && speed > 20) speed -= 3;
                }
            }
        }

        static int GetHighScore()
        {
            int hs = 0;
            if (File.Exists("highscore.txt"))
            {
                try
                {
                    string content = File.ReadAllText("highscore.txt");
                    if (int.TryParse(content.Trim(), out int val))
                    {
                        hs = val;
                    }
                }
                catch { } // Ignore read errors gracefully
            }
            return hs;
        }

        static void SaveHighScore(int s)
        {
            int hs = GetHighScore();
            if (s > hs)
            {
                try
                {
                    File.WriteAllText("highscore.txt", s.ToString());
                }
                catch { } // Ignore write errors gracefully
            }
        }
    }
}
