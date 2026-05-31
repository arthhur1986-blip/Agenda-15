namespace EventoApp;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        BindingContext = new Evento();
    }

    private async void OnCadastrarEventoClicked(object sender, EventArgs e)
    {
        if (BindingContext is Evento evento)
        {
            if (string.IsNullOrWhiteSpace(evento.Nome) || string.IsNullOrWhiteSpace(evento.Local) || evento.NumeroParticipantes <= 0 || evento.CustoPorParticipante <= 0 || evento.DataTermino < evento.DataInicio)
            {
                await DisplayAlert("Atenção", "Preencha todos os campos corretamente. A data de término deve ser igual ou posterior à data de início.", "OK");
                return;
            }

            await Navigation.PushAsync(new ResumoEventoPage(evento));
        }
    }
}
