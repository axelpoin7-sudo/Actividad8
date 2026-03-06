namespace GestionAlmacen;

// Agregamos la referencia a la carpeta donde está tu diseño

static class Program
{

    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        
        // Si Form1 está en la carpeta Views, ahora sí lo encontrará
        Application.Run(new Form1());
    }    
}