class Program
{
    static void Main()
    {
        // Crear libros
        Libro libro1 = new Libro
        {
            Titulo = "El Principito",
            Autor = "Antoine de Saint-Exupéry",
            AñoPublicacion = 1943
        };

        Libro libro2 = new Libro
        {
            Titulo = "Cien años de soledad",
            Autor = "Gabriel García Márquez",
            AñoPublicacion = 1967
        };

        Libro libro3 = new Libro
        {
            Titulo = "Don Quijote",
            Autor = "Miguel de Cervantes",
            AñoPublicacion = 1605
        };

        // Crear personas
        Persona persona1 = new Persona
        {
            Nombre = "Joel",
            Apellido = "Cruz",
            Edad = 20
        };

        Persona persona2 = new Persona
        {
            Nombre = "Sofía",
            Apellido = "García",
            Edad = 25
        };

        // Crear estante
        Estante estante1 = new Estante
        {
            NumeroEstante = 1,
            CapacidadMaxima = 5,

            LibrosEnEstante = new List<Libro>
            {
                libro1,
                libro2,
                libro3
            }
        };

        // Mostrar libros
        Console.WriteLine("=== LIBROS ===\n");

        libro1.MostrarInformacion();
        libro2.MostrarInformacion();
        libro3.MostrarInformacion();

        // Mostrar personas
        Console.WriteLine("=== PERSONAS ===\n");

        persona1.Saludar();
        persona2.Saludar();

        // Mostrar estante
        Console.WriteLine("\n=== ESTANTE ===\n");

        estante1.MostrarContenido();
    }
}
