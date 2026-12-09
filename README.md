Dungeon Survivor

¿De qué trata?
Dungeon Survivor es un pequeño juego 2D de supervivencia con vista desde arriba. La idea principal es controlar a un personaje que debe sobrevivir mientras los enemigos lo persiguen. El objetivo es aguantar la mayor cantidad de tiempo posible y conseguir la mayor puntuación.
El juego está hecho en C# usando Raylib-CS y Visual Studio. Es un proyecto que he ido desarrollando para practicar programación y aprender a organizar un videojuego mediante clases y objetos.

¿Qué tiene actualmente?

Por ahora, el juego cuenta con estas funciones:

- Movimiento del jugador usando WASD.
- Un sistema de vida para el jugador.
- Enemigos que persiguen al jugador.
- Una espada con una animación de ataque.
- Detección de colisiones entre la espada y los enemigos.
- Daño a los enemigos cuando reciben un golpe.
- Daño al jugador cuando toca a un enemigo.
- Un pequeño tiempo de invulnerabilidad después de recibir daño.
- Puntuación por derrotar enemigos.
- Pantalla de Game Over y opción para reiniciar la partida.

Controles:
 
Tecla | Función 

W, A, S, D | Mover al jugador 
Espacio | Atacar con la espada 
R | Reiniciar la partida 

Organización del código:

El proyecto está dividido principalmente en tres clases que representan objetos del juego:

- Jugador: contiene la vida, velocidad y posición del personaje. También se encarga de recibir daño y moverse.
- Enemigo: contiene la vida, velocidad, posición y estado del enemigo. Puede perseguir al jugador y recibir daño.
- Espada: controla la dirección y duración del ataque, dibuja la espada y comprueba si golpea a un enemigo.

También está `Program.cs`, donde se crean los objetos y se organiza el funcionamiento general del juego, como el ciclo principal, los controles, las colisiones, la puntuación y el dibujo de los elementos.

Ideas que quiero implementar después:

El proyecto todavía está en desarrollo. Algunas de las ideas que tengo pensadas para futuras versiones son:

- Sistema de rondas y aparición de enemigos por oleadas.
- Elección de penalizaciones que hagan más difícil la partida.
- Mejoras que ayuden al jugador, como aumentar la velocidad o el alcance de la espada.
- Una tienda donde se puedan comprar objetos o mejoras usando monedas.

Estas características todavía no están implementadas en la versión actual.

Estado del proyecto:

Esta versión es un prototipo funcional en el que estoy trabajando para desarrollar las mecánicas principales y practicar la programación orientada a objetos. NO ES todavía la versión final de la idea que tengo para Dungeon Survivor.
