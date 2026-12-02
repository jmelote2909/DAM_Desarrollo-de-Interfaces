using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Media;

namespace TRABAJO_POR_PAREJAS_EJ3
{
    public partial class MainPage : ContentPage
    {
        // =========================================================================
        // VARIABLES Y OBJETOS DEL CODE-BEHIND
        // =========================================================================

        /// <summary>
        /// Color verde para el gesto activo/detectado (#81C784).
        /// </summary>
        private readonly Color ColorActivo = Color.FromArgb("#81C784");

        /// <summary>
        /// Color gris para los gestos inactivos (#CCCCCC).
        /// </summary>
        private readonly Color ColorInactivo = Color.FromArgb("#CCCCCC");

        /// <summary>
        /// Bandera para evitar capturas simultáneas mientras MediaPipe analiza una imagen.
        /// </summary>
        private bool _isDetecting = false;

        // =========================================================================
        // CONSTRUCTOR
        // =========================================================================

        public MainPage()
        {
            InitializeComponent();
        }

        // =========================================================================
        // MANEJADORES DE EVENTOS (EVENT HANDLERS)
        // =========================================================================

        /// <summary>
        /// Manejador del botón 'Capturar y Detectar Gesto'.
        /// Abre la cámara nativa mediante MediaPicker, optimiza la imagen capturada
        /// y la envía al HybridWebView para su análisis real con MediaPipe.
        /// </summary>
        private async void OnCapturarGestoClicked(object? sender, EventArgs e)
        {
            if (_isDetecting)
                return;

            _isDetecting = true;
            BtnCapturar.IsEnabled = false;

            try
            {
                if (!MediaPicker.Default.IsCaptureSupported)
                {
                    await DisplayAlertAsync("Cámara no disponible", "Este dispositivo no admite captura con cámara.", "Aceptar");
                    ResetearEstadoCaptura();
                    return;
                }

                // 1. Solicitar permiso de cámara en tiempo de ejecución
                var permisoCamara = await Permissions.CheckStatusAsync<Permissions.Camera>();
                if (permisoCamara != PermissionStatus.Granted)
                {
                    permisoCamara = await Permissions.RequestAsync<Permissions.Camera>();
                    if (permisoCamara != PermissionStatus.Granted)
                    {
                        await DisplayAlertAsync("Permiso requerido", "Se requiere permiso de acceso a la cámara para capturar el gesto.", "Aceptar");
                        ResetearEstadoCaptura();
                        return;
                    }
                }

                // 2. Abrir la cámara nativa y esperar la fotografía
                FileResult? fotoCapturada = await MediaPicker.Default.CapturePhotoAsync();
                if (fotoCapturada == null)
                {
                    // El usuario canceló la captura
                    ResetearEstadoCaptura();
                    return;
                }

                ResultSummaryLabel.Text = "Procesando imagen con MediaPipe...";

                // 3. Convertir la imagen a Base64 (redimensionada y con orientación EXIF corregida en Android)
                byte[] imageBytes = await PrepararImagenAsync(fotoCapturada);
                string base64 = Convert.ToBase64String(imageBytes);
                string dataUrl = $"data:image/jpeg;base64,{base64}";

                // 4. Enviar la imagen al HybridWebView para ejecutar MediaPipe GestureRecognizer
                GestureWebView.SendRawMessage(dataUrl);
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error de Captura", $"Ocurrió un error al capturar la imagen: {ex.Message}", "Aceptar");
                ResetearEstadoCaptura();
            }
        }

        /// <summary>
        /// Manejador del evento RawMessageReceived del HybridWebView.
        /// Recibe los resultados reales de MediaPipe (gesto, puntuación de confianza y estado).
        /// </summary>
        private void OnHybridRawMessageReceived(object? sender, HybridWebViewRawMessageReceivedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(e.Message))
                return;

            MainThread.BeginInvokeOnMainThread(async () =>
            {
                try
                {
                    using JsonDocument doc = JsonDocument.Parse(e.Message);
                    JsonElement root = doc.RootElement;
                    string? type = root.TryGetProperty("type", out var tProp) ? tProp.GetString() : null;

                    if (type == "ready")
                    {
                        ResultSummaryLabel.Text = "MediaPipe listo. Haz una foto a tu mano.";
                        return;
                    }

                    if (type == "error")
                    {
                        string msg = root.TryGetProperty("message", out var mProp)
                            ? mProp.GetString() ?? "Error desconocido"
                            : "Error desconocido";
                        ResultSummaryLabel.Text = $"Error: {msg}";
                        ResetearEstadoCaptura();
                        return;
                    }

                    if (type == "result")
                    {
                        bool hasHand = root.TryGetProperty("hasHand", out var hProp) && hProp.GetBoolean();
                        string categoryName = root.TryGetProperty("categoryName", out var cProp)
                            ? cProp.GetString() ?? "None"
                            : "None";
                        double score = root.TryGetProperty("score", out var sProp) ? sProp.GetDouble() : 0.0;

                        ActualizarResultadoReal(hasHand, categoryName, score);
                        ResetearEstadoCaptura();

                        try
                        {
                            HapticFeedback.Default.Perform(HapticFeedbackType.Click);
                        }
                        catch
                        {
                            // Ignorar en plataformas sin motor háptico
                        }
                    }
                }
                catch (Exception ex)
                {
                    await DisplayAlertAsync("Error de Análisis", $"No se pudo interpretar la respuesta de MediaPipe: {ex.Message}", "Aceptar");
                    ResetearEstadoCaptura();
                }
            });
        }

        // =========================================================================
        // MÉTODOS AUXILIARES
        // =========================================================================

