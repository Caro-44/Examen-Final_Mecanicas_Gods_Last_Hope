// MECÁNICA DE COMBATE POR TURNOS Y CONSUMO DE ÍTEMS

const int VIDA_MAX_JUG = 200;
const int VIDA_ENM_BASE = 150;
const int DANO_ESPADA_BASE = 20;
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
Console.WriteLine("POCIÓN DE VIDA: Aumentará tu vida al ser consumida. Conforme avance cada nivel, su fuerza aumentará. ");
Console.WriteLine("ESCUDO DE INVULNERABILIDAD: Te permitirá ser inmune a los ataques de tus enemigos por algunos turnos. Estos irán aumentando conforme se avance de nivel.");
Console.WriteLine("ÚSALOS SABIAMENTE. Pues una vez agotados, no se recuperarán nunca.");
Console.WriteLine("  ");
Console.WriteLine("Debes recordar que no puedes atacar al enemigo si estás fuera de rango (Distancia mayor a 1).");
Console.WriteLine("Deberás acercarte primero para quedar en rango cuerpo a cuerpo.");
Console.WriteLine("El enemigo también avanzará si está lejos; si él acorta la");
Console.WriteLine("distancia primero, tú ya quedarás en rango para atacar, pero él te atacará primero.");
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
        danoEspada = DANO_ESPADA_BASE;
        danoEnemigo = DANO_ENM_BASE;
        curacionPocion = CURACION_POCION;
        duracionEscudo = DURACION_ESCUDO;
    }
    else if (nivelCinco)
    {
        Console.WriteLine("=== NIVEL 5 ===");
        vidaEnm = VIDA_ENM_BASE + 50;
        danoEspada = DANO_ESPADA_BASE + 10;
        danoEnemigo = DANO_ENM_BASE + 10;
        curacionPocion = CURACION_POCION + 30;
        duracionEscudo = DURACION_ESCUDO + 1;
    }
    else if (nivelSeis)
    {
        Console.WriteLine("=== NIVEL 6 ===");
        vidaEnm = VIDA_ENM_BASE + 100;
        danoEspada = DANO_ESPADA_BASE + 20;
        danoEnemigo = DANO_ENM_BASE + 15;
        curacionPocion = CURACION_POCION + 50;
        duracionEscudo = DURACION_ESCUDO + 2;
    }

    Console.WriteLine("Vida del jugador: " + vidaJug);
    Console.WriteLine("Vida del enemigo: " + vidaEnm);
    Console.WriteLine($"Inventario -> Pociones: {pocion} | Escudos: {escudo}");
    Console.WriteLine($"Distancia inicial entre tú y el enemigo: {distancia} pasos.");

    int turno = rdm.Next(0, 2);

    while (vidaJug > 0 && vidaEnm > 0)
    {
        string decision;

        if (turno == 1)
        {
            Console.WriteLine("  ");
            Console.WriteLine($"¡Turno del jugador! (Distancia actual: {distancia} | Rango de espada: {RANGO_COMBATE})");
            Console.WriteLine("Opción 1: ACERCARSE AL ENEMIGO.");
            Console.WriteLine("Opción 2: ATAQUE.");
            Console.WriteLine("Opción 3: USO DE ÍTEM.");
            decision = Console.ReadLine();

            if (decision != "1" && decision != "2" && decision != "3")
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
                    Console.WriteLine($"¡Estás fuera de rango! (Distancia: {distancia}). Acércate primero.");
                    turno = 1;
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
                    Console.WriteLine("¿Qué ítem deseas usar?");
                    Console.WriteLine($"1. Poción de Vida (Disponibles: {pocion})");
                    Console.WriteLine($"2. Escudo de Invulnerabilidad (Disponibles: {escudo})");
                    string decisionItem = Console.ReadLine();

                    if (decisionItem != "1" && decisionItem != "2")
                    {
                        Console.WriteLine("Opción inválida. Intenta de nuevo.");
                        turno = 1;
                    }
                    else if (decisionItem == "1")
                    {
                        if (pocion > 0)
                        {
                            pocion = pocion - 1;
                            vidaJug = Math.Min(VIDA_MAX_JUG, vidaJug + curacionPocion);
                            Console.WriteLine("  ");
                            Console.WriteLine($"Has usado una poción. Recuperaste {curacionPocion} de vida. Tu vida ahora es: {vidaJug}");
                            turno = 1;
                        }
                        else
                        {
                            Console.WriteLine("  ");
                            Console.WriteLine("Ya no te quedan pociones.");
                            turno = 1;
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
                            turno = 1;
                        }
                        else
                        {
                            Console.WriteLine("  ");
                            Console.WriteLine("Ya no te quedan escudos.");
                            turno = 1;
                        }
                    }
                }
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
                    turnosEscudo = turnosEscudo - 1;
                    Console.WriteLine($"Turnos de escudo restantes: {turnosEscudo}");
                }
                else
                {
                    Console.WriteLine("El enemigo ha atacado. Has perdido: " + danoEnemigo);
                    vidaJug = Math.Max(0, vidaJug - danoEnemigo);
                    Console.WriteLine("Tu vida ahora es de: " + vidaJug);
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