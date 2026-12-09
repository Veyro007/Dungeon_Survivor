using juego_original;
using Raylib_cs;
using System.Runtime.CompilerServices;

namespace IDk_virtual
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Crear bjetos
            Jugador jugador = new Jugador();
            Enemigo enemigo = new Enemigo();
            Enemigo enemigo2 = new Enemigo();
            enemigo2.posicionX += 150;
            enemigo2.posicionY += 150;
            enemigo2.vida = 100;
            Espada espada = new Espada();

            // Puntuacion
            int puntuacion = 0;

            // Duracion de la invulnerabilidad al recibir daño
            float tiempoInvulnerable = 0;
            float duracionInvulnerabilidad = 0.9f;

            // Ventana del juego
            Raylib.InitWindow(1280, 600, "Dungeon Survivor");
            Raylib.SetTargetFPS(60);

            // Bucle principal
            while (!Raylib.WindowShouldClose())
            {
                float deltaTime = Raylib.GetFrameTime();

                // Presionar R, se reinicia (Esto es para testeo, borrar cuando esté listo)
                if (Raylib.IsKeyPressed(KeyboardKey.R))
                {
                    jugador.Reiniciar();
                    enemigo.Reiniciar();
                    enemigo2.Reiniciar();
                    espada.Reiniciar();

                    tiempoInvulnerable = 0;

                    // También se reinicia la puntuacion
                    puntuacion = 0;
                }

                // Esto hace que la invulnerabilidad termine sola
                if (tiempoInvulnerable > 0)
                {
                    tiempoInvulnerable -= deltaTime;

                    if (tiempoInvulnerable < 0)
                        tiempoInvulnerable = 0;
                }

                // Variables que guardan cuánto se mueve el jugador
                float movimientoX = 0;
                float movimientoY = 0;

                // Solo moverse si el jugador está vivo
                if (jugador.vida > 0)
                {
                    if (Raylib.IsKeyDown(KeyboardKey.W))
                        movimientoY -= jugador.velocidad * deltaTime;

                    if (Raylib.IsKeyDown(KeyboardKey.S))
                        movimientoY += jugador.velocidad * deltaTime;

                    if (Raylib.IsKeyDown(KeyboardKey.A))
                        movimientoX -= jugador.velocidad * deltaTime;

                    if (Raylib.IsKeyDown(KeyboardKey.D))
                        movimientoX += jugador.velocidad * deltaTime;
                }

                // Esto evita que moverse en diagonal sea más rápido (Gracias Ginyu)
                if (movimientoX != 0 && movimientoY != 0)
                {
                    movimientoX *= 0.7071f;
                    movimientoY *= 0.7071f;
                }

                // Aplicar el movimiento al jugador
                jugador.Mover(movimientoX, movimientoY);

                // Evitar salir de los limites de la ventana
                jugador.posicionX = System.Math.Clamp(
                    jugador.posicionX, 0, 1230
                );

                jugador.posicionY = System.Math.Clamp(
                    jugador.posicionY, 0, 670
                );

                // Actualiza hacia dónde apunta la espada
                espada.ActualizarDireccion(
                    movimientoX, movimientoY
                );

                // Si se presiona Espacio y sigues vivo, comenzar el ataque.
                if (jugador.vida > 0 &&
                    Raylib.IsKeyPressed(KeyboardKey.Space))
                {
                    espada.IniciarAtaque();
                }

                // Actualizar el tiempo de la animación de la espada
                espada.Actualizar(deltaTime);

                // Actualizar la posición de la espada según la del jugador.
                espada.ActualizarPosicion(
                    jugador.posicionX,
                    jugador.posicionY
                );

                // El enemigo persigue al jugador si sigue vivo
                if (jugador.vida > 0)
                {
                    enemigo.Perseguir(
                        jugador.posicionX,
                        jugador.posicionY,
                        deltaTime
                    );

                    enemigo2.Perseguir(jugador.posicionX,
                        jugador.posicionY,
                        deltaTime 
                    );
                }

                // Comprobar si el enemigo estaba vivo antes de recibir el ataque.
                bool enemigoAntes = enemigo.activo;
                bool enemigo2Antes = enemigo2.activo;

                // Compruebo si la espada alcanza a un enemigo
                if (jugador.vida > 0)
                {
                    espada.Atacar(enemigo);
                    espada.Atacar(enemigo2);
                }

                // Si estaba vivo y ahora está derrotado, dar puntos
                if (enemigoAntes && enemigo.activo == false)
                {
                    puntuacion += 100;
                }

                if (enemigo2Antes && enemigo2.activo == false)
                {
                    puntuacion += 500;
                }

                // Compruobar la colisión entre el jugador y el enemigo
                if (enemigo.activo && jugador.vida > 0)
                {
                    Rectangle areaJugador = new Rectangle(
                        jugador.posicionX,
                        jugador.posicionY,
                        50, 50
                    );

                    Rectangle areaEnemigo = new Rectangle(
                        enemigo.posicionX,
                        enemigo.posicionY,
                        50, 50
                    );

                    if (Raylib.CheckCollisionRecs(
                        areaJugador, areaEnemigo))
                    {
                        if (tiempoInvulnerable <= 0)
                        {
                            jugador.RecibirDaño();

                            tiempoInvulnerable =
                                duracionInvulnerabilidad;
                        }
                    }
                }

                if (enemigo2.activo && jugador.vida > 0)
                {
                    Rectangle areaJugador = new Rectangle(
                        jugador.posicionX,
                        jugador.posicionY,
                        50, 50
                    );

                    Rectangle areaEnemigo2 = new Rectangle(
                        enemigo2.posicionX,
                        enemigo2.posicionY,
                        50, 50
                    );

                    if (Raylib.CheckCollisionRecs(
                        areaJugador, areaEnemigo2))
                    {
                        if (tiempoInvulnerable <= 0)
                        {
                            jugador.RecibirDaño();

                            tiempoInvulnerable =
                                duracionInvulnerabilidad;
                        }
                    }
                }

                //Dibujo
                Raylib.BeginDrawing();

                Raylib.ClearBackground(Color.RayWhite);

                // Dibujar hurtbox del jugador
                Raylib.DrawRectangleLines(
                    (int)jugador.posicionX,
                    (int)jugador.posicionY,
                    50, 50,
                    Color.Green
                );

                // Esto hace que el jugador parpadee mientras es invulnerable
                bool mostrarJugador =
                    tiempoInvulnerable <= 0 ||
                    (int)(tiempoInvulnerable * 12) % 2 == 0;

                if (mostrarJugador)
                {
                    int centroJugadorX =
                        (int)jugador.posicionX + 25;

                    int centroJugadorY =
                        (int)jugador.posicionY + 25;

                    // Dibujar el cuerpo circular del jugador
                    Color colorJugador = Color.Red;

                    if (jugador.vida <= 0)
                        colorJugador = Color.DarkGray;

                    Raylib.DrawCircle(
                        centroJugadorX,
                        centroJugadorY,
                        17,
                        colorJugador
                    );

                    // Ojos
                    Raylib.DrawCircle(
                        centroJugadorX - 6,
                        centroJugadorY - 4,
                        3,
                        Color.White
                    );

                    Raylib.DrawCircle(
                        centroJugadorX + 6,
                        centroJugadorY - 4,
                        3,
                        Color.White
                    );

                    // Pupilas
                    Raylib.DrawCircle(
                        centroJugadorX - 6,
                        centroJugadorY - 4,
                        1.5f,
                        Color.Black
                    );

                    Raylib.DrawCircle(
                        centroJugadorX + 6,
                        centroJugadorY - 4,
                        1.5f,
                        Color.Black
                    );
                }

                // Espada.
                espada.Dibujar();

                // Dibujar al enemigo si todavía está activo
                if (enemigo.activo)
                {
                    // Hitbox
                    Raylib.DrawRectangleLines(
                        (int)enemigo.posicionX,
                        (int)enemigo.posicionY,
                        50, 50,
                        Color.Gold
                    );

                    int centroEnemigoX =
                        (int)enemigo.posicionX + 25;

                    int centroEnemigoY =
                        (int)enemigo.posicionY + 25;

                    // Dibujo cuerpo enemigo.
                    Raylib.DrawCircle(
                        centroEnemigoX,
                        centroEnemigoY,
                        17,
                        Color.Blue
                    );

                    // Ojos
                    Raylib.DrawCircle(
                        centroEnemigoX - 6,
                        centroEnemigoY - 4,
                        3,
                        Color.White
                    );

                    Raylib.DrawCircle(
                        centroEnemigoX + 6,
                        centroEnemigoY - 4,
                        3,
                        Color.White
                    );

                    // Pupilas
                    Raylib.DrawCircle(
                        centroEnemigoX - 6,
                        centroEnemigoY - 4,
                        1.5f,
                        Color.Black
                    );

                    Raylib.DrawCircle(
                        centroEnemigoX + 6,
                        centroEnemigoY - 4,
                        1.5f,
                        Color.Black
                    );
                }

                if (enemigo2.activo)
                {
                    // Hitbox
                    Raylib.DrawRectangleLines(
                        (int)enemigo2.posicionX,
                        (int)enemigo2.posicionY,
                        100, 100,
                        Color.Green
                    );

                    int centroEnemigo2X =
                        (int)enemigo2.posicionX + 50;

                    int centroEnemigo2Y =
                        (int)enemigo2.posicionY + 50;

                    // Dibujo cuerpo enemigo.
                    Raylib.DrawCircle(
                        centroEnemigo2X,
                        centroEnemigo2Y,
                        50,
                        Color.Green
                    );

                    // Ojos
                    Raylib.DrawCircle(
                        centroEnemigo2X - 6,
                        centroEnemigo2Y - 4,
                        3,
                        Color.White
                    );

                    Raylib.DrawCircle(
                        centroEnemigo2X + 6,
                        centroEnemigo2Y - 4,
                        3,
                        Color.White
                    );

                    // Pupilas
                    Raylib.DrawCircle(
                        centroEnemigo2X - 6,
                        centroEnemigo2Y - 4,
                        1.5f,
                        Color.Black
                    );

                    Raylib.DrawCircle(
                        centroEnemigo2X + 6,
                        centroEnemigo2Y - 4,
                        1.5f,
                        Color.Black
                    );
                }

                // Muestro la información del jugador
                Raylib.DrawText(
                    "Vida: " + jugador.vida,
                    10, 10, 20,
                    Color.Black
                );

                // Muestro los puntos
                Raylib.DrawText(
                    "Puntuacion: " + puntuacion,
                    10, 35, 20,
                    Color.Black
                );

                // Muestro la vida del enemigo o aviso si fue derrotado
                if (enemigo.activo)
                {
                    Raylib.DrawText(
                        "Enemigo: " + enemigo.vida,
                        10, 60, 20,
                        Color.Black
                    );
                }
                else
                {
                    Raylib.DrawText(
                        "Enemigo derrotado",
                        10, 60, 20,
                        Color.Black
                    );
                }



                // Explico los colores de las áreas de colisión
                Raylib.DrawText(
                    "Verde: Hurtbox jugador",
                    10, 90, 15,
                    Color.DarkGreen
                );

                Raylib.DrawText(
                    "Gris: Hurtbox enemigo",
                    10, 110, 15,
                    Color.DarkGray
                );

                // Muostrar los controles 
                Raylib.DrawText(
                    "WASD: Mover | ESPACIO: Atacar | R: Reiniciar | Wazzzaaaap",
                    10, 575, 16,
                    Color.DarkGray
                );

                // Si la vida llega a cero, mostrar Game Over.
                if (jugador.vida <= 0)
                {
                    Raylib.DrawText(
                        "GAME OVER",
                        320, 170, 30,
                        Color.Red
                    );

                    Raylib.DrawText(
                        "Presiona R para volver a jugar",
                        265, 210, 18,
                        Color.Black
                    );
                }

                // Terminar de dibujar
                Raylib.EndDrawing();
            }

            // Cerrar ventana
            Raylib.CloseWindow();
        }
    }
}