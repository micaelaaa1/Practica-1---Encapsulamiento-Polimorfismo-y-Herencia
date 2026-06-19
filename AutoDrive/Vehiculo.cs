using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoDrive
{
    internal class Vehiculo
    {
        private string _marca;

        public string Marca
        {
            get { return _marca; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    _marca = "Marca Genérica";
                }
                else
                {
                    _marca = value;
                }
            }
        }

        public virtual string Arrancar()
        {
            return $"El vehículo de marca {Marca} ha encendido el motor.";
        }
    }
}
