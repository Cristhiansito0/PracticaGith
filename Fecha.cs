using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E07_POO_GUAJANCRISTHIAN
{
    public class Fecha
    {
        private int dia;
        private int mes;
        private int anio;

        public Fecha(int dia, int mes, int anio)
        {
            this.dia = dia;
            this.mes = mes;
            this.anio = anio;
        }   

        public int Dia
        {
            get { return this.dia; }
            set { this.dia = value; }
        }
        public int Mes
        {
            get { return this.mes; }
            set { this.mes = value; }
        }
        public int Anio
        {
            get { return this.anio; }
            set { this.anio = value; }
        }

        public override string ToString()
        {
            return this.dia+"/"+this.mes+"/"+this.anio;
        }
    }
}
