namespace analisiss.Views;

public partial class firstPage : ContentPage
{
	public firstPage()
	{
		InitializeComponent();
	}

    private async void OnParesClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new paresPage());
    }

    private async void OnCuentaClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new cuentaRegresivaPage());
    }

    private async void OnTablasClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new tablasPage());
    }

    private async void OnSueldoClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new sueldoPage());
    }

    private async void OnBanqueteClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new langostaPage());
    }

    private async void OnDolaresClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new cambioDolares());
    }
}