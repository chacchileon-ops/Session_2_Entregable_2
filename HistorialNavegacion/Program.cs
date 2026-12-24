Console.WriteLine("== Historial Navegacion ==");

Stack<string> historial = new Stack<string>();

bool continuar = true;

while (continuar)
{

    Console.WriteLine("1. Visitar una página");
    Console.WriteLine("2. Retroceder a la página anterior");
    Console.WriteLine("3. Mostrar la página actual");
    Console.WriteLine("4. Mostrar el historial de navegación");
    Console.Write("selecciona una opcion: ");

    string opcion = Console.ReadLine();

    switch (opcion)
    {
        case "1": VisitarPagina(historial); break;
        case "2": Retroceder(historial); break;
        case "3": MostrarPaginaActual(historial); break;
        case "4": MostrarHistorial(historial); break;

        default:
            Console.WriteLine("Ingresa una opcion valida");
            break;
    }

    Console.WriteLine();
    Console.Write("Deseas continuar? (s/n): ");
    string respuesta = Console.ReadLine();
    continuar = respuesta?.ToLower() == "s";
    Console.WriteLine();
}
static void VisitarPagina(Stack<string> historial)
{
    Console.Write("URL o nombre de la página: ");
    string pagina = (Console.ReadLine() ?? "").Trim();

    if (pagina.Length == 0)
    {
        Console.WriteLine("La página no puede estar vacía.");
        return;
    }

    historial.Push(pagina);                      
    Console.WriteLine("Visitando: " + pagina);
}

static void Retroceder(Stack<string> historial)
{
    if (historial.Count < 2)
    {
        Console.WriteLine("No hay página anterior a la cual retroceder.");
        return;
    }

    historial.Pop();                           
    Console.WriteLine("Retrocediendo... página actual: " + historial.Peek());
}

static void MostrarPaginaActual(Stack<string> historial)
{
    if (historial.Count == 0)
    {
        Console.WriteLine("Aún no ha visitado ninguna página.");
        return;
    }

    Console.WriteLine("Página actual: " + historial.Peek());  
}

static void MostrarHistorial(Stack<string> historial)
{
    if (historial.Count == 0)
    {
        Console.WriteLine("El historial está vacío.");
        return;
    }

    Console.WriteLine("Historial (de la más reciente a la más antigua):");
    bool esActual = true;
    foreach (string pagina in historial)  
    {
        Console.WriteLine((esActual ? "  -> " : "     ") + pagina + (esActual ? "  (actual)" : ""));
        esActual = false;
    }
}