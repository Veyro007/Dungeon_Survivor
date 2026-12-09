namespace juego_original
{
    internal class Jugador
    {
        // Estos son los datos principales 
        public int vida = 3;
        public float velocidad = 240;

        // posicion dónde empieza el jugador.
        public float posicionX = 100;
        public float posicionY = 100;

        // cuando el jugador recibe daño.
        public void RecibirDaño()
        {
            vida--;

            if (vida <= 0)
            {
                System.Console.WriteLine(
                    "Game Over"
                );
            }
        }

        // esto mueve al personaje usando los valores que recibe
        public void Mover(float movimientoX, float movimientoY)
        {
            posicionX += movimientoX;
            posicionY += movimientoY;
        }

        // Esto reinicia a los valores iniciales
        public void Reiniciar()
        {
            vida = 3;

            posicionX = 100;
            posicionY = 100;
        }
    }
}