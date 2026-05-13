public class Estante
{
    public int NumeroEstante { get; set; }
    public int CapacidadMaxima { get; set; }

    public List<Libro> LibrosEnEstante { get; set; } = new List<Libro>();

    public void MostrarContenido()
    {
        Console.WriteLine("Numero de estante: " + NumeroEstante);
        Console.WriteLine("Capacidad maxima: " + CapacidadMaxima);

        Console.WriteLine("\nLibros en el estante:\n");
        foreach (Libro libro in LibrosEnEstante)
        {
            libro.MostrarInformacion();
        }
    }
}