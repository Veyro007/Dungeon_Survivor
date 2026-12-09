using System;
using Raylib_cs;

namespace juego_original
{
    internal class Espada
    {
        //dirección hacia la que apunta la espada
        private float direccionX = 1;
        private float direccionY = 0;

        // Aquí se guarda la dirección que está usando la animación
        private float vectorActualX = 1;
        private float vectorActualY = 0;

        // Cinco cuadrados forman la espada (mas conveniente que 5 diferentes)
        private Rectangle[] segmentos = new Rectangle[5];

        // Estas variables controlan la animación de atacar
        private bool atacando = false;
        private float tiempoAtaque = 0;
        private float duracionAtaque = 0.30f;

        // Esto impide que el ataque quite vida varias veces
        private bool golpeAplicado = false;

        // atacar si se presiona Espacio
        public void IniciarAtaque()
        {
            if (atacando == false)
            {
                atacando = true;
                tiempoAtaque = duracionAtaque;
                golpeAplicado = false;
            }
        }

        // Aquí avanza la animación en sí
        public void Actualizar(float deltaTime)
        {
            if (atacando)
            {
                tiempoAtaque -= deltaTime;

                if (tiempoAtaque <= 0)
                {
                    atacando = false;
                    tiempoAtaque = 0;
                }
            }
        }

        // Guarda última dirección en la que se movió el jugador
        public void ActualizarDireccion(float movimientoX, float movimientoY)
        {
            if (movimientoX != 0 || movimientoY != 0)
            {
                float distancia = (float)Math.Sqrt(
                    movimientoX * movimientoX +
                    movimientoY * movimientoY
                );

                direccionX = movimientoX / distancia;
                direccionY = movimientoY / distancia;
            }
        }

        //se calcula dónde debe estar cada parte de la espada
        public void ActualizarPosicion(float jugadorX, float jugadorY)
        {
            float vectorX = direccionX;
            float vectorY = direccionY;

            // Si estoy atacando, hago que la espada se mueva de un lado al otro
            if (atacando)
            {
                float progreso = 1 - (tiempoAtaque / duracionAtaque);

                // Esto hace que empiece a un lado, pase por el centro
                // y termine en el otro lado
                float angulo = (float)Math.Sin(
                    (progreso - 0.5f) * Math.PI
                ) * ((float)Math.PI / 3);

                // Con estos cálculos gira la dirección de la espada.
                float coseno = (float)Math.Cos(angulo);
                float seno = (float)Math.Sin(angulo);

                vectorX = direccionX * coseno - direccionY * seno;
                vectorY = direccionX * seno + direccionY * coseno;
            }

            // Se guarda la dirección actual para dibujar los detalles
            vectorActualX = vectorX;
            vectorActualY = vectorY;

            // Calculr el centro del jugador
            float centroX = jugadorX + 25;
            float centroY = jugadorY + 25;

            // Crear los cinco cuadrados que forman la espada.
            for (int i = 0; i < segmentos.Length; i++)
            {
                // Cada cuadrado se separa mas del anterior.
                float distancia = 18 + i * 8;

                float posicionX = centroX + vectorX * distancia;
                float posicionY = centroY + vectorY * distancia;

                // Cada segmento son 8x8 píxeles
                segmentos[i] = new Rectangle(
                    posicionX - 4,
                    posicionY - 4,
                    8, 8
                );
            }
        }

        // Aquí se dibuja
        public void Dibujar()
        {
            for (int i = 0; i < segmentos.Length; i++)
            {
                Color color;

                // El primer cuadrado es la empuñadura
                if (i == 0)
                    color = Color.Brown;

                // El segundo es la guarda
                else if (i == 1)
                    color = Color.DarkGray;

                // El resto es la hoja
                else
                    color = Color.Gold;

                Raylib.DrawRectangle(
                    (int)segmentos[i].X,
                    (int)segmentos[i].Y,
                    8, 8,
                    color
                );
            }

            // Calcular el centro de la guarda para dibujar sus extremos
            float centroGuardaX = segmentos[1].X + 4;
            float centroGuardaY = segmentos[1].Y + 4;

            // Esta dirección perpendicular sirve para colocar la guarda
            float perpendicularX = -vectorActualY;
            float perpendicularY = vectorActualX;

            // Primer extremo de la guarda
            Raylib.DrawRectangle(
                (int)(centroGuardaX + perpendicularX * 7 - 3),
                (int)(centroGuardaY + perpendicularY * 7 - 3),
                6, 6,
                Color.DarkGray
            );

            // Segundo extremo de la guarda
            Raylib.DrawRectangle(
                (int)(centroGuardaX - perpendicularX * 7 - 3),
                (int)(centroGuardaY - perpendicularY * 7 - 3),
                6, 6,
                Color.DarkGray
            );
        }

        // Compruebo si alguno de los segmentos alcanza al enemigo
        public void Atacar(Enemigo enemigo)
        {
            // Solo se aplica el daño si se está atacando
            if (atacando == false)
                return;

            // Si el enemigo ya fue derrotado, no hacer nada mas
            if (enemigo.activo == false)
                return;

            // Evitar golpear varias veces durante el mismo ataque
            if (golpeAplicado)
                return;

            // Esto es el área de colisión del enemigo
            Rectangle areaEnemigo = new Rectangle(
                enemigo.posicionX,
                enemigo.posicionY,
                50, 50
            );

            // Comprobar si alguno de los cuadrados de la espada alcanza el enemigo
            for (int i = 0; i < segmentos.Length; i++)
            {
                if (Raylib.CheckCollisionRecs(
                    segmentos[i], areaEnemigo))
                {
                    enemigo.RecibirDaño();

                    golpeAplicado = true;

                    break;
                }
            }
        }

        // Reiniciar
        public void Reiniciar()
        {
            direccionX = 1;
            direccionY = 0;

            vectorActualX = 1;
            vectorActualY = 0;

            atacando = false;
            tiempoAtaque = 0;
            golpeAplicado = false;
        }
    }
}