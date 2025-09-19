using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Determinar_Goleador_Class
{
    public class Goleador
    {
        string _Nombre;
        int _CantidadGoles;
        double _PromedioGoles;
        public Goleador(string nombre)
        {
            _Nombre = nombre;
            _CantidadGoles = 0;
            _PromedioGoles = 0;

        }
        public string Nombre
        {
            get { return _Nombre; }
        }
        public int CantidadGoles
        {
            get { return _CantidadGoles; }
            
        }
        public double PromedioGoles
        {
            get { return _PromedioGoles; }

        }
        public void Gol(int goles)
        {
            _CantidadGoles = goles;
        }
        public void PromedediGol(double promedioGol)
        {
           _PromedioGoles = promedioGol; 
        }
        public override string ToString()
        {
            return $"El goleador es: {_Nombre}, con {_CantidadGoles} goles y un promedio de {_PromedioGoles} goles por partido";
        }
    }
}
