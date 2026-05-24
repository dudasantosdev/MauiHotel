namespace MauiAppHotel.Views;

public partial class ContratacaoHospedagem : ContentPage
{
    App PropriedadesApp;

    public ContratacaoHospedagem()
    {
        InitializeComponent();

        PropriedadesApp = (App)Application.Current;

        pck_quarto.ItemsSource =
            PropriedadesApp.lista_quartos;

        dtpck_checkin.MinimumDate =
            DateTime.Now;

        dtpck_checkin.MaximumDate =
            DateTime.Now.AddMonths(1);

        dtpck_checkout.MinimumDate =
            dtpck_checkin.Date
            .GetValueOrDefault()
            .AddDays(1);

        dtpck_checkout.MaximumDate =
            dtpck_checkin.Date
            .GetValueOrDefault()
            .AddMonths(6);

        stp_adultos.ValueChanged +=
            Stp_adultos_ValueChanged;

        stp_criancas.ValueChanged +=
            Stp_criancas_ValueChanged;
    }

    private void Stp_adultos_ValueChanged(
        object sender,
        ValueChangedEventArgs e)
    {
        lbl_adultos.Text =
            stp_adultos.Value.ToString();
    }

    private void Stp_criancas_ValueChanged(
        object sender,
        ValueChangedEventArgs e)
    {
        lbl_criancas.Text =
            stp_criancas.Value.ToString();
    }

    private async void Button_Clicked(
        object sender,
        EventArgs e)
    {
        try
        {
            await Navigation.PushAsync(
                new HospedagemContratada());
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Erro",
                ex.Message,
                "OK");
        }
    }

    private void dtpck_checkin_DateSelected(
        object sender,
        DateChangedEventArgs e)
    {
        DatePicker? elemento =
            sender as DatePicker;

        DateTime dataSelecionada =
            elemento?.Date ?? DateTime.Now;

        dtpck_checkout.MinimumDate =
            dataSelecionada.AddDays(1);

        dtpck_checkout.MaximumDate =
            dataSelecionada.AddMonths(6);
    }

    private async void BtnSobre_Clicked(
        object sender,
        EventArgs e)
    {
        await Navigation.PushAsync(
            new SobreHospedagem());
    }
}