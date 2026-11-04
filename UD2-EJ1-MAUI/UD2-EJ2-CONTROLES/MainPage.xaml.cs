using System.Collections.ObjectModel;

namespace UD2_EJ2_CONTROLES;

public partial class MainPage : ContentPage
{
    private readonly List<TemaControl> todosLosTemas =
    [
        new("Label", "Texto", "Muestra texto que el usuario no puede editar.",
            "Text, FontSize, FontAttributes, TextColor y HorizontalTextAlignment.",
            "No tiene un evento de pulsación habitual.",
            "<Label Text=\"Título\" FontSize=\"24\" />"),
        new("Entry", "Entrada de datos", "Permite escribir una línea de texto.",
            "Text, Placeholder, Keyboard, IsPassword, MaxLength e IsReadOnly.",
            "TextChanged se ejecuta cuando cambia el texto.",
            "<Entry Placeholder=\"Escribe tu nombre\" />"),
        new("Editor", "Entrada de datos", "Permite escribir varias líneas, por ejemplo un comentario.",
            "Text, Placeholder, HeightRequest, MaxLength y AutoSize.",
            "TextChanged se ejecuta al modificar el contenido.",
            "<Editor Placeholder=\"Comentario\" HeightRequest=\"100\" />"),
        new("Button", "Interacción", "Ejecuta una acción cuando el usuario lo pulsa.",
            "Text, ImageSource, BackgroundColor, TextColor, CornerRadius e IsEnabled.",
            "Clicked se ejecuta al pulsarlo.",
            "<Button Text=\"Guardar\" Clicked=\"Guardar_Clicked\" />"),
        new("Image", "Contenido visual", "Muestra una imagen local o remota.",
            "Source, Aspect, WidthRequest, HeightRequest y Opacity.",
            "No recibe pulsaciones; para eso se utiliza ImageButton.",
            "<Image Source=\"dotnet_bot.png\" Aspect=\"AspectFit\" />"),
        new("ImageButton", "Interacción", "Muestra una imagen que funciona como un botón.",
            "Source, Aspect, WidthRequest, HeightRequest e IsEnabled.",
            "Clicked se ejecuta al pulsar la imagen.",
            "<ImageButton Source=\"icon.png\" Clicked=\"Imagen_Clicked\" />"),
        new("Border", "Diseño", "Dibuja un borde y puede contener otro control en su interior.",
            "Stroke, StrokeThickness, StrokeShape, BackgroundColor y Padding.",
            "Se usa para crear tarjetas, recuadros o paneles. Es la alternativa moderna a Frame.",
            "<Border Stroke=\"Blue\" StrokeShape=\"RoundRectangle 10\" />"),
        new("BoxView", "Diseño", "Muestra un rectángulo de un color, útil como separador.",
            "Color, WidthRequest y HeightRequest.",
            "No tiene interacción propia.",
            "<BoxView Color=\"DarkRed\" HeightRequest=\"4\" />"),
        new("Frame", "Diseño", "Agrupa contenido dentro de un marco con fondo y esquinas redondeadas.",
            "CornerRadius, BackgroundColor, Padding y HasShadow.",
            "Es un control antiguo; para nuevos diseños se recomienda Border.",
            "<Frame CornerRadius=\"10\"><Label Text=\"Tarjeta\" /></Frame>"),
        new("DatePicker", "Selección", "Permite elegir una fecha mediante un selector.",
            "Date, MinimumDate, MaximumDate y Format.",
            "DateSelected se ejecuta cuando cambia la fecha.",
            "<DatePicker Format=\"dd/MM/yyyy\" />"),
        new("TimePicker", "Selección", "Permite seleccionar una hora.",
            "Time, Format y TextColor.",
            "TimeSelected se ejecuta cuando cambia la hora.",
            "<TimePicker Format=\"HH:mm\" />"),
        new("Picker", "Selección", "Muestra una lista desplegable para escoger un elemento.",
            "ItemsSource, Items, SelectedItem, SelectedIndex y Title.",
            "SelectedIndexChanged se ejecuta al cambiar la selección.",
            "<Picker Title=\"Elige un color\" ItemsSource=\"{Binding Colores}\" />"),
        new("RadioButton", "Selección", "Permite elegir una opción entre varias del mismo grupo.",
            "Content, Value, GroupName e IsChecked.",
            "CheckedChanged se ejecuta al marcar o desmarcar la opción.",
            "<RadioButton Content=\"Rojo\" GroupName=\"Color\" />"),
        new("CheckBox", "Selección", "Permite marcar o desmarcar una opción independiente.",
            "IsChecked, Color e IsEnabled.",
            "CheckedChanged informa de si está marcado.",
            "<CheckBox IsChecked=\"False\" />"),
        new("Switch", "Selección", "Representa un interruptor con estado activado o desactivado.",
            "IsToggled, OnColor, ThumbColor e IsEnabled.",
            "Toggled se ejecuta cuando cambia el estado.",
            "<Switch IsToggled=\"True\" Toggled=\"Switch_Toggled\" />"),
        new("Slider", "Valores", "Permite seleccionar un valor desplazando un control deslizante.",
            "Minimum, Maximum, Value, MinimumTrackColor y ThumbColor.",
            "ValueChanged informa del valor anterior y del nuevo.",
            "<Slider Minimum=\"0\" Maximum=\"100\" Value=\"50\" />"),
        new("Stepper", "Valores", "Permite aumentar o reducir un valor numérico.",
            "Minimum, Maximum, Increment y Value.",
            "ValueChanged se ejecuta cuando cambia el número.",
            "<Stepper Minimum=\"0\" Maximum=\"10\" Increment=\"1\" />"),
        new("ProgressBar", "Estado", "Muestra el progreso de una operación entre 0 y 1.",
            "Progress y ProgressColor. Por ejemplo, 0.5 representa el 50 %.",
            "Normalmente se actualiza desde C# durante una tarea larga.",
            "<ProgressBar Progress=\"0.75\" ProgressColor=\"Green\" />"),
        new("ActivityIndicator", "Estado", "Indica que una operación está ejecutándose, sin mostrar porcentaje.",
            "IsRunning, Color e IsVisible.",
            "Se activa antes de una tarea y se desactiva al terminar.",
            "<ActivityIndicator IsRunning=\"True\" Color=\"Red\" />"),
        new("SearchBar", "Entrada de datos", "Permite escribir texto para buscar o filtrar información.",
            "Text, Placeholder, CancelButtonColor y Keyboard.",
            "TextChanged reacciona mientras se escribe y SearchButtonPressed al confirmar.",
            "<SearchBar Placeholder=\"Buscar\" TextChanged=\"Buscar_TextChanged\" />"),
        new("CollectionView", "Listas", "Muestra colecciones de elementos de forma eficiente y personalizable.",
            "ItemsSource, ItemTemplate, ItemsLayout y SelectionMode.",
            "SelectionChanged se ejecuta al seleccionar uno o varios elementos.",
            "<CollectionView ItemsSource=\"{Binding Personas}\" />"),
        new("ListView", "Listas", "Muestra elementos en forma de lista.",
            "ItemsSource, ItemTemplate, RowHeight y SelectionMode.",
            "ItemSelected se ejecuta al seleccionar un elemento. Para proyectos nuevos se suele preferir CollectionView.",
            "<ListView ItemsSource=\"{Binding Personas}\" />"),
        new("ScrollView", "Layouts", "Permite desplazarse cuando el contenido no cabe en la pantalla.",
            "Content, Orientation y HorizontalScrollBarVisibility.",
            "Debe contener normalmente un único control principal, como un VerticalStackLayout.",
            "<ScrollView><VerticalStackLayout /></ScrollView>"),
        new("Grid", "Layouts", "Organiza los controles en filas y columnas.",
            "RowDefinitions, ColumnDefinitions, Row y Column.",
            "No tiene eventos propios; distribuye el espacio de sus hijos.",
            "<Grid RowDefinitions=\"Auto,*\" ColumnDefinitions=\"*,*\" />"),
        new("VerticalStackLayout", "Layouts", "Coloca sus elementos uno debajo de otro.",
            "Spacing, Padding, Margin y opciones de alineación.",
            "No tiene eventos propios; organiza sus controles hijos.",
            "<VerticalStackLayout Spacing=\"10\"><Label Text=\"Uno\" /></VerticalStackLayout>"),
        new("HorizontalStackLayout", "Layouts", "Coloca sus elementos de izquierda a derecha.",
            "Spacing, Padding, Margin y opciones de alineación.",
            "No tiene eventos propios; organiza sus controles hijos.",
            "<HorizontalStackLayout><Button Text=\"Sí\" /><Button Text=\"No\" /></HorizontalStackLayout>")
    ];

