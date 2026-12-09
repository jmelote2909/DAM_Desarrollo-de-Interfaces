# UNIDAD 2 - INTERFAZ NATURAL DE USUARIO (NUI)
## Trabajo Práctico por Parejas: Ejercicio 3 - Detección Corporal (Gestos con MediaPipe)
### Asignatura: Desarrollo de Interfaces | IES Marqués de Comares
### Fecha de entrega: 16 de diciembre

---

## 1. Descripción General del Proyecto

Esta aplicación móvil desarrollada en **.NET MAUI** implementa una **Interfaz Natural de Usuario (NUI)** real orientada a la **Detección Corporal** (*Criterio e - Detección de partes del cuerpo*).

A diferencia de una simulación estática, la aplicación utiliza la **cámara real del teléfono** y visión artificial mediante **Google MediaPipe Gesture Recognizer** ejecutado dentro de un **`HybridWebView`**:

1. El usuario pulsa **"Capturar y Detectar Gesto"**.
2. La app solicita permiso de cámara y abre la cámara nativa del móvil (`MediaPicker`).
3. Tras tomar la fotografía de la mano, C# corrige su orientación EXIF y la optimiza para enviarla al `HybridWebView`.
4. **MediaPipe (`@mediapipe/tasks-vision`)** detecta los **21 puntos clave (landmarks)** de la mano, dibuja sobre la fotografía las **líneas verdes** del esqueleto y los **puntos rojos** de las articulaciones, y clasifica el gesto con su porcentaje real de confianza.
5. La interfaz ilumina en **verde (`#81C784`)** la tarjeta correspondiente en la cuadrícula de los **4 gestos reconocibles**:
   - **Pulgar arriba** (`Thumb_Up`) 👍
   - **Victoria** (`Victory`) ✌️
   - **Palma abierta** (`Open_Palm`) ✋
   - **Puño cerrado** (`Closed_Fist`) ✊

---

## 2. Arquitectura de Página Única (XAML + Code-Behind)

Cumpliendo la pauta del trabajo, toda la interfaz y la lógica principal de la aplicación residen en **una única página XAML con su archivo code-behind**:

- **`MainPage.xaml`**: Define la estructura visual declarativa de la pantalla única (`ContentPage`).
- **`MainPage.xaml.cs`**: Contiene la clase parcial `MainPage`, las variables de estado, la captura de cámara, los manejadores de eventos y la actualización de la UI.
- **`AppShell.xaml`**: Contenedor raíz (`Shell`) que carga únicamente `MainPage` como ruta inicial (`Home`).
- **`Resources/Raw/wwwroot/index.html`**: Recurso web embebido que carga `HybridWebView` para ejecutar MediaPipe en JavaScript.

---

## 3. Comprensión y Explicación de los Elementos de la Interfaz en XAML (`MainPage.xaml`)

| Elemento XAML | Qué es (Comprensión) | Uso en nuestra aplicación (Explicación) |
| :--- | :--- | :--- |
| **`ContentPage`** | Contenedor raíz de una pantalla en .NET MAUI. | Define la única página de la app con fondo blanco (`BackgroundColor="White"`). |
| **`ScrollView`** | Contenedor con desplazamiento vertical automático. | Evita que el contenido se corte en pantallas móviles pequeñas o con distinta relación de aspecto. |
| **`VerticalStackLayout`** | Layout que apila sus elementos hijos uno debajo del otro en vertical. | Estructura los bloques principales de arriba abajo: cabecera, visor, botón, texto de resultado y sección de gestos. |
| **`Label`** | Control de texto de solo lectura. | Muestra el título (*"Detección de Gestos Corporales"*), el subtítulo del criterio, el resultado dinámico (`x:Name="ResultSummaryLabel"`) y el texto de cada tarjeta. |
| **`Border`** | Contenedor visual que permite fondo, bordes y esquinas redondeadas (`StrokeShape`). | Se usa en dos sitios: 1) como marco negro (`HeightRequest="280"`, `RoundRectangle 4`) para el visor de cámara; 2) como tarjetas redondeadas (`RoundRectangle 6`) para los 4 gestos (`CardPulgarArriba`, `CardVictoria`, `CardPalmaAbierta`, `CardPunoCerrado`). |
| **`HybridWebView`** | Control nativo de .NET MAUI que renderiza HTML/JS local y permite comunicación bidireccional con C#. | Con `x:Name="GestureWebView"`, carga `wwwroot/index.html`, muestra el estado inicial, renderiza el `<canvas>` con la foto capturada y dibuja los 21 landmarks de MediaPipe. |
| **`Button`** | Botón interactivo que responde a pulsaciones del usuario. | `x:Name="BtnCapturar"` (*"Capturar y Detectar Gesto"*), estilizado en azul (`#2196F3`, `CornerRadius="6"`, `HeightRequest="46"`), inicia la captura con la cámara. |
| **`Grid`** | Layout en forma de tabla de filas y columnas. | Organiza la sección *"Gestos Detectables"* en una cuadrícula de $2 \times 2$ (`ColumnDefinitions="*, *"`, `RowDefinitions="70, 70"`, `ColumnSpacing="14"`, `RowSpacing="14"`). |

