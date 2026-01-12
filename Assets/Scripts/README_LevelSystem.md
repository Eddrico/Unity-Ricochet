# Sistema de Niveles Dinámicos - Ricochet

## Descripción

Sistema completo para generar dinámicamente bloques al inicio de cada partida, con múltiples niveles de dificultad, patrones aleatorios y progresión automática.

## Archivos del Sistema

### 1. BrickSpawner.cs

**Función**: Genera dinámicamente bloques en la escena
**Características**:

- Spawn de bloques en patrón de cuadrícula
- Patrones aleatorios con probabilidad configurable
- Colores personalizables por fila
- Limpieza automática de bloques existentes
- Configuración flexible de tamaño y espaciado

**Configuración**:

```csharp
public int rows = 5;           // Número de filas
public int columns = 8;        // Número de columnas
public float brickWidth = 3f;  // Ancho del bloque
public float brickHeight = 1f; // Alto del bloque
public float spacingX = 0.2f;  // Espaciado horizontal
public float spacingY = 0.2f;  // Espaciado vertical
```

### 2. LevelManager.cs

**Función**: Maneja múltiples niveles con diferentes configuraciones
**Características**:

- 5 niveles predefinidos (Fácil a Experto)
- Configuración personalizable por nivel
- Progresión automática entre niveles
- Patrones aleatorios opcionales
- Colores personalizados por nivel

**Niveles Predefinidos**:

1. **Nivel 1 - Fácil**: 3x6 bloques (rojo, naranja, amarillo)
2. **Nivel 2 - Medio**: 4x8 bloques (rojo, naranja, amarillo, verde)
3. **Nivel 3 - Difícil**: 5x10 bloques (rojo, naranja, amarillo, verde, azul)
4. **Nivel 4 - Aleatorio**: 6x8 bloques con patrón aleatorio
5. **Nivel 5 - Experto**: 7x12 bloques (todos los colores)

### 3. LevelUI.cs

**Función**: Muestra información del nivel actual en pantalla
**Características**:

- Panel superior con información del nivel
- Contador de bloques restantes
- Actualización en tiempo real
- Interfaz automática y responsive

### 4. GameManager.cs (Actualizado)

**Nuevas Funcionalidades**:

- Integración con sistema de niveles
- Avance automático al siguiente nivel
- Mensajes personalizados por tipo de victoria
- Reinicio inteligente (mismo nivel o siguiente)

## Cómo Usar

### Configuración Automática (Recomendada)

1. Añade el script `GameSetup` a cualquier GameObject en tu escena
2. El sistema se configurará automáticamente con:
   - 5 niveles predefinidos
   - UI de información de nivel
   - Sistema de victoria mejorado

### Configuración Manual

1. **BrickSpawner**: Crea GameObject vacío → Añade `BrickSpawner`
2. **LevelManager**: Crea GameObject vacío → Añade `LevelManager` → Llama `CreatePresetLevels()`
3. **LevelUI**: Crea GameObject vacío → Añade `LevelUI`
4. **GameManager**: Conecta todas las referencias

## Funcionalidades del Sistema

### Generación Dinámica de Bloques

- ✅ **Patrón de Cuadrícula**: Bloques organizados en filas y columnas
- ✅ **Patrón Aleatorio**: Bloques con probabilidad configurable
- ✅ **Colores Dinámicos**: Diferentes colores por fila o aleatorios
- ✅ **Limpieza Automática**: Elimina bloques existentes antes de generar nuevos

### Sistema de Niveles

- ✅ **5 Niveles Predefinidos**: Dificultad progresiva
- ✅ **Configuración Flexible**: Filas, columnas, colores personalizables
- ✅ **Progresión Automática**: Avanza al siguiente nivel al completar uno
- ✅ **Reinicio Inteligente**: Mismo nivel o siguiente según contexto

### Interfaz de Usuario

- ✅ **Panel de Información**: Muestra nivel actual y progreso
- ✅ **Contador de Bloques**: Actualización en tiempo real
- ✅ **Mensajes Contextuales**: Diferentes mensajes según el tipo de victoria
- ✅ **Diseño Responsive**: Se adapta a diferentes tamaños de pantalla

### Integración con Sistema de Victoria

- ✅ **Mensajes Personalizados**: "Nivel Completado" vs "Juego Completado"
- ✅ **Avance Automático**: Presiona ESPACIO para siguiente nivel
- ✅ **Reinicio Flexible**: Toca pantalla para reiniciar nivel actual

## Métodos Públicos Útiles

### BrickSpawner

```csharp
public void SpawnBricks()           // Genera patrón de cuadrícula
public void SpawnRandomPattern()    // Genera patrón aleatorio
public void RespawnBricks()         // Regenera bloques
public void SetDifficulty(int rows, int columns)  // Cambia dificultad
```

### LevelManager

```csharp
public void LoadLevel(int levelIndex)     // Carga nivel específico
public void NextLevel()                   // Siguiente nivel
public void PreviousLevel()               // Nivel anterior
public void RestartCurrentLevel()         // Reinicia nivel actual
public string GetCurrentLevelInfo()       // Información del nivel
```

### LevelUI

```csharp
public void ShowLevelComplete()           // Muestra mensaje de victoria
public void ResetLevelDisplay()           // Resetea display
```

## Personalización

### Crear Nuevos Niveles

```csharp
LevelData newLevel = new LevelData {
    levelName = "Mi Nivel",
    rows = 4,
    columns = 7,
    randomPattern = false,
    customColors = new Color[] { Color.red, Color.blue }
};
```

### Configurar Patrón Aleatorio

```csharp
brickSpawner.SpawnRandomPattern();  // 70% probabilidad por defecto
// O modificar la probabilidad en el código
```

### Cambiar Colores

```csharp
brickSpawner.brickColors = new Color[] {
    Color.red, Color.green, Color.blue
};
```

## Requisitos

- Unity 2019.4 o superior
- Sistema de UI de Unity
- Bloques con tag "brick" (ya configurado)

## Notas Importantes

- El sistema es completamente automático una vez configurado
- Los bloques se generan al inicio de cada partida
- La progresión de niveles es automática
- Compatible con dispositivos móviles y PC
- No requiere configuración manual en el editor
