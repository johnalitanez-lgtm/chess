using System;
using System.Collections.Generic;

namespace RogueCrypt
{
    class Program
    {
        static int mapWidth = 45;
        static int mapHeight = 15;
        static char[,] map = new char[mapHeight, mapWidth];
        static bool[,] explored = new bool[mapHeight, mapWidth];

        static int pX, pY;
        static int playerHp = 60, maxHp = 60;
        static int gold = 0, level = 1, xp = 0, xpNeeded = 50;
        static int attackPower = 7;
        static int potions = 2;
        static int dungeonDepth = 1;

        static string logMessage = "Welcome to Rogue Crypt! Find the stairs (>) to go deeper.";

        struct Monster
        {
            public int X, Y;
            public char Symbol;
            public int Hp;
            public string Name;
            public ConsoleColor Color;
        }

        static List<Monster> monsters = new List<Monster>();

        static void Main(string[] args)
        {
            Console.CursorVisible = false;
            Console.Title = "Dungeon Crawler: Rogue Crypt";
            GenerateFloor();

            while (true)
            {
                DrawScreen();
                var key = Console.ReadKey(true).Key;

                int dx = 0, dy = 0;
                if (key == ConsoleKey.UpArrow || key == ConsoleKey.W) dy = -1;
                else if (key == ConsoleKey.DownArrow || key == ConsoleKey.S) dy = 1;
                else if (key == ConsoleKey.LeftArrow || key == ConsoleKey.A) dx = -1;
                else if (key == ConsoleKey.RightArrow || key == ConsoleKey.D) dx = 1;
                else if (key == ConsoleKey.H) { UsePotion(); continue; }
                else if (key == ConsoleKey.Escape) break;

                if (dx != 0 || dy != 0)
                {
                    MovePlayer(dx, dy);
                    UpdateMonsters();
                }

                if (playerHp <= 0)
                {
                    DrawScreen();
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\n --- YOU HAVE DIED IN THE CRYPT --- ");
                    Console.ResetColor();
                    Console.WriteLine("Press any key to exit...");
                    Console.ReadKey();
                    break;
                }
            }
        }

        static void GenerateFloor()
        {
            monsters.Clear();
            for (int y = 0; y < mapHeight; y++)
            {
                for (int x = 0; x < mapWidth; x++)
                {
                    if (y == 0 || y == mapHeight - 1 || x == 0 || x == mapWidth - 1)
                        map[y, x] = '#';
                    else
                        map[y, x] = '.';
                    explored[y, x] = false;
                }
            }

            Random rand = new Random();

            // Internal pillars/walls
            for (int i = 0; i < 25; i++)
            {
                int wx = rand.Next(3, mapWidth - 3);
                int wy = rand.Next(2, mapHeight - 2);
                map[wy, wx] = '#';
            }

            // Player starting position
            pX = 2; pY = 2;
            map[pY, pX] = '.';

            // Exit Stairs
            int stairsX = rand.Next(mapWidth / 2, mapWidth - 2);
            int stairsY = rand.Next(mapHeight / 2, mapHeight - 2);
            map[stairsY, stairsX] = '>';

            // Spawn items
            for (int i = 0; i < 4; i++)
            {
                int ix = rand.Next(3, mapWidth - 2);
                int iy = rand.Next(2, mapHeight - 2);
                if (map[iy, ix] == '.') map[iy, ix] = 'G'; // Gold
            }
            for (int i = 0; i < 2; i++)
            {
                int ix = rand.Next(3, mapWidth - 2);
                int iy = rand.Next(2, mapHeight - 2);
                if (map[iy, ix] == '.') map[iy, ix] = 'P'; // Potion
            }

            // Monsters
            int mCount = 4 + dungeonDepth;
            for (int i = 0; i < mCount; i++)
            {
                int mx = rand.Next(6, mapWidth - 2);
                int my = rand.Next(3, mapHeight - 2);
                if (map[my, mx] == '.')
                {
                    int roll = rand.Next(3);
                    Monster m = new Monster();
                    m.X = mx; m.Y = my;
                    if (roll == 0) { m.Symbol = 'G'; m.Hp = 12; m.Name = "Goblin"; m.Color = ConsoleColor.Green; }
                    else if (roll == 1) { m.Symbol = 'O'; m.Hp = 22; m.Name = "Orc"; m.Color = ConsoleColor.DarkYellow; }
                    else { m.Symbol = 'S'; m.Hp = 10; m.Name = "Skeleton"; m.Color = ConsoleColor.Gray; }
                    monsters.Add(m);
                }
            }

            RevealFOV();
        }

        static void RevealFOV()
        {
            for (int y = Math.Max(0, pY - 3); y <= Math.Min(mapHeight - 1, pY + 3); y++)
            {
                for (int x = Math.Max(0, pX - 4); x <= Math.Min(mapWidth - 1, pX + 4); x++)
                {
                    explored[y, x] = true;
                }
            }
        }