---

## 4. APIs Investigadas y Utilizadas en el Proyecto

Para implementar la detección corporal real sin necesidad de servidores externos ni API Keys:

1. **`MediaPicker` (`Microsoft.Maui.Media`) + `Permissions` (`Microsoft.Maui.ApplicationModel`)**
   - **Para qué sirve:** Acceder al hardware de cámara del dispositivo de forma multiplataforma.
   - **Cómo se usa:** Se comprueba `MediaPicker.Default.IsCaptureSupported`, se solicita el permiso `Permissions.Camera` en tiempo de ejecución y se invoca `await MediaPicker.Default.CapturePhotoAsync()` para obtener el `FileResult` de la foto real.

2. **`HybridWebView` (`Microsoft.Maui.Controls`)**
   - **Para qué sirve:** Ejecutar JavaScript moderno dentro de la app .NET MAUI y comunicarlo con C# sin depender de APIs web externas.
   - **Cómo se usa:** Carga `_framework/hybridwebview.js` en `index.html`. C# envía la fotografía en Base64 mediante `GestureWebView.SendRawMessage(dataUrl)` y JavaScript devuelve el JSON con el resultado mediante `window.HybridWebView.SendRawMessage(...)`.

3. **Google MediaPipe Gesture Recognizer (`@mediapipe/tasks-vision` v0.10.14)**
   - **Para qué sirve:** Modelo de visión artificial de Google gratuito y sin API Key que detecta manos en imágenes y clasifica gestos.
   - **Cómo funciona en la app:**
     - Descarga e inicializa `FilesetResolver` (WASM) y `GestureRecognizer` (con delegado `GPU` y respaldo automático a `CPU`) en modo `IMAGE`.
     - Llama a `gestureRecognizer.recognize(img)` sobre la foto capturada.
     - Obtiene los **21 puntos clave (landmarks)** en coordenadas normalizadas y los dibuja con `DrawingUtils` sobre el `<canvas>` (**líneas verdes `#00FF00`** para `HAND_CONNECTIONS` y **puntos rojos `#FF0000`** en cada articulación).
     - Si la mano está muy inclinada y MediaPipe devuelve `"None"`, la función `clasificarPorLandmarks(lm)` calcula las distancias geométricas invariantes a la rotación entre la muñeca (`lm[0]`) y las puntas/articulaciones de los dedos para clasificar los 4 gestos a partir de los puntos reales.

---

## 5. Comprensión de las Variables y Objetos del Code-Behind (`MainPage.xaml.cs`)

### Campos de la clase `MainPage`
| Variable / Campo | Tipo | Comprensión y función |
| :--- | :--- | :--- |
| `ColorActivo` | `Color` (`readonly`) | Color verde pastel (`#81C784`) aplicado al `BackgroundColor` de la tarjeta del gesto detectado. |
| `ColorInactivo` | `Color` (`readonly`) | Color gris claro (`#CCCCCC`) aplicado a las tarjetas no detectadas. |
| `_isDetecting` | `bool` | Bandera de control que impide iniciar una segunda captura mientras otra foto está siendo capturada o analizada. |

### Controles XAML referenciados desde C# (`x:Name`)
- `GestureWebView` (`HybridWebView`): Envía la foto en Base64 a JS y recibe los resultados.
- `BtnCapturar` (`Button`): Se desactiva (`IsEnabled = false`) durante la captura/análisis para evitar pulsaciones repetidas.
- `ResultSummaryLabel` (`Label`): Muestra mensajes de estado, errores, el gesto detectado y su porcentaje de confianza.
- `CardPulgarArriba`, `CardVictoria`, `CardPalmaAbierta`, `CardPunoCerrado` (`Border`): Tarjetas cuyo `BackgroundColor` cambia entre `ColorActivo` y `ColorInactivo`.

