namespace analisiss.Views;

public partial class cambioDolares : ContentPage
{
	public cambioDolares()
	{
		InitializeComponent();
	}

    private void Button_Clicked(object sender, EventArgs e)
    {
        // Tipo de cambio fijo (puedes cambiarlo)
        const double tipoCambio = 17.50;

        if (double.TryParse(txtPesos.Text, out double pesos))
        {
            double dolares = pesos / tipoCambio;
            lblResultado.Text = $"Equivale a: ${dolares:F2} USD";
        }
        else
        {
            DisplayAlert("Error", "Ingrese un valor numérico válido", "OK");
        }
    }
}