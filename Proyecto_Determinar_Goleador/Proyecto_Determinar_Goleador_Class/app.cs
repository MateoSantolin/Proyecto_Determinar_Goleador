using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Determinar_Goleador_Class
{
    public class app
    {
        public static Goleador BuscarGoleador(List<DetallePartido> partidos,List<string> nombresJugadores)
        {
            Goleador goleador = null;
            int maxGoles = 0;
            List<Goleador> listaGoleadores = new List<Goleador>();
            int cantidadPartidos = partidos.Count;
            foreach (string Jugador in nombresJugadores)
            {
               int goles = 0;
                {
                    foreach(DetallePartido p in partidos)
                    {
                        
                        foreach (GolesPartido g in p.Goles)
                        {
                            if(g.Jugador == Jugador)
                            {
                                goles = goles + 1;
                            }
                        }
                    }
                }
                double promedio = (double)goles / cantidadPartidos;
                Goleador nuevoGoleador = new Goleador(Jugador);
                nuevoGoleador.Gol(goles);
                nuevoGoleador.PromedediGol(promedio);
                listaGoleadores.Add(nuevoGoleador);

            }
            foreach(Goleador g in listaGoleadores)
            {
                if(g.CantidadGoles > maxGoles)
                {
                    maxGoles = g.CantidadGoles;
                    goleador = g;
                }
            }
            


            return  goleador;
        }
    }
}
