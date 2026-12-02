namespace LIBCRUDMAUI;

public partial class ViewCRUD : ContentView
{
    //DECLARAMOS LAS PROPIEDADES QUE VAMOS A IMPORTAR
    //DEL COMPONENTE

    public Button BtnAnadir => AddButton;
    public Button BtnModificar { get { return ModifyButton; } }
    public Button BtnEliminar => DeleteButton;

    public ViewCRUD()
	{
		InitializeComponent();
	}

    private void AddButton_Clicked(object sender, EventArgs e)
    {

    }
}