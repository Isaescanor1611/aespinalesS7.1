using aespinalesS7.Models;

namespace aespinalesS7.View;

public partial class CRUD : ContentPage
{
	public CRUD()
	{
		InitializeComponent();
	}

    private void btnnuevo_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new vistaAgregar());

    }

    private void lvEstudiante_ItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        var objEstudiante = (Estudiante)e.SelectedItem;
        Navigation.PushAsync(new vistaActEliminar(objEstudiante));

    }
}