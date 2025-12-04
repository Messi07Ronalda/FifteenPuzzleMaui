namespace FifteenPuzzleMaui;

public partial class MainMenuPage : ContentPage
{
    public MainMenuPage()
    {
        InitializeComponent();
    }

    // Обработчик нажатия кнопки "Начать игру"
    private async void OnStartGameClicked(object sender, EventArgs e)
    {
        // Переход на страницу игры
        await Navigation.PushAsync(new MainPage());
    }

    // Обработчик нажатия кнопки "Выход"
    private void OnExitClicked(object sender, EventArgs e)
    {
        // Завершение приложения
        Application.Current.Quit();
    }

    // Обработчик нажатия кнопки "О программе"
    private async void OnAboutClicked(object sender, EventArgs e)
    {
        // Показ сообщения с информацией о программе
        await DisplayAlert("О программе", "Пятнашки - это классическая головоломка, в которой нужно упорядочить числа от 1 до 15 на квадратном поле размером 4x4, оставляя одно пустое место для перемещения плиток. Цель игры - собрать все числа в правильном порядке.", "ОК");
    }
}