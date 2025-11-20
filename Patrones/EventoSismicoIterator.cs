using PPAI2025DiseñoMasivo.Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PPAI2025DiseñoMasivo.Patrones
{
    internal class EventoSismicoIterator : IIterator<EventoSismico>
    {
        private readonly CollectionEventosSismicos _agg;
        private int _index;              // -1 => antes del primero
        private EventoSismico? _actual;  // caché

        public EventoSismicoIterator(CollectionEventosSismicos agregado)
        {
            _agg = agregado;
            _index = -1;
        }

        public void Primero()
        {
            if (_agg.InternalCount == 0)
            {
                _index = 0;              // queda en fin
                _actual = default;
                return;
            }
            _index = 0;
            _actual = _agg.InternalAt(_index);
        }

        public void Siguiente()
        {
            // si ya está después del último, no hagas nada
            if (IsDone()) return;

            // avanzar
            var next = _index + 1;
            if (next < _agg.InternalCount)
            {
                _index = next;
                _actual = _agg.InternalAt(_index);
            }
            else
            {
                // marcar fin: índice = Count (no hay Current válido)
                _index = _agg.InternalCount;
                _actual = default;
            }
        }

        public bool IsDone() => _index >= _agg.InternalCount;

        public EventoSismico CurrentEvento()
        {
            if (IsDone()) throw new InvalidOperationException("Iterador en fin.");
            return _actual!;
        }

        // Si querés “saltear” por filtro, dejalo así
        public bool comprobarFiltro()
        {
            // ejemplo de filtro: avanzar hasta encontrar uno NO auto-detectado
            return (!IsDone() && _agg.InternalAt(_index).obtenerEventosSismicos());
            
        }
    }
}

