namespace MiprimerApp01;

public partial class MainPage : ContentPage
{
	int count = 0;

	public MainPage()
	{
		InitializeComponent();
	}

		private void OnOrdenar(Object sender, EventArgs e)
		{
				string nombre = entNombre.Text;
			if (string.IsNullOrWhiteSpace(nombre))
			{
				lblResumen.Text = "Escribe tu nombre";
				return;
			}

			string tamano = "Mediana";
			int total = 20;

			if (rdbPequena.IsChecked)
			{
				tamano = "Pequeña";
				total = 80;
			}
			else if (rdbMediana.IsChecked)
			{
				tamano = "Mediana";
				total = 150;
			}
			else if (rdbGrande.IsChecked)
			{
				tamano = "Grande";
				total = 200;
			}

			var extras = new List<string>();
			if (chkJamon.IsChecked)
				extras.Add("Jamón");
			if (chkPepperoni.IsChecked)
				extras.Add("Pepperoni");
			if (chkChampinones.IsChecked)
				extras.Add("Champinones");
			 if (chkPina.IsChecked)
				extras.Add("Piña");
			if (chkCebolla.IsChecked)
				extras.Add("Cebolla");
			if (chkTocino.IsChecked)
				extras.Add("Tocino");

			total += extras.Count * 10;

			lblResumen.Text = $"Cliente: {nombre}\nOrden: {tamano} con {string.Join(", ", extras)}\nTotal: ${total}";
		}
		private void OnReiniciar(Object sender, EventArgs e)
		{
			entNombre.Text = string.Empty;

			rdbPequena.IsChecked = false;
			rdbMediana.IsChecked = false;
			rdbGrande.IsChecked = false;

			chkJamon.IsChecked = false;
			chkPepperoni.IsChecked = false;
			chkChampinones.IsChecked = false;
			chkPina.IsChecked = false;
			chkCebolla.IsChecked = false;
			chkTocino.IsChecked = false;

			pckEntrega.SelectedIndex = -1;

			lblResumen.Text = string.Empty;
		}
	}

