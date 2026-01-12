# Flujo del Juego Ricochet - Guía Completa

## 🎮 **Cómo Debería Funcionar el Juego**

### **1. Inicio del Juego**

- **Bola**: Está pegada al paddle (no se mueve)
- **Paddle**: Se puede mover con teclado o toque
- **Bricks**: Se generan automáticamente en la parte superior
- **UI**: Muestra el nivel actual y contador de bricks

### **2. Lanzamiento de la Bola**

- **Teclado**: Presiona **ESPACIO**
- **Mouse**: Haz **clic izquierdo**
- **Móvil**: **Swipe hacia arriba** en la pantalla
- **Resultado**: La bola se lanza hacia arriba

### **3. Jugabilidad**

- **Destruir Bricks**: La bola rebota y destruye los bricks
- **Rebote en Paddle**: La bola rebota en el paddle con ángulo variable
- **Pérdida**: Si la bola toca el fondo, vuelve al paddle
- **Continuar**: Presiona ESPACIO para relanzar

### **4. Victoria de Nivel**

- **Condición**: Todos los bricks destruidos
- **Pausa**: El juego se pausa automáticamente
- **Mensaje**: Aparece panel de victoria
- **Opciones**:
  - **ESPACIO**: Avanza al siguiente nivel
  - **Tocar pantalla**: Reinicia el nivel actual

### **5. Progresión de Niveles**

- **5 Niveles**: Dificultad progresiva
- **Nivel 1**: 3x6 bricks (Fácil)
- **Nivel 2**: 4x8 bricks (Medio)
- **Nivel 3**: 5x10 bricks (Difícil)
- **Nivel 4**: 6x8 bricks (Aleatorio)
- **Nivel 5**: 7x12 bricks (Experto)

### **6. Reinicio Completo**

- **Después del Nivel 5**: Vuelve al Nivel 1
- **Bricks**: Se regeneran automáticamente
- **Bola**: Vuelve al paddle
- **Estado**: Todo se reinicia correctamente

## 🔧 **Configuración del Sistema**

### **Scripts Requeridos**

1. **GameSetup**: Configura todo automáticamente
2. **GameManager**: Maneja la lógica del juego
3. **LevelManager**: Controla los niveles
4. **BrickSpawner**: Genera los bricks
5. **BallController**: Controla la bola
6. **PaddleController**: Controla el paddle
7. **WinUI**: Interfaz de victoria
8. **LevelUI**: Información del nivel
9. **GameTester**: Herramientas de debug

### **Configuración Automática**

```csharp
// Solo necesitas añadir esto a cualquier GameObject:
GameSetup gameSetup = gameObject.AddComponent<GameSetup>();
```

## 🧪 **Herramientas de Testing**

### **GameTester - Controles de Debug**

- **W**: Simula victoria (destruye todos los bricks)
- **R**: Reinicio manual del juego
- **N**: Avanza al siguiente nivel
- **I**: Muestra información del estado del juego

### **Logs de Debug**

El sistema genera logs detallados en la consola:

- Contador de bricks cada 10 frames
- Estado de conexión de UI
- Información de niveles
- Errores y advertencias

## 🐛 **Problemas Comunes y Soluciones**

### **Problema: La bola se mueve automáticamente**

**Solución**: Verifica que `inPlay = false` al inicio en BallController

### **Problema: Los bricks no se regeneran**

**Solución**:

1. Presiona **I** para ver el estado del juego
2. Verifica que BrickSpawner y LevelManager estén presentes
3. Usa **R** para reinicio manual

### **Problema: No aparece mensaje de victoria**

**Solución**:

1. Presiona **W** para simular victoria
2. Verifica logs en consola
3. Asegúrate de que WinUI esté conectado

### **Problema: El juego no avanza de nivel**

**Solución**:

1. Verifica que LevelManager tenga niveles configurados
2. Usa **N** para avanzar manualmente
3. Revisa logs de conexión

## 📋 **Checklist de Verificación**

### **Al Iniciar el Juego**

- [ ] Bola está pegada al paddle
- [ ] Paddle se puede mover
- [ ] Bricks aparecen en pantalla
- [ ] UI muestra nivel actual
- [ ] Contador de bricks funciona

### **Durante el Juego**

- [ ] Bola se lanza con ESPACIO
- [ ] Bricks se destruyen al tocarlos
- [ ] Bola rebota correctamente
- [ ] Paddle responde a colisiones

### **Al Completar Nivel**

- [ ] Juego se pausa
- [ ] Mensaje de victoria aparece
- [ ] ESPACIO avanza al siguiente nivel
- [ ] Tocar reinicia el nivel actual

### **Al Reiniciar**

- [ ] Nuevos bricks aparecen
- [ ] Bola vuelve al paddle
- [ ] UI se actualiza
- [ ] Juego continúa normalmente

## 🎯 **Comandos de Testing Rápidos**

```csharp
// En la consola de Unity o usando GameTester:
W - Simular victoria
R - Reinicio manual
N - Siguiente nivel
I - Información del estado
```

## 📱 **Compatibilidad**

- ✅ **PC**: Teclado y mouse
- ✅ **Móvil**: Controles táctiles
- ✅ **Diferentes resoluciones**: UI responsive
- ✅ **Unity 2019.4+**: Compatible

## 🔄 **Flujo de Desarrollo**

1. Añade `GameSetup` a la escena
2. Prueba con controles de debug
3. Verifica logs en consola
4. Ajusta configuración según necesidad
5. Prueba en diferentes dispositivos
