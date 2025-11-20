using PPAI2025DiseñoMasivo.Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PPAI2025DiseñoMasivo.Patrones
{
    internal abstract class Collection
    {
        public abstract IIterator<EventoSismico> CreateIterator();
        public abstract void Agregar(EventoSismico item);
        public abstract void AgregarLista(List<EventoSismico> items);
        public abstract EventoSismico Index(int index);
        public abstract int Count();
        public abstract int Posicion();
    }
}
