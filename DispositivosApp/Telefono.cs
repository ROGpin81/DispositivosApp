namespace DispositivosApp
{
    public class Telefono : IDispositivoElectronico
    {
        // Propiedades
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public bool EstaEncendido { get; private set; }

        // Constructor
        public Telefono(string marca, string modelo, bool estaEncendido = false)
        {
            Marca = marca;
            Modelo = modelo;
            EstaEncendido = estaEncendido;
        }

        // Implementación de la interfaz
        public void Encender()
        {
            if (!EstaEncendido)
            {
                EstaEncendido = true;
                Console.WriteLine($" {Marca} {Modelo} encendido.");
            }
            else
            {
                Console.WriteLine($" {Marca} {Modelo} ya estaba encendido.");
            }
        }

        public void Apagar()
        {
            if (EstaEncendido)
            {
                EstaEncendido = false;
                Console.WriteLine($" {Marca} {Modelo} apagado.");
            }
            else
            {
                Console.WriteLine($" {Marca} {Modelo} ya estaba apagado.");
            }
        }

        public void MostrarEstado()
        {
            string estado = EstaEncendido ? "ENCENDIDO" : "APAGADO";
            Console.WriteLine($" Teléfono: {Marca} {Modelo} | Estado: {estado}");
        }
    }
}

