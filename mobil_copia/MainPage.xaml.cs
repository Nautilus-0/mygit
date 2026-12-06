namespace Mobil;

public partial class MainPage : ContentPage
{
	 double PrecioChica = 80;
	 double PrecioMediana = 120;
	 double PrecioGrande = 160;
     double PrecioPeperoni = 10;
	 double PrecioJamon = 10;
	 double PrecioChampinon = 10;
	 double PrecioSal = 10;
	 double PrecioChicha = 10;
	 double PrecioTocino = 10;
	 double Domicilio = 30; 
	 double total =0; 
	


	public MainPage()
	{
		InitializeComponent();
	}

	private void OnCalcularClicked(object? sender, EventArgs e)
	{
		 string nombre = input.Text; 

		total = 0;
		

		if (PzaChica.IsChecked)
		{
			total += PrecioChica;
			
		}
		else if (PzaMediana.IsChecked)
		{
			total += PrecioMediana;
			
		}
		else if (PzaGrande.IsChecked)
		{
			total += PrecioGrande;
			
		}
		else
		{
			ResumenLabel.Text = "Elige un tamaño para calcular";
			TotalLabel.Text = "Total: $0.00";
			return;
		}

		
		if (pepe.IsChecked)
		{
			total += PrecioPeperoni;
		
		}
		if (Jam.IsChecked)
		{
			total += PrecioJamon;
	
		}
		if (champ.IsChecked)
		{
			total += PrecioChampinon;
		}
		if (sal.IsChecked)
		{
			total += PrecioSal;
		}
		if (chicha.IsChecked)
		{
			total += PrecioChicha;
		}
		if (tocino.IsChecked)
		{
			total += PrecioTocino;
		}

		if(pickle.SelectedIndex == 0){
			total+= Domicilio; 
		}

		ResumenLabel.Text = nombre+" este es tu total";
		TotalLabel.Text = $"Total: ${total:0.00}";
	}


	private void OnClearClicked(object? sender, EventArgs e){

		input.Text = ""; 
		PzaChica.IsChecked= false; 
		PzaMediana.IsChecked= false; 
		PzaGrande.IsChecked=false; 
		pepe.IsChecked=false; 
		Jam.IsChecked=false; 
		champ.IsChecked=false; 
		sal.IsChecked=false; 
		chicha.IsChecked=false; 
		tocino.IsChecked=false; 
		pickle.SelectedIndex=-1; 
		total=0; 
		ResumenLabel.Text = "Elige un tamaño para calcular";
		TotalLabel.Text = "Total: $0.00";

	



	}
}
