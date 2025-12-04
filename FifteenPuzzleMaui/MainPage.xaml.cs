namespace FifteenPuzzleMaui;

// Модель плитки
public class Tile
{
    public int Number { get; set; }      // Номер плитки (1-15)
    public int Row { get; set; }         // Текущая строка в сетке
    public int Col { get; set; }         // Текущий столбец в сетке
    public bool IsEmpty { get; set; }    // Пустая ли это плитка
}

public partial class MainPage : ContentPage
{

    // Поля для хранения состояния игры
    private Tile[,] tiles = new Tile[4, 4];          // Массив плиток
    private Button[,] tileButtons = new Button[4, 4]; // Массив кнопок плиток
    private bool isActive = false;                   // Активна ли игра
    private int emptyRow = 3;                        // Строка пустой плитки
    private int emptyCol = 3;                        // Столбец пустой плитки

    public MainPage()
    {
        InitializeComponent();
        InitializeGameBoard();  // Инициализация игрового поля
        ResetGame();           // Сброс игры в начальное состояние
    }

    // Инициализация игрового поля - создание кнопок
    private void InitializeGameBoard()
    {
        for (int row = 0; row < 4; row++)
        {
            for (int col = 0; col < 4; col++)
            {
                // Создание кнопки для плитки
                var button = new Button
                {
                    FontSize = 18,
                    FontAttributes = FontAttributes.Bold,
                    BackgroundColor = Color.FromArgb("#4A90E2"),
                    TextColor = Colors.White,
                    CornerRadius = 8
                };

                // Привязка обработчика нажатия
                button.Clicked += OnTileClicked;

                // Добавление кнопки в сетку
                GameBoard.Add(button, col, row);
                tileButtons[row, col] = button;
            }
        }
        ShowStartDialog();
    }


    // Сброс игры в начальное состояние
    private void ResetGame()
    {
        int number = 1;
        for (int row = 0; row < 4; row++)
        {
            for (int col = 0; col < 4; col++)
            {
                if (row == 3 && col == 3) // Правая нижняя клетка - пустая
                {
                    tiles[row, col] = new Tile
                    {
                        Number = 0,
                        Row = row,
                        Col = col,
                        IsEmpty = true
                    };
                    UpdateTileButton(row, col, "", Colors.LightGray, false);
                }
                else
                {
                    tiles[row, col] = new Tile
                    {
                        Number = number,
                        Row = row,
                        Col = col,
                        IsEmpty = false
                    };
                    UpdateTileButton(row, col, number.ToString(), Color.FromArgb("#4A90E2"), false);
                }
                number++;
            }
        }

        emptyRow = 3;
        emptyCol = 3;
        isActive = false; // Игра неактивна после сброса
    }

    private async Task ShowStartDialog()
    {
        bool gameStarts = await DisplayAlert(
            "Добро пожаловать на игровое поле",
            "Хотите перемешать плитки?\nПри выборе да, плитки перемешаются сразу",
            "Да",
            "Нет");

        if (gameStarts)
        {
            // Начать новую игру
            ShuffleGame();
        }
        else
        {
            // Закрыть диалоговое окно
            return;
        }
    }

    // Перемешивание игрового поля
    private void ShuffleGame()
    {
        var random = new Random();

        // Выполняем 500 случайных допустимых ходов для перемешивания
        for (int i = 0; i < 500; i++)
        {
            var possibleMoves = GetPossibleMoves();
            var randomMove = possibleMoves[random.Next(possibleMoves.Count)];
            MoveTile(randomMove.row, randomMove.col);
        }

        isActive = true; // Активируем игру после перемешивания
        UpdateAllButtonsState(); // Обновляем состояние всех кнопок
    }

    // Получение списка возможных ходов (плиток, которые можно переместить)
    private List<(int row, int col)> GetPossibleMoves()
    {
        var moves = new List<(int, int)>();

        // Проверяем соседние клетки вокруг пустой плитки
        if (emptyRow > 0) moves.Add((emptyRow - 1, emptyCol)); // Вверх
        if (emptyRow < 3) moves.Add((emptyRow + 1, emptyCol)); // Вниз
        if (emptyCol > 0) moves.Add((emptyRow, emptyCol - 1)); // Влево
        if (emptyCol < 3) moves.Add((emptyRow, emptyCol + 1)); // Вправо

        return moves;
    }

