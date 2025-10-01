using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E07_POO_GUAJANCRISTHIAN
{
    internal class PCongeladoAire : PCongelado
    {
        private double nitrogeno;
        private double oxigeno;
        private double dioxidoCarbono;
        private double vaporAgua;

        public PCongeladoAire(string nombre, Fecha fechaEnvasado, int numeroLote, Fecha fechaCaducidad, string paisOrigen, double temperaturaRecomendada, double nitrogeno, double oxigeno, double dioxidoCarbono, double vaporAgua)
            : base(nombre, fechaEnvasado, numeroLote, fechaCaducidad, paisOrigen, temperaturaRecomendada)
        {
            this.nitrogeno = nitrogeno;
            this.oxigeno = oxigeno;
            this.dioxidoCarbono = dioxidoCarbono;
            this.vaporAgua = vaporAgua;
        }
        public double Nitrogeno
        {
            get { return this.nitrogeno; }
            set { this.nitrogeno = value; }
        }
        public double Oxigeno
        {
            get { return this.oxigeno; }
            set { this.oxigeno = value; }
        }
        public double DioxidoCarbono
        {
            get { return this.dioxidoCarbono; }
            set { this.dioxidoCarbono = value; }
        }
        public double VaporAgua
        {
            get { return this.vaporAgua; }
            set { this.vaporAgua = value; }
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
            return "Producto Congelado Aire: " + this.Nombre + "\n"+base.MostrarInformacion()+
                   "Nitrogeno: " + this.Nitrogeno + "%\n" +
                   "Oxigeno: " + this.Oxigeno + "%\n" +
                   "Dioxido de Carbono: " + this.DioxidoCarbono + "%\n" +
                   "Vapor de Agua: " + this.VaporAgua + "%\n";
        }
    }
}
