using DispositivosApp;

internal class Program
{
    private static void Main()
    {
        // Instancias con datos precargados
        var telefono = new Telefono("Samsung", "Galaxy S23");
        var laptop = new Laptop("Dell", "XPS 15", nivelBateria: 65);

        // 1) Estado inicial
        Console.WriteLine("== ESTADO INICIAL ==");
        telefono.MostrarEstado();
        laptop.MostrarEstado();

        // 2) Encender
        Console.WriteLine("\n== ENCENDER ==");
        telefono.Encender();
        laptop.Encender();

        // 3) Estado tras encender
        Console.WriteLine("\n== ESTADO DESPUÉS DE ENCENDER ==");
        telefono.MostrarEstado();
        laptop.MostrarEstado();

        // 4) Apagar
        Console.WriteLine("\n== APAGAR ==");
        telefono.Apagar();
        laptop.Apagar();

        // 5) Estado final
        Console.WriteLine("\n== ESTADO FINAL ==");
        telefono.MostrarEstado();
        laptop.MostrarEstado();
    }
}

