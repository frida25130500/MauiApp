using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace MiPrimeraApp.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
	private string _display = "0";
	private string _expression = "Desde: Celsius";
	private string _unit = "C";
	private string _celsius = "0 °C";
	private string _fahrenheit = "32 °F";
	private string _kelvin = "273.15 K";
	private string _rankine = "491.67 °R";

	public MainViewModel()
	{
		DigitCommand = new Command<string>(d => AddDigit(d));
		DecimalCommand = new Command(() => { if (!Display.Contains('.')) Display += "."; Update(); });
		ToggleSignCommand = new Command(() => { Display = Display.StartsWith("-") ? Display[1..] : "-" + Display; Update(); });
		BackspaceCommand = new Command(Backspace);
		ClearCommand = new Command(() => { Display = "0"; Update(); });
		UnitCommand = new Command<string>(u => SetUnit(u));
	}

	public string Display
	{
		get => _display;
		set { if (_display != value) { _display = value; OnPropertyChanged(); } }
	}

	public string Expression
	{
		get => _expression;
		set { if (_expression != value) { _expression = value; OnPropertyChanged(); } }
	}

	public string Celsius
	{
		get => _celsius;
		set { if (_celsius != value) { _celsius = value; OnPropertyChanged(); } }
	}

	public string Fahrenheit
	{
		get => _fahrenheit;
		set { if (_fahrenheit != value) { _fahrenheit = value; OnPropertyChanged(); } }
	}

	public string Kelvin
	{
		get => _kelvin;
		set { if (_kelvin != value) { _kelvin = value; OnPropertyChanged(); } }
	}

	public string Rankine
	{
		get => _rankine;
		set { if (_rankine != value) { _rankine = value; OnPropertyChanged(); } }
	}

	public ICommand DigitCommand { get; }
	public ICommand DecimalCommand { get; }
	public ICommand ToggleSignCommand { get; }
	public ICommand BackspaceCommand { get; }
	public ICommand ClearCommand { get; }
	public ICommand UnitCommand { get; }

	private void AddDigit(string? d)
	{
		if (d is null || Display.Length >= 12) return;

		if (Display == "0") Display = d;
		else if (Display == "-0") Display = "-" + d;
		else Display += d;

		Update();
	}

	private void Backspace()
	{
		if (Display.Length <= 1 || (Display.Length == 2 && Display.StartsWith("-")))
			Display = "0";
		else
			Display = Display[..^1];

		Update();
	}

	private void SetUnit(string? unit)
	{
		if (unit is null) return;

		_unit = unit;
		Expression = unit switch
		{
			"C" => "Desde: Celsius",
			"F" => "Desde: Fahrenheit",
			"K" => "Desde: Kelvin",
			_ => "Desde: Rankine"
		};
		Update();
	}

	private void Update()
	{
		if (!double.TryParse(Display, NumberStyles.Float, CultureInfo.InvariantCulture, out double valor))
		{
			Show("—");
			return;
		}

		// Todo se pasa primero a Celsius
		double c = _unit switch
		{
			"C" => valor,
			"F" => (valor - 32) * 5 / 9,
			"K" => valor - 273.15,
			_ => (valor - 491.67) * 5 / 9
		};

		if (c < -273.15)
		{
			Show("Valor inválido");
			return;
		}

		Celsius = Format(c) + " °C";
		Fahrenheit = Format(c * 9 / 5 + 32) + " °F";
		Kelvin = Format(c + 273.15) + " K";
		Rankine = Format((c + 273.15) * 9 / 5) + " °R";
	}

	private void Show(string texto)
	{
		Celsius = texto;
		Fahrenheit = texto;
		Kelvin = texto;
		Rankine = texto;
	}

	private static string Format(double x)
		=> x.ToString("0.##", CultureInfo.InvariantCulture);

	public event PropertyChangedEventHandler? PropertyChanged;
	private void OnPropertyChanged([CallerMemberName] string? name = null)
		=> PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}