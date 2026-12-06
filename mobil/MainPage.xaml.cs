namespace Mobil;

public partial class MainPage : ContentPage
{
	


	public MainPage()
	{
		InitializeComponent();
	}

	private void SaludoClicker(object? sender, EventArgs e)
	{
		
		string nombre = Input.Text;
		if(nombre == " " || nombre == null)
		{
			res.Text="porfavor iingresa tu nombre";
		}else{
		res.Text="Hola "+ nombre;
		}
	
	}
}


