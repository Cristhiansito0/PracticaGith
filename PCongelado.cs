using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E07_POO_GUAJANCRISTHIAN
{
    public abstract class PCongelado : Producto
    {
        private double temperaturaRecomendada;
        private bool congelado;

        public PCongelado(string nombre, Fecha fechaEnvasado, int numeroLote, Fecha fechaCaducidad, string paisOrigen, double temperaturaRecomendada)
            : base(nombre, fechaEnvasado, numeroLote, fechaCaducidad, paisOrigen)
        {
            this.temperaturaRecomendada = temperaturaRecomendada;
            this.congelado = false;
        }
        public double TemperaturaRecomendada
        {
            get { return this.temperaturaRecomendada; }
            set { this.temperaturaRecomendada = value; }
        }
        public bool Congelado
        {
            get { return this.congelado; }
            set { this.congelado = value; }
        }
        public override string MostrarInformacion()
        {
            return
            "Fecha de Envasado: " + this.FechaEnvasado.ToString() + "\n" +
            "Numero de Lote: " + this.NumeroLote + "\n" +
            "Fecha de Caducidad: " + this.FechaCaducidad.ToString() + "\n" +
            "Pais de Origen: " + this.PaisOrigen + "\n" +
                   "Temperatura Recomendada: " + this.TemperaturaRecomendada + "°C\n" +
                   "Estado: " + (this.Congelado ? "Congelado" : "No Congelado") + "\n";
        }
        public abstract void Congelar();
        public abstract void Descongelar();
    }
}
