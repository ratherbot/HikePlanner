namespace HikePlanner.Controls;

/// <summary>
/// Поле ввода из макетов: подпись, рамка, ошибка под полем и «глаз» для пароля.
/// </summary>
public partial class InputField : ContentView
{
    private static readonly Color BorderColor = Color.FromArgb("#DCE3DD");
    private static readonly Color FocusColor = Color.FromArgb("#2E7D4F");
    private static readonly Color ErrorColor = Color.FromArgb("#C94B3C");

    private bool _revealed;
    private bool _isFocused;

    public static readonly BindableProperty CaptionProperty = BindableProperty.Create(
        nameof(Caption), typeof(string), typeof(InputField), string.Empty,
        propertyChanged: (b, _, _) => ((InputField)b).OnPropertyChanged(nameof(HasCaption)));

    public static readonly BindableProperty TextProperty = BindableProperty.Create(
        nameof(Text), typeof(string), typeof(InputField), string.Empty, BindingMode.TwoWay);

    public static readonly BindableProperty PlaceholderProperty = BindableProperty.Create(
        nameof(Placeholder), typeof(string), typeof(InputField), string.Empty);

    public static readonly BindableProperty IsPasswordProperty = BindableProperty.Create(
        nameof(IsPassword), typeof(bool), typeof(InputField), false,
        propertyChanged: (b, _, _) => ((InputField)b).ApplyPasswordMode());

    public static readonly BindableProperty ErrorProperty = BindableProperty.Create(
        nameof(Error), typeof(string), typeof(InputField), string.Empty,
        propertyChanged: (b, _, _) =>
        {
            var field = (InputField)b;
            field.OnPropertyChanged(nameof(HasError));
            field.UpdateBorder();
        });

    public static readonly BindableProperty KeyboardTypeProperty = BindableProperty.Create(
        nameof(KeyboardType), typeof(Keyboard), typeof(InputField), Keyboard.Default,
        propertyChanged: (b, _, newValue) => ((InputField)b).Input.Keyboard = (Keyboard)newValue);

    public InputField()
    {
        InitializeComponent();
    }

    public string Caption
    {
        get => (string)GetValue(CaptionProperty);
        set => SetValue(CaptionProperty, value);
    }

    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public string Placeholder
    {
        get => (string)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }

    public bool IsPassword
    {
        get => (bool)GetValue(IsPasswordProperty);
        set => SetValue(IsPasswordProperty, value);
    }

    public string Error
    {
        get => (string)GetValue(ErrorProperty);
        set => SetValue(ErrorProperty, value);
    }

    public Keyboard KeyboardType
    {
        get => (Keyboard)GetValue(KeyboardTypeProperty);
        set => SetValue(KeyboardTypeProperty, value);
    }

    public bool HasCaption => !string.IsNullOrWhiteSpace(Caption);

    public bool HasError => !string.IsNullOrWhiteSpace(Error);

    private void ApplyPasswordMode()
    {
        Input.IsPassword = IsPassword && !_revealed;
        EyeDot.Fill = new SolidColorBrush(_revealed ? FocusColor : Color.FromArgb("#5C6B62"));
        EyeRing.Stroke = new SolidColorBrush(_revealed ? FocusColor : Color.FromArgb("#5C6B62"));
    }

    private void UpdateBorder()
    {
        var color = HasError ? ErrorColor : _isFocused ? FocusColor : BorderColor;
        FieldBorder.Stroke = new SolidColorBrush(color);
    }

    private void OnEntryFocused(object? sender, FocusEventArgs e)
    {
        _isFocused = true;
        UpdateBorder();
    }

    private void OnEntryUnfocused(object? sender, FocusEventArgs e)
    {
        _isFocused = false;
        UpdateBorder();
    }

    private void OnTogglePasswordTapped(object? sender, TappedEventArgs e)
    {
        _revealed = !_revealed;
        ApplyPasswordMode();
    }

    /// <summary>Сбрасывает режим «пароль показан» (например, после ошибки входа).</summary>
    public void ResetReveal()
    {
        _revealed = false;
        ApplyPasswordMode();
    }
}
