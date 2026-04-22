// See https://aka.ms/new-console-template for more information
using System.Linq.Expressions;


Console.WriteLine("Bienvenido al IGSS");
Dictionary<int, Paciente> pacientes = new Dictionary<int, Paciente>();
int opcion1;
do
{

    Console.ReadLine();
    opcion1 = atajos.Opcion("Selecione una opcion",
        "1) agreagr paciente",
        "2)ver datos del paciente",
        "3) salir");
    switch (opcion1)
    {
        case 1:
            int ID;
            Paciente p;
            ID = atajos.LeerEntero("Ingrese ID");
            p = atajos.Agregar();
            pacientes.Add(ID, p);

            break;
        case 2:
            atajos.Leerinformacion(pacientes);
            break;
        case 3:
            Console.WriteLine("Gracias por usar el programa");
            break;
        default:
            Console.WriteLine("Opcion no valida, intente de nuevo");
            break;

    }
    Console.ReadKey();
} while (opcion1 != 3);

class Paciente
{
    private string nombre;

    public string Nombre
    {
        get { return nombre; }
        set
        {
            if (value.Length > 3) nombre = value;
            else Console.WriteLine("el nombre no se puede agregar ya que no cumple con mas de 3 caracteres");
        }
    }
    private string dPI;

    public string DPI
    {
        get { return dPI; }
        set
        {
            if (value.Length == 13) dPI = value;
            else Console.WriteLine("el DPI no se puede agregar ya que no cumple con mas de 13 caracteres");
        }
    }

    private string telefono;

    public string Telefono
    {
        get { return telefono; }
        set
        {
            if (value.Length == 8) telefono = value;
            else Console.WriteLine("El numero de telefono  no se puede agregar ya que no cumple almenos 8 caracteres");
        }
    }
    private int edad;

    public int Edad
    {
        get { return edad; }
        set
        {
            if (value > 0)
                edad = value;
            else Console.WriteLine("La edad debe ser mayor a 0 ");
        }
    }


    public Paciente(string nombre, string dpi,
    string telefono, int edad)
    {
        this.Nombre = nombre;
        this.DPI = dpi;
        this.Telefono = telefono;
        this.Edad = edad;
    }
    public void MostrarInformacion()
    {
        Console.WriteLine();
        Console.WriteLine("DATOS DEL paciente");
        Console.WriteLine("Nombre: " + nombre);
        Console.WriteLine("DPI: " + dPI);
        Console.WriteLine("Telefono: " + telefono);
        Console.WriteLine("Edad: " + edad);
    }
    public string DevolverDatos()
    {
        return "el nombre del paciente es:" + nombre + Environment.NewLine +
        "Numero de DPI es:" + dPI + Environment.NewLine +
        "Numero de telefono" + telefono + Environment.NewLine +
        "Edad del paciente" + edad + Environment.NewLine +
       "------------------Gracias por registrar---------" + Environment.NewLine;
    }
    public void GuardarEnArchivos (string ruta)
    { File.AppendAllText(ruta, DevolverDatos()); }
        
}
class atajos
{
    static public Paciente Agregar()
    {
        string ruta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Pacientes del IGGS");
        string nombre; string dPI;
        string telefono; int edad; bool edadValida;
        Console.WriteLine("REGISTRO DE Pacient");
        Console.WriteLine();
        do
        {
            Console.Write("Ingrese el nombre: ");
            nombre = Console.ReadLine();
            if (string.IsNullOrEmpty(nombre) || nombre.Length <= 3)
            {
                Console.WriteLine("El nombre no puede estar vacío y debe tener más de 3 caracteres. Intente de nuevo.");
            }
        } while (string.IsNullOrEmpty(nombre) || nombre.Length <= 3);
        do
        {
            Console.Write("Ingrese el DPI: ");
            dPI = Console.ReadLine();
            if (string.IsNullOrEmpty(dPI) || dPI.Length != 13)
            {
                Console.WriteLine("El DPI no puede estar vacío y debe tener exactamente 9 caracteres. Intente de nuevo.");
            }
        } while (string.IsNullOrEmpty(dPI) || dPI.Length != 13);
        do
        {
            Console.Write("Ingrese telefono: ");
            telefono = Console.ReadLine();
            if (string.IsNullOrEmpty(telefono) || telefono.Length != 8)
            {
                Console.WriteLine("El telefono no puede estar vacío y debe tener exactamente 7 caracteres. Intente de nuevo.");
            }
        } while (string.IsNullOrEmpty(telefono) || telefono.Length != 8);
        do
        {
            Console.Write("Ingrese la edad: ");
            edadValida = int.TryParse(Console.ReadLine(), out edad);
            if (!edadValida || edad < 0)
            {
                Console.WriteLine("Edad no válida. Intente de nuevo.");
                edadValida = false;
            }
        } while (!edadValida);
        Paciente e1 = new Paciente(nombre, dPI, telefono, edad);
        e1.MostrarInformacion();
        e1.GuardarEnArchivos(ruta);
        Console.WriteLine("Paciente registrado correctamente, Archivo guardado en : " + ruta);
        return e1;
    }
    static public int Opcion(params string[] mensajes)
    {
        int opcion;
        while (true)
        {
            Console.Clear();
            if (mensajes != null)
            {
                foreach (var m in mensajes)
                {
                    Console.WriteLine(m);
                }
            }
            opcion = int.Parse(Console.ReadLine());

            return opcion;
        }
    }

    public static int LeerEntero(string mensaje)
    {
        int valor;
        bool esENtero = true;
        do
        {
            Console.Clear();
            Console.WriteLine(mensaje);

            if (int.TryParse(Console.ReadLine(), out valor) && valor > 0)
                return valor;
            else

                Console.WriteLine("Error: ingrese un número válido");
            esENtero = false; return 0;
            Console.ReadKey();
        } while (!esENtero);
    }
    public static void Leerinformacion(Dictionary<int, Paciente> pacientes)
    {
        int ID = atajos.LeerEntero("ingrese ID del paciente que quiera buscar");
        if (pacientes.ContainsKey(ID))
        {
            pacientes[ID].MostrarInformacion();
        }
        else
        {
            Console.WriteLine("No se encontró un paciente con ese ID.");

        }
    }
}