        /// <summary>
        /// Mapea la categoría real devuelta por MediaPipe a los 4 gestos de la UI
        /// y actualiza la tarjeta activa y el texto de confianza.
        /// </summary>
        private void ActualizarResultadoReal(bool hasHand, string categoryName, double score)
        {
            double porcentaje = score * 100.0;

            string? gestoUi = categoryName switch
            {
                "Thumb_Up" => "Pulgar arriba",
                "Victory" => "Victoria",
                "Open_Palm" => "Palma abierta",
                "Closed_Fist" => "Puño cerrado",
                _ => null
            };

            // Resaltar en verde solo el gesto reconocido si pertenece a los 4 detectables
            CardPulgarArriba.BackgroundColor = (gestoUi == "Pulgar arriba") ? ColorActivo : ColorInactivo;
            CardVictoria.BackgroundColor = (gestoUi == "Victoria") ? ColorActivo : ColorInactivo;
            CardPalmaAbierta.BackgroundColor = (gestoUi == "Palma abierta") ? ColorActivo : ColorInactivo;
            CardPunoCerrado.BackgroundColor = (gestoUi == "Puño cerrado") ? ColorActivo : ColorInactivo;

            if (!hasHand)
            {
                ResultSummaryLabel.Text = "No se detectó ninguna mano en la foto. Intenta enfocarla mejor.";
                ResultSummaryLabel.TextColor = Color.FromArgb("#D32F2F");
                return;
            }

            if (gestoUi != null)
            {
                string emoji = gestoUi switch
                {
                    "Pulgar arriba" => "👍",
                    "Victoria" => "✌️",
                    "Palma abierta" => "✋",
                    "Puño cerrado" => "✊",
                    _ => ""
                };
                ResultSummaryLabel.Text = $"Detectado: {gestoUi} {emoji} (Confianza: {porcentaje:F1}%)";
                ResultSummaryLabel.TextColor = Color.FromArgb("#2E7D32");
            }
            else if (categoryName == "None")
            {
                ResultSummaryLabel.Text = "Mano detectada, pero el gesto no coincide con ninguno de los 4.";
                ResultSummaryLabel.TextColor = Color.FromArgb("#E65100");
            }
            else
            {
                ResultSummaryLabel.Text = $"Gesto detectado por MediaPipe: {categoryName} ({porcentaje:F1}%)";
                ResultSummaryLabel.TextColor = Color.FromArgb("#E65100");
            }
        }

        private void ResetearEstadoCaptura()
        {
            BtnCapturar.IsEnabled = true;
            _isDetecting = false;
        }

        /// <summary>
        /// Prepara los bytes JPEG de la imagen capturada. En Android redimensiona a máx. 960px
        /// aplicando la rotación EXIF para que la transferencia al WebView y la inferencia sean rápidas.
        /// </summary>
        private static async Task<byte[]> PrepararImagenAsync(FileResult foto)
        {
            using var stream = await foto.OpenReadAsync();
            using var ms = new MemoryStream();
            await stream.CopyToAsync(ms);
            byte[] originalBytes = ms.ToArray();

#if ANDROID
            string? fullPath = foto.FullPath;
            return await Task.Run(() => RedimensionarYRotarAndroid(originalBytes, fullPath, 960));
#else
            return originalBytes;
#endif
        }

#if ANDROID
        private static byte[] RedimensionarYRotarAndroid(byte[] imageBytes, string? fullPath, int maxDimension)
        {
            int orientation = 1; // EXIF Normal
            if (!string.IsNullOrEmpty(fullPath) && File.Exists(fullPath))
            {
                var exif = new Android.Media.ExifInterface(fullPath);
                orientation = exif.GetAttributeInt(Android.Media.ExifInterface.TagOrientation, 1);
            }
            else if (OperatingSystem.IsAndroidVersionAtLeast(24))
            {
                using var exifStream = new MemoryStream(imageBytes);
                var exif = new Android.Media.ExifInterface(exifStream);
                orientation = exif.GetAttributeInt(Android.Media.ExifInterface.TagOrientation, 1);
            }

            using var originalBitmap = Android.Graphics.BitmapFactory.DecodeByteArray(imageBytes, 0, imageBytes.Length);
            if (originalBitmap == null)
                return imageBytes;

            int width = originalBitmap.Width;
            int height = originalBitmap.Height;
            float scale = Math.Min(1f, (float)maxDimension / Math.Max(width, height));

            var matrix = new Android.Graphics.Matrix();
            if (scale < 1f)
            {
                matrix.PostScale(scale, scale);
            }

            // Constantes estándar EXIF: 6 = 90°, 3 = 180°, 8 = 270°
            switch (orientation)
            {
                case 6:
                    matrix.PostRotate(90);
                    break;
                case 3:
                    matrix.PostRotate(180);
                    break;
                case 8:
                    matrix.PostRotate(270);
                    break;
                case 2:
                    matrix.PostScale(-1, 1);
                    break;
                case 4:
                    matrix.PostScale(1, -1);
                    break;
                case 5:
                    matrix.PostRotate(90);
                    matrix.PostScale(-1, 1);
                    break;
                case 7:
                    matrix.PostRotate(270);
                    matrix.PostScale(-1, 1);
                    break;
            }

            using var processedBitmap = Android.Graphics.Bitmap.CreateBitmap(
                originalBitmap, 0, 0, width, height, matrix, true);

            using var outStream = new MemoryStream();
            processedBitmap.Compress(Android.Graphics.Bitmap.CompressFormat.Jpeg!, 85, outStream);
            return outStream.ToArray();
        }
#endif
    }
}
