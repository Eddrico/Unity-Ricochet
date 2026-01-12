# Sistema de Victoria - Ricochet

## Descripción

Este sistema detecta cuando todos los bloques (bricks) han sido destruidos, muestra un mensaje de victoria, pausa el juego y permite reiniciar presionando espacio o tocando la pantalla.

## Archivos Creados

### 1. GameManager.cs

- **Función**: Maneja la lógica del juego, detecta la condición de victoria y controla el estado del juego
- **Características**:
  - Detecta cuando no quedan bloques en la escena
  - Pausa el juego cuando se gana
  - Permite reiniciar con espacio, clic o toque
  - Recarga la escena para reiniciar

### 2. WinUI.cs

- **Función**: Crea automáticamente la interfaz de usuario para el mensaje de victoria
- **Características**:
  - Crea un Canvas si no existe
  - Genera un panel de victoria con fondo semi-transparente
  - Añade texto de felicitación
  - Incluye un botón de reinicio

### 3. GameSetup.cs

- **Función**: Configura automáticamente el sistema de victoria
- **Características**:
  - Crea el GameManager si no existe
  - Crea el WinUI si no existe
  - Conecta las referencias entre scripts
  - Se auto-destruye después de la configuración

## Cómo Usar

### Opción 1: Configuración Automática (Recomendada)

1. Añade el script `GameSetup` a cualquier GameObject en tu escena
2. El sistema se configurará automáticamente al iniciar el juego

### Opción 2: Configuración Manual

1. Crea un GameObject vacío llamado "GameManager"
2. Añade el script `GameManager` al GameObject
3. Asigna las referencias:
   - Ball Controller: Arrastra el GameObject de la bola
   - Paddle Controller: Arrastra el GameObject del paddle
4. Crea un GameObject vacío llamado "WinUI"
5. Añade el script `WinUI` al GameObject
6. Conecta las referencias del UI en el GameManager

## Funcionalidades

### Detección de Victoria

- El sistema busca todos los GameObjects con el tag "brick"
- Cuando no quedan bloques, activa la condición de victoria

### Pausa del Juego

- Usa `Time.timeScale = 0f` para pausar el juego
- Los scripts `BallController` y `PaddleController` respetan esta pausa

### Reinicio

- **Teclado**: Presiona ESPACIO
- **Mouse**: Haz clic izquierdo
- **Táctil**: Toca la pantalla
- **Botón**: Presiona el botón "REINICIAR"

### Interfaz de Usuario

- Panel semi-transparente que cubre toda la pantalla
- Texto de felicitación en español
- Botón de reinicio estilizado
- Se crea automáticamente si no existe

## Requisitos

- Los bloques deben tener el tag "brick" (ya configurado en el prefab)
- Unity 2019.4 o superior
- Sistema de UI de Unity

## Notas

- El sistema es compatible con dispositivos móviles y PC
- La interfaz se adapta automáticamente al tamaño de la pantalla
- El reinicio recarga completamente la escena
