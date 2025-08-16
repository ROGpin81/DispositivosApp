namespace DispositivosApp
{
    public class Laptop : IDispositivoElectronico
    {
        // Propiedades
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public bool EstaEncendido { get; private set; }

        private int _nivelBateria;
        public int NivelBateria
        {
            get => _nivelBateria;
            set => _nivelBateria = Math.Clamp(value, 0, 100);
        }

        // Constructor
        public Laptop(string marca, string modelo, int nivelBateria = 100, bool estaEncendido = false)
        {
            Marca = marca;
            Modelo = modelo;
            NivelBateria = nivelBateria;
            EstaEncendido = estaEncendido;
        }

        // Implementación de la interfaz
        public void Encender()
        {
            if (EstaEncendido)
            {
                Console.WriteLine($" {Marca} {Modelo} ya estaba encendida.");
                return;
            }

            if (NivelBateria <= 0)
            {
                Console.WriteLine($" {Marca} {Modelo} no puede encender: batería al {NivelBateria}%.");
                return;
            }

            EstaEncendido = true;
            Console.WriteLine($" {Marca} {Modelo} encendida. Batería: {NivelBateria}%.");
        }

        public void Apagar()
        {
            if (!EstaEncendido)
            {
                Console.WriteLine($" {Marca} {Modelo} ya estaba apagada.");
                return;
            }

            EstaEncendido = false;
            Console.WriteLine($" {Marca} {Modelo} apagada.");
        }

        public void MostrarEstado()
        {
            string estado = EstaEncendido ? "ENCENDIDA" : "APAGADA";
            Console.WriteLine($" Laptop: {Marca} {Modelo} | Estado: {estado} | Batería: {NivelBateria}%");
        }
    }
}