    public ObservableCollection<TemaControl> TemasVisibles { get; } = [];

    public IReadOnlyList<string> Categorias { get; } =
    [
        "Todas las categorías",
        "Texto",
        "Entrada de datos",
        "Interacción",
        "Contenido visual",
        "Diseño",
        "Selección",
        "Valores",
        "Estado",
        "Listas",
        "Layouts"
    ];

    public MainPage()
    {
        InitializeComponent();
        BindingContext = this;

        foreach (TemaControl tema in todosLosTemas)
        {
            tema.EjemploVisual = CrearEjemplo(tema);
            TemasVisibles.Add(tema);
        }

        filtroCategoria.SelectedIndex = 0;
    }

    private View CrearEjemplo(TemaControl tema)
    {
        return tema.Nombre switch
        {
            "Label" => new Label
            {
                Text = "Este es un Label de ejemplo",
                FontSize = 18,
                FontAttributes = FontAttributes.Bold,
                TextColor = Colors.DarkBlue
            },
            "Entry" => new Entry
            {
                Placeholder = "Escribe aquí tu nombre",
                ClearButtonVisibility = ClearButtonVisibility.WhileEditing
            },
            "Editor" => new Editor
            {
                Placeholder = "Escribe un comentario de varias líneas",
                HeightRequest = 90,
                AutoSize = EditorAutoSizeOption.TextChanges
            },
            "Button" => CrearBotonEjemplo(),
            "Image" => new Image
            {
                Source = "dotnet_bot.png",
                HeightRequest = 100,
                Aspect = Aspect.AspectFit
            },
            "ImageButton" => CrearBotonImagenEjemplo(),
            "Border" => new Border
            {
                Stroke = Colors.DarkBlue,
                StrokeThickness = 2,
                Padding = 10,
                Content = new Label { Text = "Contenido dentro de un Border" }
            },
            "BoxView" => new BoxView
            {
                Color = Colors.DarkRed,
                HeightRequest = 12,
                HorizontalOptions = LayoutOptions.Fill
            },
            "Frame" => new Frame
            {
                CornerRadius = 10,
                BackgroundColor = Colors.LightBlue,
                Padding = 10,
                Content = new Label { Text = "Contenido dentro de un Frame" }
            },
            "DatePicker" => new DatePicker
            {
                MinimumDate = DateTime.Today.AddYears(-1),
                MaximumDate = DateTime.Today.AddYears(1),
                Date = DateTime.Today,
                Format = "dd/MM/yyyy"
            },
            "TimePicker" => new TimePicker
            {
                Time = DateTime.Now.TimeOfDay,
                Format = "HH:mm"
            },
            "Picker" => CrearPickerEjemplo(),
            "RadioButton" => new VerticalStackLayout
            {
                Spacing = 2,
                Children =
                {
                    new RadioButton { Content = "Opción A", GroupName = "Ejemplo" },
                    new RadioButton { Content = "Opción B", GroupName = "Ejemplo" }
                }
            },
            "CheckBox" => new HorizontalStackLayout
            {
                Spacing = 8,
                Children =
                {
                    new CheckBox(),
                    new Label { Text = "Acepto esta opción", VerticalOptions = LayoutOptions.Center }
                }
            },
            "Switch" => new Switch { IsToggled = false, OnColor = Colors.Green },
            "Slider" => CrearSliderEjemplo(),
            "Stepper" => CrearStepperEjemplo(),
            "ProgressBar" => CrearProgresoEjemplo(),
            "ActivityIndicator" => new ActivityIndicator
            {
                IsRunning = true,
                Color = Colors.Red,
                HorizontalOptions = LayoutOptions.Start
            },
            "SearchBar" => new SearchBar { Placeholder = "Escribe para buscar" },
            "CollectionView" => CrearCollectionViewEjemplo(),
            "ListView" => CrearListViewEjemplo(),
            "ScrollView" => new ScrollView
            {
                HeightRequest = 70,
                Content = new Label
                {
                    Text = "Este texto está dentro de un ScrollView. Desliza si ocupa más espacio.",
                    LineBreakMode = LineBreakMode.WordWrap
                }
            },
            "Grid" => CrearGridEjemplo(),
            "VerticalStackLayout" => new VerticalStackLayout
            {
                Spacing = 3,
                Children =
                {
                    new Label { Text = "Primer elemento" },
                    new Label { Text = "Segundo elemento" }
                }
            },
            "HorizontalStackLayout" => new HorizontalStackLayout
            {
                Spacing = 10,
                Children =
                {
                    new Button { Text = "Izquierda" },
                    new Button { Text = "Derecha" }
                }
            },
            _ => new Label { Text = "Ejemplo no disponible" }
        };
    }

