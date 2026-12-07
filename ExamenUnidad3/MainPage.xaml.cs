namespace ExamenUnidad3;

public partial class MainPage : ContentPage
{
	int count = 0;

	public MainPage()
	{
		InitializeComponent();
	}

	private void OnSaludarClicked(object sender, EventArgs e)
	{
		string nombre = entNombre.Text;
		if(string.IsNullOrWhiteSpace(nombre))
		{
			lblResultado.Text = "Por favor, ingresa tu nombre.";
		}
		else
		{
			lblResultado.Text = $"¡Hola, {nombre}!";
		}
	}
}
