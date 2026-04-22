namespace am_czcionki;

public partial class MainPage : ContentPage
{
    string[] helloTexts =
    [
        "Dzień dobry",
        "Good morning",
        "Buenos dias"
    ];
    int currentTextIndex = 0;
    
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnSliderValueChanged(object? sender, ValueChangedEventArgs e)
    {
        CurrentSize.Text = "Rozmiar: " + e.NewValue.ToString("0");
        DisplayText.FontSize = e.NewValue;
    }

    private void OnButtonClicked(object? sender, EventArgs e)
    {
        currentTextIndex = helloTexts.Length - 1 == currentTextIndex ? 0 : currentTextIndex + 1;
        DisplayText.Text = helloTexts[currentTextIndex];
    }
}