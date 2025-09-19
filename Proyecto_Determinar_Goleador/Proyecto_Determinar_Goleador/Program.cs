using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Proyecto_Determinar_Goleador_Class;

namespace Proyecto_Determinar_Goleador
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> jugadores = new List<string>() {"Messi","Mbappe","Neymar" };
            GolesPartido gol1 = new GolesPartido(10, "Messi");
            GolesPartido gol2 = new GolesPartido(35, "Messi");
            GolesPartido gol3 = new GolesPartido(50, "Neymar");
            
            DetallePartido partido1 = new DetallePartido();

            partido1.AgregarGol(gol1);
            partido1.AgregarGol(gol2);
            partido1.AgregarGol(gol3);

            GolesPartido gol4 = new GolesPartido(15, "Messi");
            GolesPartido gol5 = new GolesPartido(40, "Mbappe");
            GolesPartido gol6 = new GolesPartido(55, "Mbappe");
            DetallePartido partido2 = new DetallePartido();
            partido2.AgregarGol(gol4);
            partido2.AgregarGol(gol5);
            partido2.AgregarGol(gol6);
            List<DetallePartido> partidos = new List<DetallePartido>() { partido1, partido2 };

            app aplicacion = new app();
            Goleador goleadorTorneo  = app.BuscarGoleador(partidos, jugadores);
            Console.WriteLine(goleadorTorneo.ToString());


        }
    }
}
