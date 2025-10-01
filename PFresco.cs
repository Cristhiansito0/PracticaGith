using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E07_POO_GUAJANCRISTHIAN
{
    public class PFresco : Producto
    {
        public PFresco(string nombre, Fecha fechaEnvasado, int numeroLote, Fecha fechaCaducidad, string paisOrigen)
            : base(nombre, fechaEnvasado, numeroLote, fechaCaducidad, paisOrigen)
        {
        }

        public override string MostrarInformacion()
        {
            return "Producto Fresco: "+this.Nombre + "\n" +
                   "Fecha de Envasado: " + this.FechaEnvasado.ToString() + "\n" +
                   "Numero de Lote: " + this.NumeroLote + "\n" +
                   "Fecha de Caducidad: " + this.FechaCaducidad.ToString() + "\n" +
                   "Pais de Origen: " + this.PaisOrigen;
        }
        
    }
}
