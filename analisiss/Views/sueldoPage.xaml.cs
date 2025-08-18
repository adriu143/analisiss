namespace analisiss.Views;

public partial class sueldoPage : ContentPage
{
    //Jessica Janeth 
	public sueldoPage()
	{
		InitializeComponent();
	}

    private void CalcularSueldo_Clicked(object sender, EventArgs e)
    {
        // Validar entradas
        if (double.TryParse(HorasEntry.Text, out double horas) &&
            double.TryParse(PagoEntry.Text, out double pagoPorHora))
        {
            if (horas < 0 || pagoPorHora < 0)
            {
                ResultadoLabel.TextColor = Colors.Red;
                ResultadoLabel.Text = "Los valores no pueden ser negativos.";
                return;
            }

            double sueldoSemanal = horas * pagoPorHora;
            ResultadoLabel.TextColor = Colors.Green;
            ResultadoLabel.Text = $"El sueldo semanal es: ${sueldoSemanal:F2}";
        }
        else
        {
            ResultadoLabel.TextColor = Colors.Red;
            ResultadoLabel.Text = "Por favor, ingrese valores numéricos válidos.";
        }
    }
}