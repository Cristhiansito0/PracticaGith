using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E07_POO_GUAJANCRISTHIAN
{
    public class PRefrigerado : Producto
    {
        private string codsupervisionAlimentaria;
        private double temperaturaRecomendada;
        private bool refrigerado;
        public PRefrigerado(string nombre, Fecha fechaEnvasado, int numeroLote, Fecha fechaCaducidad, string paisOrigen, string codsupervisionAlimentaria, double temperaturaRecomendada)
            : base(nombre, fechaEnvasado, numeroLote, fechaCaducidad, paisOrigen)
        {
            this.codsupervisionAlimentaria = codsupervisionAlimentaria;
            this.temperaturaRecomendada = temperaturaRecomendada;
            this.refrigerado = false;
        }
        public string CodsupervisionAlimentaria
        {
            get { return this.codsupervisionAlimentaria; }
            set { this.codsupervisionAlimentaria = value; }
        }
        public double TemperaturaRecomendada
        {
            get { return this.temperaturaRecomendada; }
            set { this.temperaturaRecomendada = value; }
        }
        public void Refrigerar()
        {
            this.refrigerado = true;
        }
        public void Desrefrigerar()
        {
            this.refrigerado = false;
        }

        public override string MostrarInformacion()
        {
            return "Producto Refrigerado: " + this.Nombre + "\n" +
            "Fecha de Envasado: " + this.FechaEnvasado.ToString() + "\n" +
            "Numero de Lote: " + this.NumeroLote + "\n" +
            "Fecha de Caducidad: " + this.FechaCaducidad.ToString() + "\n" +
            "Pais de Origen: " + this.PaisOrigen + "\n" +
            "Codigo de Supervisión Alimentaria: " + this.CodsupervisionAlimentaria + "\n" +
            "Temperatura Recomendada: " + this.TemperaturaRecomendada + "°C" + "\n" +
            "Estado: "+ (this.refrigerado ? "Refrigerado" : "No Refrigerado") + "\n";
        }
    }
}
