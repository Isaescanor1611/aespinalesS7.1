using aespinalesS7.Models;

namespace aespinalesS7.View;

public partial class vistaActEliminar : ContentPage
{
	public vistaActEliminar(Estudiante datos)
	{
		InitializeComponent();
        txtCodigo.Text = datos.Codigo.ToString();
        txtNombre.Text = datos.Nombre;
        txtApellido.Text = datos.Apellido;
        txtEdad.Text = datos.Edad.ToString();
    }

    private void btnEliminar_Clicked(object sender, EventArgs e)
    {

    }

    private void btnActualizar_Clicked(object sender, EventArgs e)
    {

    }
}