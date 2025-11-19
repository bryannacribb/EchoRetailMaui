namespace EchoRetailMaui;

public partial class MainPage : ContentPage
{
	//int count = 0;

	public MainPage()
	{
		InitializeComponent();
	}

    private async void OnSignUp_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new SignUpPage());
    }

    private void Button_Clicked_1(object sender, EventArgs e)
    {

    }

    //private void OnCounterClicked(object sender, EventArgs e)
    //{
    //	count++;
    //
    //	if (count == 1)
    //		CounterBtn.Text = $"Clicked {count} time";
    //	else
    //		CounterBtn.Text = $"Clicked {count} times";
    //
    //	SemanticScreenReader.Announce(CounterBtn.Text);
    //}
}

