import pygame
import random
import sys

pygame.init()

WIDTH, HEIGHT = 600, 400
CELL = 20
screen = pygame.display.set_mode((WIDTH, HEIGHT))
pygame.display.set_caption("Snake Game")

clock = pygame.time.Clock()
font = pygame.font.SysFont("Arial", 28)

GREEN = (0, 200, 0)
DARK = (20, 20, 20)
RED = (255, 50, 50)
WHITE = (255, 255, 255)

def new_game():
    snake = [(300, 200), (280, 200), (260, 200)]
    direction = (CELL, 0)
    food = (
        random.randrange(0, WIDTH, CELL),
        random.randrange(0, HEIGHT, CELL)
    )
    return snake, direction, food, 0

snake, direction, food, score = new_game()
game_over = False

while True:
    for event in pygame.event.get():
        if event.type == pygame.QUIT:
            pygame.quit()
            sys.exit()

        if event.type == pygame.KEYDOWN:
            if event.key == pygame.K_UP and direction != (0, CELL):
                direction = (0, -CELL)
            elif event.key == pygame.K_DOWN and direction != (0, -CELL):
                direction = (0, CELL)
            elif event.key == pygame.K_LEFT and direction != (CELL, 0):
                direction = (-CELL, 0)
            elif event.key == pygame.K_RIGHT and direction != (-CELL, 0):
                direction = (CELL, 0)

            if game_over and event.key == pygame.K_SPACE:
                snake, direction, food, score = new_game()
                game_over = False

    if not game_over:
        head = (
            snake[0][0] + direction[0],
            snake[0][1] + direction[1]
        )

        if (
            head[0] < 0 or head[0] >= WIDTH or
            head[1] < 0 or head[1] >= HEIGHT or
            head in snake
        ):
            game_over = True
        else:
            snake.insert(0, head)

            if head == food:
                score += 10
                food = (
                    random.randrange(0, WIDTH, CELL),
                    random.randrange(0, HEIGHT, CELL)
                )
                while food in snake:
                    food = (
                        random.randrange(0, WIDTH, CELL),
                        random.randrange(0, HEIGHT, CELL)
                    )
            else:
                snake.pop()

    screen.fill(DARK)

    pygame.draw.rect(
        screen, RED,
        (food[0], food[1], CELL, CELL)
    )

    for part in snake:
        pygame.draw.rect(
            screen, GREEN,
            (part[0], part[1], CELL, CELL)
        )

    score_text = font.render(f"Score: {score}", True, WHITE)
    screen.blit(score_text, (10, 10))

    if game_over:
        text = font.render("GAME OVER!", True, RED)
        restart = font.render("Press SPACE to restart", True, WHITE)

        screen.blit(text, (210, 160))
        screen.blit(restart, (155, 205))

    pygame.display.update()
    clock.tick(10 + score // 50)