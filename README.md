# 🐦 Flappy Bird - Unity

Juego 2D desarrollado en Unity donde controlas un pájaro que debe atravesar obstáculos el mayor tiempo posible sin chocar.

---

## 🎮 Cómo jugar
- Pulsa **SPACE** o haz click para hacer volar al pájaro
- Evita las tuberías
- Mantente con vida el mayor tiempo posible
- Consigue la mayor puntuación posible

---

## 🧩 Gameplay

### Objetos principales
- Pájaro (jugador)
- Tubería superior
- Tubería inferior
- Hueco entre tuberías
- Suelo
- Meta
- Fondo (cielo con nubes)

### HUD
- Contador de puntos
- High Score

---

## 🧠 Menús y pantallas
- Menú principal (botón Play)
- Tutorial (instrucciones básicas)
- Gameplay
- Game Over
- Victory

---

## 🔁 Flujo del juego
Menú → Tutorial → Gameplay → Game Over / Victory → Menú

---

## ⚙️ Comportamientos principales

### 🐦 Pájaro
- Física 2D con gravedad
- Impulso hacia arriba al pulsar SPACE
- Rotación según velocidad vertical
- Colisiones activas

### 🟩 Obstáculos (tuberías)
- Movimiento constante hacia la izquierda
- Colisión = Game Over

### 🎯 Hueco
- No tiene colisión
- Aumenta puntuación al ser cruzado

### 🏁 Meta
- Finaliza el juego con Victory

---

## 🔊 Audio
- Sonido de salto
- Sonido de puntuación
- Sonido de colisión

---

## 🛠️ Tecnologías
- Unity
- C#

---

## 📸 Gameplay
<img width="440" height="309" alt="Captura de pantalla 2026-05-26 130633" src="https://github.com/user-attachments/assets/d7131177-7953-4ce0-a5f7-71c2f63f7a43" />

<img width="437" height="303" alt="Captura de pantalla 2026-05-26 130716" src="https://github.com/user-attachments/assets/c893ba07-0e7a-4a12-aa3d-9851dbe83b6f" />


---

## 🚀 Estado del proyecto
✔ Jugable  
✔ Completo (menús + gameplay + victoria)  
