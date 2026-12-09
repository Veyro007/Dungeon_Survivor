namespace juego_original
{
    internal class Enemigo
    {
        // los atributos del enemigo
        public int vida = 1;
        public float velocidad = 115;

        // Esto indica si el enemigo sigue vivo o no
        public bool activo = true;

        // posición inicial
        public float posicionX = 300;
        public float posicionY = 200;

        // cuando el enemigo recibe daño
        public void RecibirDaño()
        {
            vida--;

            if (vida <= 0)
            {
                activo = false;

                System.Console.WriteLine(
                    "El enemigo ha sido derrotado"
                );
            }
        }

        // El enemigo calcula hacia dónde debe moverse para perseguir al jugador
        public void Perseguir(
            float jugadorX,
            float jugadorY,
            float deltaTime)
        {
            if (activo == false)
                return;

            float diferenciaX = jugadorX - posicionX;
            float diferenciaY = jugadorY - posicionY;

            float distancia = (float)System.Math.Sqrt(
                diferenciaX * diferenciaX +
                diferenciaY * diferenciaY
            );

            if (distancia > 0)
            {
                posicionX +=
                    (diferenciaX / distancia) *
                    velocidad * deltaTime;

                posicionY +=
                    (diferenciaY / distancia) *
                    velocidad * deltaTime;
            }
        }

        // reinicio, se explica solo
        public void Reiniciar()
        {
            vida = 1;
            activo = true;

            posicionX = 300;
            posicionY = 200;
        }
    }
}