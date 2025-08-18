namespace analisiss.Views;

public partial class langostaPage : ContentPage
{
    //josue isaac melgar
	public langostaPage()
	{
		InitializeComponent();
	}
    private void OnCalcularClicked(object sender, EventArgs e)
    {
        if (int.TryParse(txtPersonas.Text, out int personas) && personas > 0)
        {
            decimal costoPorPersona;

            if (personas > 300)
                costoPorPersona = 75m;
            else if (personas > 200)
                costoPorPersona = 85m;
            else
                costoPorPersona = 95m;

            decimal total = personas * costoPorPersona;

            lblResultado.Text = $"Costo por persona: ${costoPorPersona}\n" +
                                $"Presupuesto total: ${total:N2}";
        }
        else
        {
            lblResultado.Text = "? Ingrese un número válido de personas.";
        }
    }
}