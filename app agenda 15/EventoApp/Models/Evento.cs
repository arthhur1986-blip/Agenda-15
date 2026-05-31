using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace EventoApp;

public class Evento : INotifyPropertyChanged
{
    private string _nome = string.Empty;
    private DateTime _dataInicio = DateTime.Today;
    private DateTime _dataTermino = DateTime.Today.AddDays(1);
    private int _numeroParticipantes = 1;
    private string _local = string.Empty;
    private double _custoPorParticipante = 0.0;

    public string Nome
    {
        get => _nome;
        set => SetProperty(ref _nome, value);
    }

    public DateTime DataInicio
    {
        get => _dataInicio;
        set
        {
            if (SetProperty(ref _dataInicio, value))
            {
                NotifyDurationChanged();
            }
        }
    }

    public DateTime DataTermino
    {
        get => _dataTermino;
        set
        {
            if (SetProperty(ref _dataTermino, value))
            {
                NotifyDurationChanged();
            }
        }
    }

    public int NumeroParticipantes
    {
        get => _numeroParticipantes;
        set
        {
            if (SetProperty(ref _numeroParticipantes, value))
            {
                OnPropertyChanged(nameof(CustoTotal));
                OnPropertyChanged(nameof(CustoTotalFormatado));
            }
        }
    }

    public string Local
    {
        get => _local;
        set => SetProperty(ref _local, value);
    }

    public double CustoPorParticipante
    {
        get => _custoPorParticipante;
        set
        {
            if (SetProperty(ref _custoPorParticipante, value))
            {
                OnPropertyChanged(nameof(CustoTotal));
                OnPropertyChanged(nameof(CustoPorParticipanteFormatado));
                OnPropertyChanged(nameof(CustoTotalFormatado));
            }
        }
    }

    public TimeSpan Duracao => DataTermino >= DataInicio ? DataTermino.Date - DataInicio.Date : TimeSpan.Zero;

    public int DuracaoEmDias => DataTermino >= DataInicio ? (DataTermino.Date - DataInicio.Date).Days + 1 : 0;

    public double CustoTotal => NumeroParticipantes * CustoPorParticipante;

    public string DataInicioFormatado => DataInicio.ToString("dd/MM/yyyy");
    public string DataTerminoFormatado => DataTermino.ToString("dd/MM/yyyy");
    public string DuracaoFormatada => DataTermino >= DataInicio ? $"{DuracaoEmDias} dia(s) ({Duracao.Days} dias de diferença)" : "Data inválida";
    public string CustoPorParticipanteFormatado => CustoPorParticipante.ToString("C2");
    public string CustoTotalFormatado => CustoTotal.ToString("C2");

    public event PropertyChangedEventHandler? PropertyChanged;

    protected bool SetProperty<T>(ref T backingStore, T value, [CallerMemberName] string propertyName = "")
    {
        if (EqualityComparer<T>.Default.Equals(backingStore, value))
            return false;

        backingStore = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    private void NotifyDurationChanged()
    {
        OnPropertyChanged(nameof(Duracao));
        OnPropertyChanged(nameof(DuracaoEmDias));
        OnPropertyChanged(nameof(DuracaoFormatada));
        OnPropertyChanged(nameof(DataInicioFormatado));
        OnPropertyChanged(nameof(DataTerminoFormatado));
    }
}