    int moveCounter = 0;
    // Обработчик нажатия на плитку
    private async void OnTileClicked(object sender, EventArgs e)
    {
        if (!isActive) return; // Если игра неактивна - игнорируем нажатие

        var button = (Button)sender;
        int row = Grid.GetRow(button);
        int col = Grid.GetColumn(button);

        // Проверяем, можно ли переместить эту плитку
        if (IsValidMove(row, col))
        {
            MoveTile(row, col);
            moveCounter++;
            MoveCounterLabel.Text = $"Ходов: {moveCounter}";

            // Проверяем, выиграл ли игрок
            if (CheckWin())
            {
                isActive = false; // Деактивируем игру при победе
                await ShowWinDialog(); // Показываем диалог победы
            }
        }
    }

    private void ResetMoveCounter()
    {
        moveCounter = 0;
        MoveCounterLabel.Text = $"Ходов: {moveCounter}";
    }

    // Проверка, является ли ход допустимым
    private bool IsValidMove(int row, int col)
    {
        // Ход допустим, если плитка находится рядом с пустой клеткой
        return (Math.Abs(row - emptyRow) == 1 && col == emptyCol) ||   // По вертикали
               (Math.Abs(col - emptyCol) == 1 && row == emptyRow);     // По горизонтали
    }

    // Перемещение плитки на пустое место
    private void MoveTile(int row, int col)
    {
        // Перемещаем данные плитки
        tiles[emptyRow, emptyCol] = tiles[row, col];
        tiles[row, col] = new Tile
        {
            Number = 0,
            Row = row,
            Col = col,
            IsEmpty = true
        };

        // Обновляем отображение
        UpdateTileButton(emptyRow, emptyCol,
                        tileButtons[row, col].Text,
                        Color.FromArgb("#4A90E2"),
                        true);

        UpdateTileButton(row, col, "", Colors.LightGray, false);

        // Обновляем координаты пустой плитки
        emptyRow = row;
        emptyCol = col;
    }

    // Проверка победы (все плитки на своих местах)
    private bool CheckWin()
    {
        int expectedNumber = 1;
        for (int row = 0; row < 4; row++)
        {
            for (int col = 0; col < 4; col++)
            {
                // Последняя клетка должна быть пустой
                if (row == 3 && col == 3)
                {
                    if (!tiles[row, col].IsEmpty) return false;
                }
                else
                {
                    // Проверяем правильность номера и позиции
                    if (tiles[row, col].Number != expectedNumber ||
                        tiles[row, col].Row != row ||
                        tiles[row, col].Col != col)
                    {
                        return false;
                    }
                    expectedNumber++;
                }
            }
        }
        return true;
    }

    // Показ диалога победы
    private async Task ShowWinDialog()
    {
        bool playAgain = await DisplayAlert(
            "🎉 Поздравляем!",
            $"Вы успешно собрали пятнашки за {moveCounter} ходов!\nХотите сыграть ещё раз?",
            "🎲 Играть снова",
            "🏠 В главное меню");

        if (playAgain)
        {
            // Начать новую игру
            ShuffleGame();
            ResetMoveCounter();
        }
        else
        {
            // Вернуться в главное меню
            await Navigation.PopAsync();
        }
    }

    // Обновление состояния всех кнопок
    private void UpdateAllButtonsState()
    {
        for (int row = 0; row < 4; row++)
        {
            for (int col = 0; col < 4; col++)
            {
                tileButtons[row, col].IsEnabled = isActive && !tiles[row, col].IsEmpty;
            }
        }
    }

    // Обновление отдельной кнопки плитки
    private void UpdateTileButton(int row, int col, string text, Color backgroundColor, bool isEnabled)
    {
        tileButtons[row, col].Text = text;
        tileButtons[row, col].BackgroundColor = backgroundColor;
        tileButtons[row, col].IsEnabled = isEnabled && isActive;
    }

    int focusCounter = 0;

    // Обработчики кнопок управления
    private void OnResetClicked(object sender, EventArgs e)
    {
        ResetMoveCounter();
        ResetGame();
        focusCounter++;
        if (focusCounter == 5)
        {
            MoveCounterLabel.Text = "Секрет! Спасибо что выбрали мои пятнашки :)";
            focusCounter = 0;
        }
    }


    private void OnShuffleClicked(object sender, EventArgs e)
    {
        ResetMoveCounter();
        ShuffleGame();
        focusCounter = 0;
    }

    private async void OnHomeClicked(object sender, EventArgs e)
    {
        // Переход в главное меню
        await Navigation.PopAsync();
        focusCounter = 0;
    }

}