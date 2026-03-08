
using System;      // Used for writing to and reading from the console
using System.IO;     // Used for reading and writing files (like highscore.txt)
using System.Threading; // Used for pausing the game (Thread.Sleep)

namespace CarGame
{
    class Program
    {
        //
        const int SCREEN_WIDTH = 90;    // The total width of the whole console window
        const int SCREEN_HEIGHT = 26;   // The total height of the console window
        const int WIN_WIDTH = 70;       // The width of the area where the game is actually played
        const int LANE_WIDTH = 6;       // The width of each lane on the road
        const int MAX_LANES = 5;        // The maximum number of lanes on the road
        const int BORDER_THICKNESS = 15; // How thick the green borders are on the sides
        const int LANE_OFFSET = 1;      // Helps center cars inside the lanes
        const int PLAY_AREA_START = (BORDER_THICKNESS + 2); // Where the playable road starts on the left




        static int[] enemyX = new int[3];
        static int[] enemyY = new int[3];
        static bool[] enemyFlag = new bool[3];

        static char[,] car = new char[4, 4] {
            { ' ', 'O', 'O', ' ' },
            { '+', '+', '+', '+' },
            { ' ', 'O', 'O', ' ' },
            { '+', '+', '+', '+' }
        };

        // Variables for the player
        static int carPos;       // The current horizontal (left/right) position of the player's car
        static int currentLane = 2; // The lane the player is currently in (starts in the middle lane, 0 to 4)

        // Game stats
        static int score = 0;    // The player's current score
        static int speed = 100;  // How fast the game 
        static int health = 3;   // How many lives the player has left

        // A random number generator to spawn enemies in random lanes
        static Random rand = new Random();

        // =========================================================
        // MAIN FUNCTION
        // This is where the program starts running.
        // =========================================================
        static void Main(string[] args)
        {
            // Hide the blinking cursor so it doesn't look messy
            Console.CursorVisible = false;

            // Try to make the console window the right size for the game
            // We use try-catch so the program doesn't crash if the console can't be resized
            try
            {
                // Check if we are running on Windows, because resizing works best on Windows
                if (Environment.OSVersion.Platform == PlatformID.Win32NT)
                {
                    Console.WindowWidth = SCREEN_WIDTH;
                    Console.WindowHeight = SCREEN_HEIGHT + 1;
                    Console.BufferWidth = SCREEN_WIDTH;
                    Console.BufferHeight = SCREEN_HEIGHT + 1;
                }
            }
            catch
            {
                // Ignore any resizing errors silently
            }

            // This is the Main Menu loop. It keeps running until the player quits.
            while (true)
            {
                // Reset colors to default and clear the screen
                Console.ResetColor();
                Console.Clear();

                // Draw the main menu title and options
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

                // Wait for the player to press a key to select an option
                ConsoleKeyInfo key = Console.ReadKey(true);
                char op = key.KeyChar;

                // Check which key the player pressed
                if (op == '1')
                {
                    Play(); // Start the game
                }
                else if (op == '2')
                {
                    Instructions(); // Show instructions
                }
                else if (op == '3')
                {
                    Environment.Exit(0); // Close the program
                }
            }
        }



