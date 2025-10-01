using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E07_POO_GUAJANCRISTHIAN
{
    public class PCongeladoAgua : PCongelado
    {
        private double salinidad;

        public PCongeladoAgua(string nombre, Fecha fechaEnvasado, int numeroLote, Fecha fechaCaducidad, string paisOrigen, double temperaturaRecomendada, double salinidad)
            : base(nombre, fechaEnvasado, numeroLote, fechaCaducidad, paisOrigen, temperaturaRecomendada)
        {
            this.salinidad = salinidad;
        }
        public double Salinidad
        {
            get { return this.salinidad; }
            set { this.salinidad = value; }
        }

        public override void Congelar()
        {
            base.Congelado = true;
        }
        public override void Descongelar()
        {
            base.Congelado = false;
        }
        public override string MostrarInformacion()
        {
            return "Producto Congelado Agua: " + this.Nombre + "\n" + base.MostrarInformacion() +
                   "Salinidad: " + this.Salinidad + "g/L\n";
        }
    }
}
