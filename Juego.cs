using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Collections;


namespace ExamenPromedioUno
{
    internal class Juego
    {
        Jugador jugador;
        List<Enemigo> enemigos;
        int vidaJ, danioJ;
        int canE, vidaE, danioE;
        public Juego()
        {
            jugador = new Jugador(0, 0);
            enemigos = new List<Enemigo>();
        }

        void CrearPersonaje()
        {
            int vida = 0, danioI = 0;
            while (true)
            {
                Console.WriteLine("Ingrese la vida que tendrá su jugador: ");
                vida = int.Parse(Console.ReadLine());
                vidaJ = vida;
                if (vida <= 100 && vida > 0)
                    break;
            }
            while (true)
            {
                Console.WriteLine("Ingrese el danio que hará: ");
                danioI = int.Parse(Console.ReadLine());
                danioJ = danioI;
                if (danioI <= 100 && danioI > 0)
                    break;
            }
            jugador = new Jugador(vida, danioI);
            Console.WriteLine("Felicidades! has creado a tu personaje");
            Console.WriteLine($"Las estadisticas de tu personaje son: vida {vida}, danio: {danioI}");
            Console.WriteLine("Presiona ENTER para continuar");
            Console.ReadLine();
        }
        void CreacionEnemigos(int cantidad, int vida, int danioI)
        {
            for (int i = 0; i < cantidad; i++)
            {
                enemigos.Add(new Enemigo(vida, danioI));
            }
        }
        void EstadisticasEnemigos()
        {
            int cantidad = 0, vida = 0, danioI = 0;
            Console.WriteLine("Ingrese la cantidad de enemigos que habrán: ");
            cantidad = int.Parse(Console.ReadLine());
            canE = cantidad;
            Console.WriteLine("Ingrese la cantidad de vida que tendrán los enemigos:  ");
            vida = int.Parse(Console.ReadLine());
            vidaE = vida;
            Console.WriteLine("Ingrese la cantidad de danio que tendrán los enemigos:  ");
            danioI = int.Parse(Console.ReadLine());
            danioE = danioI;
            CreacionEnemigos(cantidad, vida, danioI);
        }
        void DatosDeJuego()
        {
            Console.WriteLine("¡Combate!");
            for (int i = 0; i < enemigos.Count(); i++)
            {
                Console.WriteLine($"Enemigo{i}, vida: {enemigos[i].Vida}, Danio: {enemigos[i].danio}");
            }
            Console.WriteLine($"Jugador, vida:{jugador.Vida}, danio: {jugador.danio}");
        }
        void Gameplay()
        {
            bool seguir = true;
            bool reiniciar = true;
            while (reiniciar) {

                while (seguir)
                {
                    int numero = 0;
                    bool turnoJugador = true;
                    while (turnoJugador)
                    {
                        DatosDeJuego();
                       
                        if (TodosMuertos())
                        {
                            turnoJugador = false;
                            reiniciar = YouWin();
                            seguir = false;
                            //Console.WriteLine(reiniciar);
                            Console.ReadLine();
                            break;
                        }
                        Console.WriteLine("Turno del jugador: elige el numero del enemigo que desea atacar:");
                        if (int.TryParse(Console.ReadLine(), out numero))
                        {
                            
                            if (numero <= enemigos.Count - 1 && numero >= 0)
                            {
                                if (enemigos[numero].Vida > 0)
                                {
                                    enemigos[numero].Vida = jugador.danio;
                                    Console.WriteLine($"Se hizo danio correctamente al enemigo: {numero}");
                                    turnoJugador = false;
                                }
                                else 
                                {
                                    Console.WriteLine("El enemigo esta muerto! pierdes un turno!");
                                }
                            }
                            else
                            {
                                Console.WriteLine("El numero ingresado esta fuera del rango");
                                turnoJugador = false;
                            }
                        }
                        else
                        {
                            Console.WriteLine("No se puede reconocer el numero, vuelve a intentarlo");
                            turnoJugador = false;
                        }
                    }

                    jugador.Vida = enemigos[0].danio;
                    turnoJugador = true;
                    Console.WriteLine($"Se inflingió danio al jugador!{enemigos[0].danio}, la vida actual es: {jugador.Vida}");
                    if (jugador.Vida <= 0)
                    {
                        reiniciar = GameOver();
                        seguir = false;
                        //Console.WriteLine(reiniciar);
                        Console.ReadLine();
                    }
                    Console.Clear();
                    
                }
                if (reiniciar)
                {
                    seguir = true;
                    Reiniciar(vidaJ, danioJ, canE, vidaE, danioE);
                }

            }
            Console.WriteLine("¡Gracias por jugar!");
            Console.WriteLine("Presione ENTER para salir del juego");
            Console.ReadLine();



        }
        bool TodosMuertos() 
        {
            //int can = 0;
            int ind = 0;
            foreach (var enemigo in enemigos)
            {
                if (enemigo.Vida > 0)
                {
                    break;
                }
                else
                {
                    enemigos[ind].Vivo = false;
                }

                ind++;
            }
            foreach (var enemigo in enemigos)
            {
                if (enemigos.FindAll(x => x.Vivo == true).Count == 0)
                {
                    return true;
                }
            }
            return false;

            
        }
        void Reiniciar(int vidaJ, int danioJ,int canE, int vidaE, int danioE) 
        {

            jugador = new Jugador(vidaJ, danioJ);
            enemigos = new List<Enemigo>();
            CreacionEnemigos(canE, vidaE, danioE);

        }
        bool GameOver()
        {
            string res = "";
            Console.WriteLine("¡Gameover!");
            Console.WriteLine("Vuelva a intentarlo...");
            Console.WriteLine("Desea reiniciar la partida?");
            res = Console.ReadLine();
            if (res.ToLower() == "si")
            {
                return true;
            }
            else if (res.ToLower() == "no")
            {
                return false;
            }
            else
            {
                return false;
            }
        }
        bool YouWin() 
        {
            string res = "";
            Console.WriteLine("¡Felicitaciones! derrotaste a todos los enemigos");
            Console.WriteLine("Desea reiniciar la partida?");
            res = Console.ReadLine();
            if (res.ToLower() == "si")
            {
                return true;
            }
            else if (res.ToLower() == "no")
            {
                return false;
            }
            else 
            {
                return false;
            }
        }
        public void RUN() 
        {
            Console.WriteLine("¿Bienvenido a mi juego!");
            Console.WriteLine("Pasaremos con la creacion de tu personaje, presione ENTER para continuar");
            Console.ReadLine();
            CrearPersonaje();
            Console.WriteLine("¡Ahora le toca a los enemigos!");
            EstadisticasEnemigos();
            Console.WriteLine("¡Bien hecho! ahora pasaremos al gameplay por turnos, buena suerte...");
            Console.WriteLine("Presione Enter para continuar");
            Console.ReadLine();
            Console.Clear();
            Gameplay();

        }

    }
}

                  