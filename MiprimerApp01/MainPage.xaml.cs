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

			total += extras.Count * 10;

			lblResumen.Text = $"Orden: {tamano} con {string.Join(", ", extras)}\nTotal: ${total}";	
		}
	}