    private Button CrearBotonEjemplo()
    {
        Button boton = new()
        {
            Text = "Púlsame para probarlo",
            BackgroundColor = Colors.DarkBlue,
            TextColor = Colors.White
        };
        boton.Clicked += async (_, _) => await DisplayAlertAsync(
            "Button", "Has pulsado el botón correctamente.", "Aceptar");
        return boton;
    }

    private ImageButton CrearBotonImagenEjemplo()
    {
        ImageButton boton = new()
        {
            Source = "dotnet_bot.png",
            HeightRequest = 80,
            WidthRequest = 130,
            Aspect = Aspect.AspectFit
        };
        boton.Clicked += async (_, _) => await DisplayAlertAsync(
            "ImageButton", "También puedes pulsar una imagen.", "Aceptar");
        return boton;
    }

    private Picker CrearPickerEjemplo()
    {
        Picker picker = new()
        {
            Title = "Selecciona un color"
        };
        picker.ItemsSource = new[] { "Rojo", "Verde", "Azul", "Amarillo" };
        picker.SelectedIndexChanged += async (_, _) =>
        {
            if (picker.SelectedItem is not null)
            {
                await DisplayAlertAsync("Picker", $"Has elegido {picker.SelectedItem}.", "Aceptar");
            }
        };
        return picker;
    }

