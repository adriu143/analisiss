namespace analisiss.Views;

public partial class paresPage : ContentPage
{
	public paresPage()
	{
		InitializeComponent();
	}

    private void OnCounterClicked(object sender, EventArgs e)
    {
        List<int> pares = new List<int>();
        for (int i = 0; i <= 100; i++)
        {
            if (i % 2 == 0)
                pares.Add(i);
        }

        lblResultado.Text = string.Join(", ", pares);
    }
}