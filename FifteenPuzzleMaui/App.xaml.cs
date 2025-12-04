namespace FifteenPuzzleMaui;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        // Устанавливаем главную страницу с навигацией
        MainPage = new NavigationPage(new MainMenuPage())
        {
            BarBackgroundColor = Color.FromArgb("#2E86AB"),
            BarTextColor = Colors.White
        };
    }
}