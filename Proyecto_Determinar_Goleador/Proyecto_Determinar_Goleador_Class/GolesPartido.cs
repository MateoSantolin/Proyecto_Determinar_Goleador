using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Determinar_Goleador_Class
{
    public class GolesPartido
    {
        private int _Minuto;
        private string _Jugador;
        public GolesPartido(int minuto, string jugador)
        {
            _Minuto = minuto;
            _Jugador = jugador;
        }
        public int Minuto
        {
            get { return _Minuto; }
            
        }
        public string Jugador
        {
            get { return _Jugador; }
        }

    }
}
