// MECÁNICA DE COMBATE POR TURNOS Y CONSUMO DE ÍTEMS

/*
 Explicación de mecánicas:
 
 1. ATAQUE
 Debido a la presencia de enemigos que bloquean el paso del jugador y le ocasionan daño, el personaje puede atacar 
 haciendo uso de su espada, misma que conforme el paso de los niveles, el daño que causa va aumentando. 
 El jugador debe de estar en un cierto rango de cercanía para poder atacar al enemigo y dependiendo de la categoría 
 o nivel, la vida del enemigo y el propio daño de sus ataques irá aumentando también.

 2. CONSUMO DE ÍTEMS.
 El personaje podrá consumir dos ítems que le ofrecerán ventajas al jugador a lo largo del nivel. 
 No obstante, solo se contará con una cantidad reducida que no podrá recuperarse una vez se hayan utilizado y se generarán 
 de manera random. El máximo es de 2 por ambos objetos, ya sea uno de cada uno o dos de uno mismo y cero del otro.
 
 Los ítems son los siguientes:

 - Poción de Vida: La vida se restaurará una vez este ítem sea consumido, dependiendo del nivel, mayor será 
   la cantidad que regenere. En el nivel 1 será 20, en el 5 será 50 y en el 6 será 70. La cantidad de pociones es 
   limitada, en dado caso de que salgan dos, ambas regenerarán la misma cantidad de vida según el nivel.

 - Escudo de invulnerabilidad: Le ofrece al jugador, por una determinada cantidad de turnos, una completa invulnerabilidad 
   a cualquier ataque. Conforme se suba de nivel, la cantidad de turnos que esté activo, irá aumentando.
   En el nivel 1, estará activo un turno. En el nivel 5 serán dos turnos y en el nivel 6, tres turnos. 
   La cantidad de este escudo es limitada, en dado caso de recibir dos, ambos ofrecerán invulnerabilidad por la 
   misma cantidad de turnos dependiendo del nivel.

 */

const int VIDA_MAX_JUG = 200;
const int VIDA_ENM_BASE = 150;
const int DANO_ESPADA_BASE = 50;
const int DANO_ENM_BASE = 15;
const int CURACION_POCION = 20;
const int DURACION_ESCUDO = 1;
const int RANGO_COMBATE = 1;

var vidaJug = VIDA_MAX_JUG;
int pocion = 0;
int escudo = 0;
int turnosEscudo = 0;

Random rdm = new Random();

for (int i = 0; i < 2; i++)
{
    int itemAleatorio = rdm.Next(0, 2);
    if (itemAleatorio == 0)
    {
        pocion++;
    }
    else
    {
        escudo++;
    }
}

Console.WriteLine("  ");
Console.WriteLine("GOD'S LAST HOPE");
Console.WriteLine("La humanidad está condenada. Tú como el Arcángel Miguel deberás enfrentarte a toda clase de demoníacos enemigos durante tres niveles.");
Console.WriteLine("  ");
Console.WriteLine("Conforme avances de nivel, tu poder aumentará, pero el de tus enemigos también...");
Console.WriteLine("Se te serán otorgados dos objetos que te facilitarán tu victoria, los cuales son los siguientes:");
Console.WriteLine("  ");
Console.WriteLine("POCIÓN DE VIDA: Aumentará tu vida al ser consumida. Conforme avance cada nivel, su fuerza aumentará.");
Console.WriteLine("ESCUDO DE INVULNERABILIDAD: Te permitirá ser inmune a los ataques de tus enemigos por algunos turnos. Estos irán aumentando conforme se avance de nivel.");
Console.WriteLine("ÚSALOS SABIAMENTE. Pues una vez agotados, no se recuperarán nunca.");
Console.WriteLine("  ");
Console.WriteLine("Debes recordar que no puedes atacar al enemigo si estás fuera de rango (Distancia mayor a 1).");
Console.WriteLine("Si intentas atacar estando lejos, fallarás y perderás tu turno mientras el enemigo aprovecha para avanzar.");
Console.WriteLine("También puedes optar por ESPERAR para dejar que el enemigo acorte la distancia primero.");
Console.WriteLine("  ");
Console.WriteLine("Buena suerte, Arcángel. Que la fuerza de Dios te acompañe.");
Console.WriteLine("  ");
Console.WriteLine("EL COMBATE COMIENZA.");
Console.WriteLine("  ");

var nivelUno = true;
var nivelCinco = false;
var nivelSeis = false;

