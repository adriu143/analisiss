using Microsoft.Maui.Controls;
using System.Collections.ObjectModel;

namespace analisiss.Views;

public partial class tablasPage : ContentPage
{
    //ana betsabe portillo
    public ObservableCollection<Tabla> Tablas { get; set; }
	public tablasPage()
	{
		InitializeComponent();
        Tablas = new ObservableCollection<Tabla>();
        GenerarTablas();
        BindingContext = this;
    }
    private void GenerarTablas()
    {
        for (int i = 1; i <= 10; i++)
        {
            string contenido = "";
            for (int j = 1; j <= 10; j++)
            {
                contenido += $"{i} x {j} = {i * j}\n";
            }

            Tablas.Add(new Tabla
            {
                Encabezado = $"Tabla del {i}",
                Contenido = contenido
            });
        }
    }
}
public class Tabla
{
    public string Encabezado { get; set; }
    public string Contenido { get; set; }
}
	