### Objetos principales usados en los métodos
| Objeto / Tipo | Dónde se usa | Para qué sirve |
| :--- | :--- | :--- |
| `PermissionStatus` | `OnCapturarGestoClicked` | Representa si el usuario concedió o denegó el permiso de cámara (`Permissions.Camera`). |
| `FileResult?` | `OnCapturarGestoClicked` | Referencia al archivo de foto devuelto por `CapturePhotoAsync()` (o `null` si el usuario cancela). |
| `JsonDocument` / `JsonElement` | `OnHybridRawMessageReceived` | Analiza (`Parse`) el string JSON recibido desde JavaScript para leer `type`, `hasHand`, `categoryName`, `score` y `message`. |
| `MemoryStream` | `PrepararImagenAsync` / `RedimensionarYRotarAndroid` | Flujo en memoria para leer los bytes de la foto original y guardar la imagen ya comprimida en JPEG (calidad 85). |
| `ExifInterface`, `Bitmap`, `Matrix` *(solo Android)* | `RedimensionarYRotarAndroid` | Leen la etiqueta EXIF de orientación (`TagOrientation`: `6` = 90°, `3` = 180°, `8` = 270°), escalan la foto a un máximo de 960 px y la rotan para que salga derecha. |

---

## ⚡ 6. Eventos que se Producen en la App

1. **Evento `Clicked` (de `BtnCapturar` en XAML):** Se dispara cuando el usuario pulsa el botón *"Capturar y Detectar Gesto"*.
2. **Evento `RawMessageReceived` (de `GestureWebView` en XAML):** Se dispara cada vez que el código JavaScript de `index.html` llama a `window.HybridWebView.SendRawMessage(...)` para enviar un estado (`ready`, `error` o `result`) hacia C#.
3. **Evento `HybridWebViewMessageReceived` (en JavaScript `index.html`):** Se dispara en el navegador embebido cuando C# ejecuta `GestureWebView.SendRawMessage(dataUrl)` enviando la imagen en Base64.
4. **Eventos `img.onload` / `img.onerror` (en JavaScript `index.html`):** Se disparan cuando el objeto `Image` de HTML5 termina de decodificar el `dataUrl` para dibujarlo en el `<canvas>` y ejecutar `gestureRecognizer.recognize(img)`, o si falla la carga.

---

## 7. Manejadores de Eventos y Flujo en la App

1. **`OnCapturarGestoClicked(object? sender, EventArgs e)`** *(Manejador de `Clicked`)*
   - Comprueba `_isDetecting` y deshabilita `BtnCapturar`.
   - Verifica soporte de cámara y solicita `Permissions.Camera`.
   - Llama a `MediaPicker.Default.CapturePhotoAsync()`. Si el usuario cancela, llama a `ResetearEstadoCaptura()`.
   - Optimiza la foto con `PrepararImagenAsync(...)` (redimensionado y rotación EXIF en Android), la convierte a `data:image/jpeg;base64,...` y la envía al `HybridWebView` con `GestureWebView.SendRawMessage(dataUrl)`.

2. **`OnHybridRawMessageReceived(object? sender, HybridWebViewRawMessageReceivedEventArgs e)`** *(Manejador de `RawMessageReceived`)*
   - Usa `MainThread.BeginInvokeOnMainThread(...)` para asegurar que cualquier cambio visual ocurra en el hilo de la interfaz.
   - Parsea el JSON de `e.Message`:
     - Si `type == "ready"`: indica en `ResultSummaryLabel` que MediaPipe está listo.
     - Si `type == "error"`: muestra el error y reactiva el botón con `ResetearEstadoCaptura()`.
     - Si `type == "result"`: llama a `ActualizarResultadoReal(hasHand, categoryName, score)`, reactiva el botón y ejecuta `HapticFeedback.Default.Perform(HapticFeedbackType.Click)`.

3. **Métodos auxiliares vinculados al resultado:**
   - **`ActualizarResultadoReal(...)`**: Traduce `"Thumb_Up"`, `"Victory"`, `"Open_Palm"` y `"Closed_Fist"` a los nombres en español, pinta la tarjeta ganadora en verde (`ColorActivo`) y el resto en gris (`ColorInactivo`), y muestra el porcentaje real de confianza (`score * 100.0`).
   - **`ResetearEstadoCaptura()`**: Restaura `BtnCapturar.IsEnabled = true` y `_isDetecting = false`.

---

## 8. Compilación y Ejecución en Visual Studio

1. Abrir la solución `TRABAJO-POR-PAREJAS-EJ3.slnx` en **Visual Studio**.
2. En la barra superior, junto al botón verde de ejecución (**Play**), seleccionar el destino:
   - **Android (Dispositivo físico recomendado):** `Framework` ➔ `net10.0-android` y elegir el móvil conectado por USB (con la **Depuración por USB** activada y autorizada).
   - **Windows:** `Windows Machine` (`net10.0-windows10.0.19041.0`).
3. Pulsar **F5** (o el botón **Play**) para compilar, instalar y ejecutar la aplicación.
