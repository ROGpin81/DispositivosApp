using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DispositivosApp
{
    // Contrato: todo dispositivo debe poder encender, apagar y mostrar su estado
    public interface IDispositivoElectronico
    {
        void Encender();
        void Apagar();
        void MostrarEstado();
    }
}
