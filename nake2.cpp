#include <iostream>
#include <vector>
#include <cstdlib>
#include <ctime>
#include <chrono>
#include <thread>

#ifdef _WIN32
#include <conio.h>
#else
#include <unistd.h>
#include <termios.h>
#include <fcntl.h>

int _kbhit() {
    struct termios oldt, newt;
    int ch;
    int oldf;
    tcgetattr(STDIN_FILENO, &oldt);
    newt = oldt;
    newt.c_lflag &= ~(ICANON | ECHO);
    tcsetattr(STDIN_FILENO, TCSANOW, &newt);
    oldf = fcntl(STDIN_FILENO, F_GETFL, 0);
    fcntl(STDIN_FILENO, F_SETFL, oldf | O_NONBLOCK);
    ch = getchar();
    tcsetattr(STDIN_FILENO, TCSANOW, &oldt);
    fcntl(STDIN_FILENO, F_SETFL, oldf);
    if (ch != EOF) {
        ungetc(ch, stdin);
        return 1;
    }
    return 0;
}

int _getch() {
    struct termios oldt, newt;
    int ch;
    tcgetattr(STDIN_FILENO, &oldt);
    newt = oldt;
    newt.c_lflag &= ~(ICANON | ECHO);
    tcsetattr(STDIN_FILENO, TCSANOW, &newt);
    ch = getchar();
    tcsetattr(STDIN_FILENO, TCSANOW, &oldt);
    return ch;
}
#endif

struct Point {
    int x, y;
};

int main() {
    srand(time(0));
    const int WIDTH = 30;
    const int HEIGHT = 18;

    std::vector<Point> snake = {{15, 9}, {14, 9}, {13, 9}};
    int dx = 1, dy = 0; // Initial moving right
    Point food = {rand() % (WIDTH - 2) + 1, rand() % (HEIGHT - 2) + 1};

    int score = 0;
    int speedMs = 120;
    bool gameOver = false;

    std::cout << "\033[2J\033[H"; // Clear screen
    std::cout << "--- NEON SNAKE: VELOCITY ---" << std::endl;
    std::cout << "Controls: WASD to Move. Press any key to start!" << std::endl;
    _getch();

    while (!gameOver) {
        if (_kbhit()) {
            char key = _getch();
            if ((key == 'w' || key == 'W') && dy != 1)  { dx = 0; dy = -1; }
            if ((key == 's' || key == 'S') && dy != -1) { dx = 0; dy = 1; }
            if ((key == 'a' || key == 'A') && dx != 1)  { dx = -1; dy = 0; }
            if ((key == 'd' || key == 'D') && dx != -1) { dx = 1; dy = 0; }
            if (key == 27) break; // ESC
        }

        // Calculate next head position
        Point nextHead = {snake[0].x + dx, snake[0].y + dy};

        // Wall collisions
        if (nextHead.x <= 0 || nextHead.x >= WIDTH - 1 || nextHead.y <= 0 || nextHead.y >= HEIGHT - 1) {
            gameOver = true;
        }

        // Self collisions
        for (const auto& segment : snake) {
            if (nextHead.x == segment.x && nextHead.y == segment.y) {
                gameOver = true;
            }
        }

        if (gameOver) break;

        // Insert new head
        snake.insert(snake.begin(), nextHead);

        // Check if food eaten
        if (nextHead.x == food.x && nextHead.y == food.y) {
            score += 10;
            if (speedMs > 50) speedMs -= 3; // Speeds up
            bool validFood = false;
            while (!validFood) {
                food = {rand() % (WIDTH - 2) + 1, rand() % (HEIGHT - 2) + 1};
                validFood = true;
                for (const auto& segment : snake) {
                    if (food.x == segment.x && food.y == segment.y) validFood = false;
                }
            }
        } else {
            snake.pop_back(); // Remove tail
        }

        // Render Frame using ANSI Escape Codes (prevents flickering)
        std::cout << "\033[H";
        std::cout << "=== SNAKE: NEON VELOCITY === SCORE: " << score << "\n";

        for (int y = 0; y < HEIGHT; ++y) {
            for (int x = 0; x < WIDTH; ++x) {
                if (y == 0 || y == HEIGHT - 1 || x == 0 || x == WIDTH - 1) {
                    std::cout << "#";
                } else if (x == snake[0].x && y == snake[0].y) {
                    std::cout << "O"; // Head
                } else if (x == food.x && y == food.y) {
                    std::cout << "*"; // Food
                } else {
                    bool isBody = false;
                    for (size_t i = 1; i < snake.size(); ++i) {
                        if (snake[i].x == x && snake[i].y == y) {
                            std::cout << "o";
                            isBody = true;
                            break;
                        }
                    }
                    if (!isBody) std::cout << " ";
                }
            }
            std::cout << "\n";
        }
        std::cout << "Controls: [WASD] | [ESC] to Quit | Score: " << score << "\n";

        std::this_thread::sleep_for(std::chrono::milliseconds(speedMs));
    }

    std::cout << "\n=== GAME OVER ===" << std::endl;
    std::cout << "FINAL SCORE: " << score << std::endl;
    std::cout << "Press any key to exit..." << std::endl;
    _getch();

    return 0;
}