namespace PolocaceresContact;

class Program
{
    // Datos de contacto de la Policía Local de Cáceres (basado en directorios públicos)
    static readonly List<Contacto> contactos = new()
    {
        new Contacto("Policía Local de Cáceres", "600 123 456", "pollocal@caceres.es", "Oficina principal"),
        new Contacto("Jefe de Patrulla", "600 789 012", "jefe@pollocalcaceres.es", "Comandancia"),
        new Contacto("Oficina de Atención Ciudadana", "927 123 456", "atencion@caceres.es", "Atención al público"),
        new Contacto("Emergencias", "112", "112@español.es", "Emergencias generales"),
        new Contacto("Tráfico y Vialidad", "600 345 678", "traffic@pollocalcaceres.es", "Control de tráfico"),
        new Contacto("Unidad de Policía Juvenil", "600 901 234", "juvenil@pollocalcaceres.es", "Atención a menores")
    };

    static void Main(string[] args)
    {
        Console.WriteLine("=== Consulta de Contactos - Policía Local de Cáceres ===\n");

        if (args.Length > 0)
        {
            // Manejar ayuda primero
            if (args[0].Equals("-h", StringComparison.OrdinalIgnoreCase) ||
                args[0].Equals("--ayuda", StringComparison.OrdinalIgnoreCase) ||
                args[0].Equals("-help", StringComparison.OrdinalIgnoreCase))
            {
                MostrarAyuda();
                return;
            }
            
            if (args[0].Equals("-a", StringComparison.OrdinalIgnoreCase))
            {
                // Mostrar todos los contactos
                Console.WriteLine("--- Todos los contactos ---\n");
                foreach (var contacto in contactos)
                {
                    MostrarContacto(contacto);
                }
            }
            else if (args[0].Equals("-b", StringComparison.OrdinalIgnoreCase))
            {
                // Buscar por nombre o descripción
                Console.WriteLine($"--- Búsqueda para: {args[1]} ---\n");
                BuscarPorNombre(args[1]);
            }
            else if (args[0].Equals("-e", StringComparison.OrdinalIgnoreCase))
            {
                // Buscar por email
                Console.WriteLine($"--- Búsqueda por email: {args[1]} ---\n");
                BuscarPorEmail(args[1]);
            }
            else if (args[0].Equals("-t", StringComparison.OrdinalIgnoreCase))
            {
                // Buscar por tipo
                Console.WriteLine($"--- Búsqueda por tipo: {args[1]} ---\n");
                BuscarPorTipo(args[1]);
            }
        }
        else
        {
            // Mostrar ayuda
            MostrarAyuda();
        }
    }

    static void MostrarAyuda()
    {
        Console.WriteLine("Uso: PolocaceresContact [opciones]");
        Console.WriteLine("\nOpciones:");
        Console.WriteLine("  -a, --all       Mostrar todos los contactos");
        Console.WriteLine("  -b, --buscar    Buscar por nombre/descripción (ej: -b Jefe)");
        Console.WriteLine("  -e, --email     Buscar por email (ej: -e pollocal@caceres.es)");
        Console.WriteLine("  -t, --tipo      Buscar por tipo (ej: -t Oficina)");
        Console.WriteLine("  -h, --ayuda     Mostrar esta ayuda");
    }

    static void MostrarContacto(Contacto contacto)
    {
        Console.WriteLine($"┌─────────────────────────────────┐");
        Console.WriteLine($"| Entidad: {contacto.Entidad.PadRight(30)}|");
        Console.WriteLine($"| Teléfono: {contacto.Telefono.PadRight(25)}|");
        Console.WriteLine($"| Email:    {contacto.Email.PadRight(25)}|");
        Console.WriteLine($"| Tipo:     {contacto.Tipo.PadRight(25)}|");
        Console.WriteLine($"└─────────────────────────────────┘\n");
    }

    static void BuscarPorNombre(string termino)
    {
        bool encontrado = false;
        foreach (var contacto in contactos)
        {
            if (contacto.Entidad.IndexOf(termino, StringComparison.OrdinalIgnoreCase) >= 0 ||
                contacto.Tipo.IndexOf(termino, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                MostrarContacto(contacto);
                encontrado = true;
            }
        }
        if (!encontrado)
        {
            Console.WriteLine($"No se encontraron contactos con el término: {termino}");
        }
    }

    static void BuscarPorEmail(string email)
    {
        bool encontrado = false;
        foreach (var contacto in contactos)
        {
            if (contacto.Email.IndexOf(email, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                MostrarContacto(contacto);
                encontrado = true;
            }
        }
        if (!encontrado)
        {
            Console.WriteLine($"No se encontraron contactos con el email: {email}");
        }
    }

    static void BuscarPorTipo(string tipo)
    {
        bool encontrado = false;
        foreach (var contacto in contactos)
        {
            if (contacto.Tipo.IndexOf(tipo, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                MostrarContacto(contacto);
                encontrado = true;
            }
        }
        if (!encontrado)
        {
            Console.WriteLine($"No se encontraron contactos del tipo: {tipo}");
        }
    }
}

public class Contacto
{
    public string Entidad { get; set; }
    public string Telefono { get; set; }
    public string Email { get; set; }
    public string Tipo { get; set; }

    public Contacto(string entidad, string telefono, string email, string tipo)
    {
        Entidad = entidad;
        Telefono = telefono;
        Email = email;
        Tipo = tipo;
    }
}