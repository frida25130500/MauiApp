namespace MiPrimeraApp.Views;
public partial class MainPage : ContentPage
{
	public MainPage()=>InitializeComponent();

	void OnSaludar (object? sender, EventArgs e)
	{
		if (string.IsNullOrWhiteSpace(txtNombre.Text))
		{
			lblResultado.Text="Escribe Tu Nombre";
			return;
		}
		lblResultado.Text=$"Hola, {txtNombre.Text}";
	}
}