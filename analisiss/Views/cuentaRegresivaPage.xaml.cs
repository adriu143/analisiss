namespace analisiss.Views;

public partial class cuentaRegresivaPage : ContentPage
{
    //meylin casares
    int contador = 10;
	public cuentaRegresivaPage()
	{
		InitializeComponent();
        IniciarCuenta();
	}

    private async void IniciarCuenta()
    {
        while (contador > 0)
        {
            lblCuenta.Text = contador.ToString();
            await Task.Delay(1000);
            contador--;
        }

        lblCuenta.Text = "¡Listo!";
    }
}