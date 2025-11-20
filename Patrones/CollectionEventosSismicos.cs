using PPAI2025DiseñoMasivo.Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PPAI2025DiseñoMasivo.Patrones
{
    internal class CollectionEventosSismicos : Collection
    {
        private readonly List<EventoSismico> _listaItems = new();
        private int _posicion;

        public CollectionEventosSismicos() { }

        public CollectionEventosSismicos(IEnumerable<EventoSismico> eventos)
        {
            if (eventos != null) _listaItems.AddRange(eventos);
        }

        public override IIterator<EventoSismico> CreateIterator()
        {
            // devolvemos el iterador CONCRETO y tipado para eventos
            return new EventoSismicoIterator(this);
        }

        public override void Agregar(EventoSismico item) => _listaItems.Add(item);

        public override void AgregarLista(List<EventoSismico> items)
        {
            if (items != null && items.Count > 0) _listaItems.AddRange(items);
        }

        public override EventoSismico Index(int index)
        {
            _posicion = index;
            return _listaItems[index];
        }

        public override int Count() => _listaItems.Count;

        public override int Posicion() => _posicion;

        // helpers para el iterador
        internal int InternalCount => _listaItems.Count;
        internal EventoSismico InternalAt(int i) => _listaItems[i];
    }
}
