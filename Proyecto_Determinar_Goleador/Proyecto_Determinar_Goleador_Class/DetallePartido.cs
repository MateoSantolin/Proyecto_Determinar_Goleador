using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Determinar_Goleador_Class
{
    public class DetallePartido
    {
        private List<GolesPartido> _Goles;
        public DetallePartido()
        {
            _Goles = new List<GolesPartido>();
        }
        public void AgregarGol(GolesPartido gol)
        {
            _Goles.Add(gol);
        } 
        public List<GolesPartido> Goles
        {
            get { return _Goles; }
        }
    }
}