        static void MovePlayer(int dx, int dy)
        {
            int nx = pX + dx;
            int ny = pY + dy;

            // Check monster collision
            for (int i = 0; i < monsters.Count; i++)
            {
                if (monsters[i].X == nx && monsters[i].Y == ny)
                {
                    Monster m = monsters[i];
                    int damage = new Random().Next(attackPower - 2, attackPower + 3);
                    m.Hp -= damage;
                    logMessage = $"You strike {m.Name} for {damage} damage!";

                    if (m.Hp <= 0)
                    {
                        logMessage = $"Defeated {m.Name}! +15 XP";
                        xp += 15;
                        monsters.RemoveAt(i);
                        if (xp >= xpNeeded)
                        {
                            level++;
                            xp -= xpNeeded;
                            xpNeeded += 25;
                            maxHp += 10;
                            playerHp = maxHp;
                            attackPower += 2;
                            logMessage += " LEVEL UP! HP & ATK increased!";
                        }
                    }
                    else
                    {
                        monsters[i] = m;
                    }
                    return;
                }
            }

            if (map[ny, nx] != '#')
            {
                pX = nx;
                pY = ny;

                if (map[pY, pX] == 'G')
                {
                    gold += 10;
                    map[pY, pX] = '.';
                    logMessage = "Picked up 10 Gold!";
                }
                else if (map[pY, pX] == 'P')
                {
                    potions++;
                    map[pY, pX] = '.';
                    logMessage = "Found a Health Potion!";
                }
                else if (map[pY, pX] == '>')
                {
                    dungeonDepth++;
                    logMessage = $"Descending to Crypt Depth {dungeonDepth}!";
                    GenerateFloor();
                }

                RevealFOV();
            }
        }

        static void UpdateMonsters()
        {
            Random rand = new Random();
            for (int i = 0; i < monsters.Count; i++)
            {
                Monster m = monsters[i];
                int dist = Math.Abs(m.X - pX) + Math.Abs(m.Y - pY);

                if (dist == 1) // Attack player
                {
                    int dmg = rand.Next(2, 6) + (dungeonDepth / 2);
                    playerHp -= dmg;
                    logMessage = $"{m.Name} attacks you for {dmg} damage!";
                }
                else if (dist <= 5) // Chase player
                {
                    int mx = m.X + Math.Sign(pX - m.X);
                    int my = m.Y + Math.Sign(pY - m.Y);
                    if (map[my, mx] == '.' && (mx != pX || my != pY))
                    {
                        m.X = mx; m.Y = my;
                        monsters[i] = m;
                    }
                }
            }
        }

        static void UsePotion()
        {
            if (potions > 0)
            {
                potions--;
                playerHp = Math.Min(maxHp, playerHp + 25);
                logMessage = "Drank health potion (+25 HP)!";
            }
            else
            {
                logMessage = "No potions left!";
            }
        }

        static void DrawScreen()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"=== ROGUE CRYPT (Depth {dungeonDepth}) ===");
            Console.ForegroundColor = ConsoleColor.White;

            for (int y = 0; y < mapHeight; y++)
            {
                for (int x = 0; x < mapWidth; x++)
                {
                    if (x == pX && y == pY)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write("@");
                    }
                    else if (!explored[y, x])
                    {
                        Console.Write(" ");
                    }
                    else
                    {
                        bool isMonster = false;
                        foreach (var m in monsters)
                        {
                            if (m.X == x && m.Y == y)
                            {
                                Console.ForegroundColor = m.Color;
                                Console.Write(m.Symbol);
                                isMonster = true;
                                break;
                            }
                        }
                        if (!isMonster)
                        {
                            char tile = map[y, x];
                            if (tile == '#') { Console.ForegroundColor = ConsoleColor.DarkGray; Console.Write("▒"); }
                            else if (tile == '.') { Console.ForegroundColor = ConsoleColor.DarkGreen; Console.Write("."); }
                            else if (tile == '>') { Console.ForegroundColor = ConsoleColor.Magenta; Console.Write(">"); }
                            else if (tile == 'G') { Console.ForegroundColor = ConsoleColor.Yellow; Console.Write("$"); }
                            else if (tile == 'P') { Console.ForegroundColor = ConsoleColor.Red; Console.Write("!"); }
                        }
                    }
                }
                Console.WriteLine();
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"[PLAYER] HP: {playerHp}/{maxHp} | Gold: {gold} | Level: {level} (XP: {xp}/{xpNeeded}) | Potions: {potions}");
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine($"[KEYS] WASD / Arrows to Move | H to Drink Potion | ESC to Exit");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($">> LOG: {logMessage}");
        }
    }
}