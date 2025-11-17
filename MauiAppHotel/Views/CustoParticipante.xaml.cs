namespace MauiAppHotel.Views;

public partial class CustoParticipante : ContentPage
{
	public CustoParticipante()
	{
		InitializeComponent();
	}

    private void Button_Clicked(object sender, EventArgs e)
    {
        App.Current.MainPage = new ContratacaoHospedagem();
    }

}