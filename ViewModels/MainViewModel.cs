using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace MiPrimeraApp.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
	private string _display = "0";
	private string _expression = "";
	private double _acumulado;
	private string? _operador;
	private bool _nuevaEntrada = true;

	public MainViewModel()
	{
		DigitCommand = new Command<string>(OnDigit);
		DecimalCommand = new Command(OnDecimal);
		OperatorCommand = new Command<string>(OnOperator);
		EqualsCommand = new Command(OnEquals);
		ClearCommand = new Command(OnClear);
		BackspaceCommand = new Command(OnBackspace);
		PercentCommand = new Command(OnPercent);
		ToggleSignCommand = new Command(OnToggleSign);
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

	public ICommand DigitCommand { get; }
	public ICommand DecimalCommand { get; }
	public ICommand OperatorCommand { get; }
	public ICommand EqualsCommand { get; }
	public ICommand ClearCommand { get; }
	public ICommand BackspaceCommand { get; }
	public ICommand PercentCommand { get; }
	public ICommand ToggleSignCommand { get; }

	private double Valor => double.Parse(Display, CultureInfo.InvariantCulture);
	private static string Formato(double v) => v.ToString("G12", CultureInfo.InvariantCulture);

	private void OnDigit(string? d)
	{
		if (d is null) return;
		if (Display == "Error") OnClear();
		if (_nuevaEntrada || Display == "0") { Display = d; _nuevaEntrada = false; }
		else Display += d;
	}

	private void OnDecimal()
	{
		if (Display == "Error") OnClear();
		if (_nuevaEntrada) { Display = "0."; _nuevaEntrada = false; }
		else if (!Display.Contains('.')) Display += ".";
	}

	private void OnOperator(string? op)
	{
		if (op is null || Display == "Error") return;

		if (_operador is null)
		{
			_acumulado = Valor;
		}
		else if (!_nuevaEntrada)
		{
			var r = Calcular(_acumulado, Valor, _operador);
			if (r is null) { MostrarError(); return; }
			_acumulado = r.Value;
			Display = Formato(_acumulado);
		}

		_operador = op;
		Expression = $"{Formato(_acumulado)} {op}";
		_nuevaEntrada = true;
	}

	private void OnEquals()
	{
		if (_operador is null || Display == "Error") return;

		var derecha = Valor;
		var r = Calcular(_acumulado, derecha, _operador);
		if (r is null) { MostrarError(); return; }

		Expression = $"{Formato(_acumulado)} {_operador} {Formato(derecha)} =";
		Display = Formato(r.Value);
		_operador = null;
		_nuevaEntrada = true;
	}

	private void OnClear()
	{
		Display = "0";
		Expression = "";
		_acumulado = 0;
		_operador = null;
		_nuevaEntrada = true;
	}

	private void OnBackspace()
	{
		if (_nuevaEntrada || Display == "Error") return;
		Display = Display.Length > 1 && !(Display.Length == 2 && Display[0] == '-')
			? Display[..^1]
			: "0";
	}

	private void OnPercent()
	{
		if (Display == "Error") return;
		Display = Formato(Valor / 100);
		_nuevaEntrada = true;
	}

	private void OnToggleSign()
	{
		if (Display == "Error" || Display == "0") return;
		Display = Display.StartsWith('-') ? Display[1..] : "-" + Display;
	}

	private static double? Calcular(double a, double b, string op) => op switch
	{
		"+" => a + b,
		"−" or "-" => a - b,
		"×" => a * b,
		"÷" => b == 0 ? null : a / b,
		_ => null
	};

	private void MostrarError()
	{
		OnClear();
		Display = "Error";
	}

	public event PropertyChangedEventHandler? PropertyChanged;
	private void OnPropertyChanged([CallerMemberName] string? name = null)
		=> PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}