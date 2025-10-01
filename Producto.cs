using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E07_POO_GUAJANCRISTHIAN
{
    public abstract class Producto
    {
        private string nombre;
        private Fecha fechaCaducidad;
        private int numeroLote;
        private Fecha fechaEnvasado;
        private string paisOrigen;

        public Producto(string nombre, Fecha fechaEnvasado, int numeroLote, Fecha fechaCaducidad, string paisOrigen)
        {
            this.nombre = nombre;
            this.fechaCaducidad = fechaCaducidad;
            this.numeroLote = numeroLote;
            this.fechaEnvasado = fechaEnvasado;
            this.paisOrigen = paisOrigen;
        }

        public string Nombre
        {
            get { return this.nombre; }
            set { this.nombre = value; }
        }

        public Fecha FechaCaducidad
        {
            get { return this.fechaCaducidad; }
            set { this.fechaCaducidad = value; }
        }
        public int NumeroLote
        {
            get { return this.numeroLote; }
            set { this.numeroLote = value; }
        }
        public Fecha FechaEnvasado
        {
            get { return this.fechaEnvasado; }
            set { this.fechaEnvasado = value; }
        }
        public string PaisOrigen
        {
            get { return this.paisOrigen; }
            set { this.paisOrigen = value; }
        }
        public abstract string MostrarInformacion();
    }
}