    private View CrearSliderEjemplo()
    {
        Slider slider = new() { Minimum = 0, Maximum = 100, Value = 50 };
        Label valor = new() { Text = "Valor: 50", VerticalOptions = LayoutOptions.Center };
        slider.ValueChanged += (_, e) => valor.Text = $"Valor: {e.NewValue:0}";
        return new VerticalStackLayout { Children = { slider, valor } };
    }

    private View CrearStepperEjemplo()
    {
        Stepper stepper = new() { Minimum = 0, Maximum = 10, Increment = 1, Value = 1 };
        Label valor = new() { Text = "Cantidad: 1", VerticalOptions = LayoutOptions.Center };
        stepper.ValueChanged += (_, e) => valor.Text = $"Cantidad: {e.NewValue:0}";
        return new HorizontalStackLayout { Spacing = 12, Children = { stepper, valor } };
    }

    private View CrearProgresoEjemplo()
    {
        ProgressBar progreso = new() { Progress = 0.4, ProgressColor = Colors.Green };
        Button avanzar = new() { Text = "Avanzar" };
        avanzar.Clicked += (_, _) => progreso.Progress = Math.Min(1, progreso.Progress + 0.1);
        return new VerticalStackLayout { Children = { progreso, avanzar } };
    }

    private Grid CrearGridEjemplo()
    {
        Grid grid = new()
        {
            HeightRequest = 60,
            RowDefinitions = new RowDefinitionCollection
            {
                new RowDefinition(GridLength.Star),
                new RowDefinition(GridLength.Star)
            },
            ColumnDefinitions = new ColumnDefinitionCollection
            {
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Star)
            }
        };

