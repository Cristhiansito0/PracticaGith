using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E07_POO_GUAJANCRISTHIAN
{
    public class PCongeladoNitrogeno : PCongelado
    {
        private int tiempoExposicionNitrogeno;
        public PCongeladoNitrogeno(string nombre, Fecha fechaEnvasado, int numeroLote, Fecha fechaCaducidad, string paisOrigen, double temperaturaRecomendada, int tiempoExposicionNitrogeno)
            : base(nombre, fechaEnvasado, numeroLote, fechaCaducidad, paisOrigen, temperaturaRecomendada)
        {
            this.tiempoExposicionNitrogeno = tiempoExposicionNitrogeno;
        }
        public int TiempoExposicionNitrogeno
        {
            get { return this.tiempoExposicionNitrogeno; }
            set { this.tiempoExposicionNitrogeno = value; }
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
            return "Producto Congelado Nitrogeno: " + this.Nombre + "\n" + base.MostrarInformacion() +
                   "Tiempo de Exposicion al Nitrogeno: " + this.TiempoExposicionNitrogeno + " segundos\n";
        }
    }
}