while ((nivelUno || nivelCinco || nivelSeis) && vidaJug > 0)
{
    int vidaEnm = 0;
    int danoEspada = 0;
    int danoEnemigo = 0;
    int curacionPocion = 0;
    int duracionEscudo = 0;
    
    turnosEscudo = 0;
    int distancia = rdm.Next(2, 5);

    if (nivelUno)
    {
        Console.WriteLine("=== NIVEL 1 ===");
        vidaEnm = VIDA_ENM_BASE;
        danoEspada = DANO_ESPADA_BASE;          // 50 de daño
        danoEnemigo = DANO_ENM_BASE;            // 15 de daño
        curacionPocion = CURACION_POCION;
        duracionEscudo = DURACION_ESCUDO;
    }
    else if (nivelCinco)
    {
        Console.WriteLine("=== NIVEL 5 ===");
        vidaEnm = VIDA_ENM_BASE + 50;
        danoEspada = DANO_ESPADA_BASE + 15;     // 65 de daño
        danoEnemigo = DANO_ENM_BASE + 25;       // 40 de daño
        curacionPocion = CURACION_POCION + 30;
        duracionEscudo = DURACION_ESCUDO + 1;
    }
    else if (nivelSeis)
    {
        Console.WriteLine("=== NIVEL 6 ===");
        vidaEnm = VIDA_ENM_BASE + 100;
        danoEspada = DANO_ESPADA_BASE + 30;     // 80 de daño
        danoEnemigo = DANO_ENM_BASE + 45;       // 60 de daño
        curacionPocion = CURACION_POCION + 50;
        duracionEscudo = DURACION_ESCUDO + 2;
    }

    Console.WriteLine($"Vida del jugador: {vidaJug} | Daño de tu espada: {danoEspada}");
    Console.WriteLine($"Vida del enemigo: {vidaEnm} | Daño del enemigo: {danoEnemigo}");
    Console.WriteLine($"Inventario -> Pociones: {pocion} | Escudos: {escudo}");
    Console.WriteLine($"Distancia inicial entre tú y el enemigo: {distancia} pasos.");

    int turno = rdm.Next(0, 2);

    while (vidaJug > 0 && vidaEnm > 0)
    {
        string decision;

        if (turno == 1)
        {
            Console.WriteLine("  ");
            string estadoEscudo = turnosEscudo > 0 ? $" | Escudo activo: {turnosEscudo} turno(s)" : "";
            Console.WriteLine($"¡Turno del jugador! (Distancia actual: {distancia} | Rango de espada: {RANGO_COMBATE}{estadoEscudo})");
            Console.WriteLine("Opción 1: ACERCARSE AL ENEMIGO.");
            Console.WriteLine("Opción 2: ATAQUE.");
            Console.WriteLine("Opción 3: USO DE ÍTEM.");
            Console.WriteLine("Opción 4: ESPERAR (Dejar que el enemigo avance).");
            decision = Console.ReadLine();

            if (decision != "1" && decision != "2" && decision != "3" && decision != "4")
            {
                Console.WriteLine("  ");
                Console.WriteLine("Opción inválida. Intenta de nuevo.");
                turno = 1;
            }
            else if (decision == "1")
            {
                if (distancia > RANGO_COMBATE)
                {
                    distancia = distancia - 1;
                    Console.WriteLine("  ");
                    Console.WriteLine($"Has avanzado hacia el enemigo. Nueva distancia: {distancia} paso(s).");
                    turno = 0;
                }
                else
                {
                    Console.WriteLine("  ");
                    Console.WriteLine("Ya estás en rango cuerpo a cuerpo. ¡Ya puedes atacar!");
                    turno = 1;
                }
            }
            else if (decision == "2")
            {
                if (distancia <= RANGO_COMBATE)
                {
                    Console.WriteLine("  ");
                    Console.WriteLine("Has decidido atacar.");
                    Console.WriteLine("El daño recibido por el enemigo es de: " + danoEspada);
                    vidaEnm = Math.Max(0, vidaEnm - danoEspada);
                    Console.WriteLine("La vida del enemigo es de: " + vidaEnm);

                    turno = 0;
                }
                else
                {
                    Console.WriteLine("  ");
                    Console.WriteLine($"¡Intentaste atacar fuera de rango! (Distancia: {distancia}). El ataque falló y pierdes tu turno.");
                    turno = 0;
                }
            }
            else if (decision == "3")
            {
                Console.WriteLine("  ");
                Console.WriteLine("Has escogido consumir un ítem.");

                if (pocion == 0 && escudo == 0)
                {
                    Console.WriteLine("¡No hay ítems disponibles! Selecciona otra opción.");
                    turno = 1;
                }
                else
                {
                    bool enMenuItems = true;
                    while (enMenuItems)
                    {
                        Console.WriteLine("  ");
                        Console.WriteLine("¿Qué ítem deseas usar?");
                        Console.WriteLine($"1. Poción de Vida (Disponibles: {pocion} | Cura: +{curacionPocion} HP)");
                        Console.WriteLine($"2. Escudo de Invulnerabilidad (Disponibles: {escudo} | Duración: {duracionEscudo} turno(s))");
                        Console.WriteLine("3. Regresar al menú principal.");
                        string decisionItem = Console.ReadLine();

                        if (decisionItem != "1" && decisionItem != "2" && decisionItem != "3")
                        {
                            Console.WriteLine("  ");
                            Console.WriteLine("Opción inválida. Intenta de nuevo.");
                        }
                        else if (decisionItem == "1")
                        {
                            if (pocion > 0)
                            {
                                pocion = pocion - 1;
                                vidaJug = Math.Min(VIDA_MAX_JUG, vidaJug + curacionPocion);
                                Console.WriteLine("  ");
                                Console.WriteLine($"Has usado una poción. Recuperaste {curacionPocion} de vida. Tu vida ahora es: {vidaJug}");
                                enMenuItems = false;
                                turno = 1;
                            }
                            else
                            {
                                Console.WriteLine("  ");
                                Console.WriteLine("Ya no te quedan pociones. Elige otro ítem o regresa.");
                            }
                        }
                        else if (decisionItem == "2")
                        {
                            if (escudo > 0)
                            {
                                escudo = escudo - 1;
                                turnosEscudo = duracionEscudo;
                                Console.WriteLine("  ");
                                Console.WriteLine($"Has activado el escudo. Eres invulnerable por {turnosEscudo} turno(s).");
                                enMenuItems = false;
                                turno = 1;
                            }
                            else
                            {
                                Console.WriteLine("  ");
                                Console.WriteLine("Ya no te quedan escudos. Elige otro ítem o regresa.");
                            }
                        }
                        else if (decisionItem == "3")
                        {
                            Console.WriteLine("  ");
                            Console.WriteLine("Regresando al menú de combate...");
                            enMenuItems = false;
                            turno = 1;
                        }
                    }
                }
            }
            else if (decision == "4")
            {
                Console.WriteLine("  ");
                Console.WriteLine("Has decidido esperar y mantener tu posición...");
                turno = 0;
            }
        }
        else if (turno == 0)
        {
            Console.WriteLine("  ");
            Console.WriteLine("¡Turno del enemigo!");

            if (distancia > RANGO_COMBATE)
            {
                distancia = distancia - 1;
                Console.WriteLine($"El enemigo está lejos y decidió acercarse. Nueva distancia: {distancia} paso(s).");
            }
            else
            {
                if (turnosEscudo > 0)
                {
                    Console.WriteLine("El enemigo ha atacado, pero eres invulnerable por el escudo. No pierdes vida.");
                    Console.WriteLine($"Tu vida se mantiene intacta en: {vidaJug}");
                }
                else
                {
                    Console.WriteLine("El enemigo ha atacado. Has perdido: " + danoEnemigo);
                    vidaJug = Math.Max(0, vidaJug - danoEnemigo);
                    Console.WriteLine("Tu vida ahora es de: " + vidaJug);
                }
            }

            // Descuento y aviso de duración del escudo al terminar el turno
            if (turnosEscudo > 0)
            {
                turnosEscudo = turnosEscudo - 1;
                if (turnosEscudo > 0)
                {
                    Console.WriteLine($"Turnos de escudo restantes: {turnosEscudo}");
                }
                else
                {
                    Console.WriteLine("¡Tu escudo de invulnerabilidad se ha agotado!");
                }
            }

            turno = 1;
        }
    }

    if (vidaJug <= 0)
    {
        Console.WriteLine("  ");
        Console.WriteLine("Has sido derrotado. Dios ha perdido su última esperanza...");
    }
    else if (vidaEnm <= 0)
    {
        if (nivelUno)
        {
            Console.WriteLine("  ");
            Console.WriteLine("¡Enemigo derrotado! Pasas al siguiente nivel.");
            Console.WriteLine("  ");
            nivelUno = false;
            nivelCinco = true;
        }
        else if (nivelCinco)
        {
            Console.WriteLine("  ");
            Console.WriteLine("¡Enemigo derrotado! Pasas al siguiente nivel.");
            Console.WriteLine("  ");
            nivelCinco = false;
            nivelSeis = true;
        }
        else if (nivelSeis)
        {
            nivelSeis = false;
            Console.WriteLine("  ");
            Console.WriteLine("¡Enemigo final derrotado!");
            Console.WriteLine("  ");
            Console.WriteLine("¡FELICIDADES! Has pasado todos los niveles.");
            Console.WriteLine("La humanidad vuelve a estar en manos de Dios.");
        }
    }
}