        grid.Add(new Label { Text = "Fila 0, columna 0", BackgroundColor = Colors.LightBlue }, 0, 0);
        grid.Add(new Label { Text = "Fila 0, columna 1", BackgroundColor = Colors.LightGreen }, 1, 0);
        grid.Add(new Label { Text = "Fila 1, columna 0", BackgroundColor = Colors.LightYellow }, 0, 1);
        grid.Add(new Label { Text = "Fila 1, columna 1", BackgroundColor = Colors.LightPink }, 1, 1);

        return grid;
    }

    private CollectionView CrearCollectionViewEjemplo()
    {
        CollectionView lista = new()
        {
            HeightRequest = 110,
            ItemsSource = new[] { "Elemento 1", "Elemento 2", "Elemento 3" },
            SelectionMode = SelectionMode.Single
        };
        lista.SelectionChanged += async (_, e) =>
        {
            if (e.CurrentSelection.FirstOrDefault() is string elemento)
            {
                await DisplayAlertAsync("CollectionView", $"Has seleccionado {elemento}.", "Aceptar");
                lista.SelectedItem = null;
            }
        };
        return lista;
    }

    private ListView CrearListViewEjemplo()
    {
        ListView lista = new()
        {
            HeightRequest = 110,
            ItemsSource = new[] { "Fila 1", "Fila 2", "Fila 3" },
            SelectionMode = ListViewSelectionMode.Single,
            RowHeight = 35
        };
        lista.ItemSelected += async (_, e) =>
        {
            if (e.SelectedItem is string elemento)
            {
                await DisplayAlertAsync("ListView", $"Has seleccionado {elemento}.", "Aceptar");
                lista.SelectedItem = null;
            }
        };
        return lista;
    }

    private void Buscador_TextChanged(object? sender, TextChangedEventArgs e)
    {
        ActualizarTemas(e.NewTextValue, filtroCategoria.SelectedItem?.ToString());
    }

    private void FiltroCategoria_SelectedIndexChanged(object? sender, EventArgs e)
    {
        ActualizarTemas(buscador.Text, filtroCategoria.SelectedItem?.ToString());
    }

    private void ActualizarTemas(string? texto, string? categoria)
    {
        string busqueda = texto?.Trim() ?? string.Empty;
        bool todasLasCategorias = string.IsNullOrWhiteSpace(categoria)
            || categoria == "Todas las categorías";

        IEnumerable<TemaControl> resultados = todosLosTemas.Where(tema =>
            (todasLasCategorias || tema.Categoria == categoria)
            && (string.IsNullOrWhiteSpace(busqueda)
                || tema.Nombre.Contains(busqueda, StringComparison.OrdinalIgnoreCase)
                || tema.QueEs.Contains(busqueda, StringComparison.OrdinalIgnoreCase)
                || tema.Propiedades.Contains(busqueda, StringComparison.OrdinalIgnoreCase)));

        TemasVisibles.Clear();
        foreach (TemaControl tema in resultados)
        {
            TemasVisibles.Add(tema);
        }
    }
}

public sealed class TemaControl
{
    public TemaControl(string nombre, string categoria, string queEs,
        string propiedades, string eventos, string ejemplo)
    {
        Nombre = nombre;
        Categoria = categoria;
        QueEs = queEs;
        Propiedades = propiedades;
        Eventos = eventos;
        Ejemplo = ejemplo;
    }

    public string Nombre { get; }
    public string Categoria { get; }
    public string QueEs { get; }
    public string Propiedades { get; }
    public string Eventos { get; }
    public string Ejemplo { get; }
    public View? EjemploVisual { get; set; }
}
