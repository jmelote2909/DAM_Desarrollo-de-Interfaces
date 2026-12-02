# UNIDAD 2 - INTERFAZ NATURAL DE USUARIO (NUI)
## Trabajo Práctico por Parejas: Ejercicio 3 - Detección Corporal (Gestos Reales con MediaPipe)
### Asignatura: Desarrollo de Interfaces | IES Marqués de Comares

---

## 🎯 1. Descripción General del Proyecto

Esta aplicación móvil desarrollada en **.NET MAUI** implementa una **Interfaz Natural de Usuario (NUI)** real orientada a la **Detección Corporal (Criterio e - Detección de partes del cuerpo)**, utilizando visión artificial en el propio dispositivo mediante **Google MediaPipe Gesture Recognizer**, **HybridWebView** y **MediaPicker**.

### Flujo real de la aplicación:
1. Al pulsar **"Capturar y Detectar Gesto"**, se solicita permiso de cámara y se abre la **cámara nativa del dispositivo** mediante `MediaPicker`.
2. El usuario toma una fotografía real de su mano haciendo uno de los 4 gestos.
3. La imagen se redimensiona y rota según sus metadatos EXIF en C#, se codifica en Base64 y se envía al **`HybridWebView`**.
4. Dentro del `HybridWebView`, el modelo real de **Google MediaPipe (`@mediapipe/tasks-vision`)** analiza la fotografía, localiza los **21 puntos clave (landmarks)** de la mano y dibuja sobre un `<canvas>` **líneas verdes conectando los dedos y puntos rojos en cada articulación**.
5. MediaPipe devuelve el gesto real reconocido y su puntuación de confianza exacta (`score`) a C#, iluminando en **verde (`#81C784`)** la tarjeta correspondiente en la cuadrícula:
   - **Pulgar arriba** (`Thumb_Up`) 👍
   - **Victoria** (`Victory`) ✌️
   - **Palma abierta** (`Open_Palm`) ✋
   - **Puño cerrado** (`Closed_Fist`) ✊

---

## 🔬 2. APIs Utilizadas en el Proyecto

| API / Tecnología | Rol en la Aplicación |
| :--- | :--- |
| **`MediaPicker` (.NET MAUI)** | Abre la cámara del sistema (`CapturePhotoAsync()`), gestiona el permiso `Permissions.Camera` y captura la fotografía real. |
| **`HybridWebView` (.NET MAUI)** | Aloja la vista HTML5/JS (`Resources/Raw/wwwroot/index.html`) y proporciona comunicación bidireccional entre C# y JavaScript mediante `SendRawMessage` y `RawMessageReceived`. |
| **`Google MediaPipe Gesture Recognizer`** | Ejecuta inferencia real en WebAssembly/GPU (`@mediapipe/tasks-vision`) sin necesidad de API Key. Detecta los 21 landmarks de la mano, dibuja el esqueleto (líneas verdes + puntos rojos) y clasifica el gesto con su confianza real. |

---

## 🎨 3. Elementos de la Interfaz de Usuario en XAML (`MainPage.xaml`)

| Elemento XAML | Propósito en la App |
| :--- | :--- |
| **`ContentPage`** | Página única de la aplicación con fondo blanco (`BackgroundColor="White"`). |
| **`ScrollView`** | Permite desplazamiento vertical en pantallas de cualquier tamaño. |
| **`VerticalStackLayout`** | Organiza verticalmente cabecera, visor, botón de captura, etiqueta de resultado y cuadrícula. |
| **`Border`** | Marco contenedor del visor (`HeightRequest="280"`) y de cada una de las 4 tarjetas de gestos con esquinas redondeadas (`RoundRectangle`). |
| **`HybridWebView` (`GestureWebView`)** | Renderiza el estado inicial, el `<canvas>` con la fotografía capturada y las líneas verdes / puntos rojos dibujados por MediaPipe. |
| **`Button` (`BtnCapturar`)** | Botón principal azul (`#2196F3`) que lanza la captura de cámara. |
| **`Label` (`ResultSummaryLabel`)** | Muestra el gesto detectado en español junto a su porcentaje real de confianza o mensajes de estado. |
| **`Grid`** | Cuadrícula $2 \times 2$ (`ColumnDefinitions="*, *"`, `RowDefinitions="70, 70"`) para mostrar los 4 gestos detectables. |

---

## 💻 4. Variables, Eventos y Manejadores en Code-Behind (`MainPage.xaml.cs`)

### Variables:
- `ColorActivo` (`#81C784`): Verde pastel para resaltar el gesto reconocido.
- `ColorInactivo` (`#CCCCCC`): Gris claro para los gestos no detectados.
- `_isDetecting` (`bool`): Evita lanzamientos concurrentes de la cámara mientras se procesa una imagen.

### Eventos y Manejadores:
- **`Clicked` -> `OnCapturarGestoClicked`:** Comprueba permisos de cámara, captura la foto con `MediaPicker.Default.CapturePhotoAsync()`, la optimiza en Android con `RedimensionarYRotarAndroid` (corrigiendo orientación EXIF) y la envía al `HybridWebView` con `GestureWebView.SendRawMessage(dataUrl)`.
- **`RawMessageReceived` -> `OnHybridRawMessageReceived`:** Escucha los mensajes JSON enviados desde JavaScript (`window.HybridWebView.SendRawMessage(...)`), procesa los eventos `ready`, `error` y `result`, y actualiza la interfaz en el hilo principal (`MainThread.BeginInvokeOnMainThread`).
- **`ActualizarResultadoReal`:** Traduce la categoría devuelta por MediaPipe (`Thumb_Up`, `Victory`, `Open_Palm`, `Closed_Fist`) a las tarjetas de la UI y muestra el porcentaje real de confianza.

---

## 🚀 5. Compilación y Ejecución

### Android (Dispositivo físico recomendado):
```powershell
dotnet build .\TRABAJO-POR-PAREJAS-EJ3\TRABAJO-POR-PAREJAS-EJ3.csproj -f net10.0-android
```

### Windows:
```powershell
dotnet build .\TRABAJO-POR-PAREJAS-EJ3\TRABAJO-POR-PAREJAS-EJ3.csproj -f net10.0-windows10.0.19041.0
```
