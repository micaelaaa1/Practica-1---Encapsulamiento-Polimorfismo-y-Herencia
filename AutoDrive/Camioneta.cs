using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AutoDrive
{
    internal class Camioneta : Vehiculo
    {
        public bool Traccion4x4 { get; set; }
        public override string Arrancar()
        {
            string estadoTraccion = Traccion4x4 ? "activada" : "desactivada";
            return $"[🛻 Camioneta] {Marca} ruge con fuerza al arrancar. Tracción 4x4 {estadoTraccion}.";
        }
    }
}
