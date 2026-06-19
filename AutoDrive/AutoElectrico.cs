using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AutoDrive
{
    internal class AutoElectrico : Vehiculo
    {
        public int Autonomia { get; set; }

        public override string Arrancar()
        {
            return $"[⚡ Eléctrico] {Marca} arranca en silencio absoluto. Autonomía disponible: {Autonomia} km.";
        }
    }
}