        static void SetCursorPosition(int x, int y)
        {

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
                // Draw the left border
                for (int j = 0; j < BORDER_THICKNESS; j++)
                {
                    SetCursorPosition(j, i);
                    Console.Write("▓");
                }

                // Draw the right border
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

            // Loop through every row on the screen
            for (int i = 0; i < SCREEN_HEIGHT; i++)
            {

                for (int l = 1; l < MAX_LANES; l++)
                {
                    // Calculate exactly where the line should go
                    int x = PLAY_AREA_START + l * LANE_WIDTH;
                    SetCursorPosition(x, i);

                    //  make the road look like its moving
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
            // Print Score
            Console.ForegroundColor = ConsoleColor.Yellow;
            SetCursorPosition(WIN_WIDTH + 7, 5);
            Console.WriteLine("SCORE: " + score + "   ");

            // Print Speed
            Console.ForegroundColor = ConsoleColor.Cyan;
            SetCursorPosition(WIN_WIDTH + 7, 6);
            Console.WriteLine("SPEED: " + (200 - speed) + " km/h   ");

            // Print Health
            Console.ForegroundColor = ConsoleColor.Red;
            SetCursorPosition(WIN_WIDTH + 7, 7);
            Console.Write("HEALTH: ");
            for (int i = 0; i < health; i++)
            {
                Console.Write("O ");
            }
            Console.WriteLine("  ");
        }

        // Spawns an enemy car in a random lane at the top of the screen
        static void GenEnemy(int ind)
        {
            // Pick a random lane from 0 to 4
            int lane = rand.Next(0, MAX_LANES);

            // Calculate  horizontal position 
            enemyX[ind] = PLAY_AREA_START + lane * LANE_WIDTH + LANE_OFFSET;
        }

        // Draws an enemy car on the screen
        static void DrawEnemy(int ind)
        {

            if (enemyFlag[ind])
            {
                Console.ForegroundColor = ConsoleColor.Magenta;

                //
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
                // erase the enemy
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

        // Moves the enemy back to the top of the screen in a new random lane
        static void ResetEnemy(int ind)
        {
            EraseEnemy(ind);
            enemyY[ind] = 1;       // Move it to the top 
            GenEnemy(ind);         // Pick a new random lane
        }

        // Draws the player's car block by block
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

        // Erases the player's car from the screen
        static void EraseCar()
        {
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    if (car[i, j] != ' ')
                    {
                        // Print an empty space over the car's position
                        SetCursorPosition(j + carPos, i + 22);
                        Console.Write(" ");
                    }
                }
            }
        }

        // Checks if the player's car has hit any enemy car
        static int Collision()
        {
            //
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    if (car[i, j] != ' ')
                    {
                        // Compare the player's position to all 3 enemy positions
                        for (int k = 0; k < 3; k++)
                        {
                            if (enemyFlag[k])
                            {
                                int currentCarX = j + carPos; // Player's horizontal position
                                int currentCarY = i + 22;     // Player's vertical position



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
            return -1; // Return -1 if no collision happened
        }

        // Shows the Game Over screen
        static void GameOver()
        {
            Console.ResetColor();
            Console.Clear(); // Clear everything


            int highscore = GetHighScore();
            Console.WriteLine();

            //  Game Over banner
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

        // Shows instructions on how to play
        static void Instructions()
        {
            Console.ResetColor();
            Console.Clear(); // Clear the screen

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("------------------INSTRUCTIONS-----------------------");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Avoid cars by moving left or right.");
            Console.WriteLine("Press 'A' or LEFT ARROW to move left.");
            Console.WriteLine("Press 'D' or RIGHT ARROW to move right.");
            Console.WriteLine("Press 'ESCAPE' to exit the game while playing.");
            Console.WriteLine("You have 3 Lives in total.");

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\nPress 'ANY KEY' to go back to the menu.");

            // Wait for user to press a key before leaving
            Console.ReadKey(true);
        }

        // main loop where game works
        static void Play()
        {
            // 1. Reset game variables when a new game starts
            currentLane = 2; // Start in the middle lane
            carPos = PLAY_AREA_START + currentLane * LANE_WIDTH + LANE_OFFSET;
            score = 0;       // Starting score
            speed = 100;     // Starting speed (higher number = slower)
            health = 3;      // Starting health

            // 2. Set up the 3 enemies
            enemyFlag[0] = true;  // Enemy 1 starts falling 
            enemyFlag[1] = false; // Enemy 2 waits
            enemyFlag[2] = false; // Enemy 3 waits

            enemyY[0] = 1; // Put all enemies at the top of the screen
            enemyY[1] = 1;
            enemyY[2] = 1;

            int roadAnimation = 0;

            // 3. Prepare the game screen layout
            Console.Clear();
            DrawBorder();
            UpdateScore();

            //  Assign random lanes to each enemy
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
                bool exitGame = false;



                while (Console.KeyAvailable)
                {
                    ConsoleKeyInfo key = Console.ReadKey(true);
                    char ch = key.KeyChar;

                    // Move Left If pressing A or LeftArrow
                    if ((ch == 'a' || ch == 'A' || key.Key == ConsoleKey.LeftArrow) && currentLane > 0)
                    {
                        EraseCar(); // Erase old position
                        currentLane--; // Move to the left lane
                        carPos = PLAY_AREA_START + currentLane * LANE_WIDTH + LANE_OFFSET; // Calculate new position
                    }
                    // Move Right If pressing D or RightArrow
                    if ((ch == 'd' || ch == 'D' || key.Key == ConsoleKey.RightArrow) && currentLane < MAX_LANES - 1)
                    {
                        EraseCar(); // Erase old position
                        currentLane++; // Move to the right lane
                        carPos = PLAY_AREA_START + currentLane * LANE_WIDTH + LANE_OFFSET; // Calculate new position
                    }
                    // Quit game
                    if (key.Key == ConsoleKey.Escape)
                    {
                        exitGame = true;
                    }
                }

                // If the player pressed escape, game ends as loop exits
                if (exitGame)
                {
                    break;
                }

                //  DRAW EVERYTHING IN NEW POSITIONS
                DrawEnemy(0);
                DrawEnemy(1);
                DrawEnemy(2);

                //  CHECK FOR COLLISIONS
                int collisionIndex = Collision();

                // If the result isn't -1, a collision happened!
                if (collisionIndex != -1)
                {
                    health--; // Lose a life
                    UpdateScore(); // Update the score
                    ResetEnemy(collisionIndex); // Send the enemy back to the top

                    // Check if player ran out of lives
                    if (health <= 0)
                    {
                        SaveHighScore(score);
                        Thread.Sleep(500);
                        GameOver();
                        return;
                    }
                }

                DrawCar(); // Draw player car
                DrawRoad(roadAnimation); // Draw road lines

                // Update road animation step
                roadAnimation++;
                if (roadAnimation > 3)
                    roadAnimation = 0;


                // This controls how fast the game is
                Thread.Sleep(speed);


                EraseCar();
                EraseEnemy(0);
                EraseEnemy(1);
                EraseEnemy(2);

                // 12. SPAWN NEW ENEMIES IF TIME
                // When Enemy 1 gets  down Enemy 2
                if (enemyY[0] == 10 && !enemyFlag[1]) enemyFlag[1] = true;
                // When Enemy 2 gets down, Enemy 3
                if (enemyY[1] == 10 && !enemyFlag[2]) enemyFlag[2] = true;
                // When Enemy 3 gets down, enemy1
                if (enemyY[2] == 10 && !enemyFlag[0]) enemyFlag[0] = true;


                // Adding 1 to 'enemyY' moves them down the screen by 1 block
                if (enemyFlag[0])
                    enemyY[0]++;
                if (enemyFlag[1])
                    enemyY[1]++;
                if (enemyFlag[2])
                    enemyY[2]++;


                // Handle Enemy 0
                if (enemyY[0] > SCREEN_HEIGHT - 4)
                {
                    ResetEnemy(0);
                    score++;
                    UpdateScore();
                    // Make the game faster every 5 points by lowering sleep time
                    if (score % 5 == 0 && speed > 20) speed -= 3;
                }

                //  Enemy 1
                if (enemyY[1] > SCREEN_HEIGHT - 4)
                {
                    ResetEnemy(1);
                    score++;
                    UpdateScore();
                    // Make the game faster every 5 points
                    if (score % 5 == 0 && speed > 20) speed -= 3;
                }

                //  Enemy 2
                if (enemyY[2] > SCREEN_HEIGHT - 4)
                {
                    ResetEnemy(2);
                    score++;
                    UpdateScore();
                    // Make the game faster every 5 points
                    if (score % 5 == 0 && speed > 20) speed -= 3;
                }
            }
        }


        // HIGH SCORE FUNCTIONS

        static int GetHighScore()
        {
            int hs = 0; // Default high score is 0

            // Check if the file exists before trying to read it
            if (File.Exists("highscore.txt"))
            {
                try
                {
                    // Read whatever text is inside "highscore.txt"
                    string content = File.ReadAllText("highscore.txt");

                    // Try to convert that text into a number
                    if (int.TryParse(content.Trim(), out int val))
                    {
                        hs = val; // Successful conversion
                    }
                }
                catch
                {
                    // If reading fails for any reason, ignore it and return 0
                }
            }
            return hs;
        }

        // Saves a new high score to a text file
        static void SaveHighScore(int s)
        {
            // First get the current high score
            int hs = GetHighScore();

            //
            if (s > hs)
            {
                try
                {

                    File.WriteAllText("highscore.txt", s.ToString());
                }
                catch
                {
                    // If writing fails (like permission errors), ignore it gracefully
                }
            }
        }
    }
}
