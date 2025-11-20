using PPAI2025DiseñoMasivo.Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PPAI2025DiseñoMasivo.Patrones
{
    internal interface IIterator<T>
    {
        void Primero();        // posiciona en el primer elemento
        void Siguiente();      // avanza (si ya está en el último, queda en 'fin')
        bool IsDone();         // true si pasó el último
        T CurrentEvento();     // elemento actual
        bool comprobarFiltro();// opcional: si usás filtro propio
    }
}
