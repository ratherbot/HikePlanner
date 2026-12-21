namespace HikePlanner.Handlers;

/// <summary>
/// Убирает «нативные» рамки/фоны у полей ввода, чтобы они выглядели
/// как поля из макета (рамку рисует MAUI Border).
/// </summary>
public static class BorderlessControls
{
    public static void Register()
    {
#if WINDOWS
        Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping("HikePlannerBorderless", (handler, view) =>
        {
            var textBox = handler.PlatformView;
            Apply(textBox);
            textBox.Loaded += (_, _) => Apply(textBox);
        });

        Microsoft.Maui.Handlers.EditorHandler.Mapper.AppendToMapping("HikePlannerBorderless", (handler, view) =>
        {
            var editor = handler.PlatformView;
            ApplyEditor(editor);
            editor.Loaded += (_, _) => ApplyEditor(editor);
        });

        Microsoft.Maui.Handlers.DatePickerHandler.Mapper.AppendToMapping("HikePlannerBorderless", (handler, view) =>
        {
            var picker = handler.PlatformView;
            ApplyPicker(picker);
            picker.Loaded += (_, _) => ApplyPicker(picker);
        });

        static void Apply(Microsoft.UI.Xaml.Controls.TextBox textBox)
        {
            textBox.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);
            textBox.BorderBrush = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
            textBox.Background = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
            textBox.Padding = new Microsoft.UI.Xaml.Thickness(0);
            textBox.UseSystemFocusVisuals = false;
            textBox.FocusVisualPrimaryThickness = new Microsoft.UI.Xaml.Thickness(0);
            textBox.FocusVisualSecondaryThickness = new Microsoft.UI.Xaml.Thickness(0);
            textBox.FocusVisualPrimaryBrush = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
            textBox.FocusVisualSecondaryBrush = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
        }

        static void ApplyEditor(Microsoft.UI.Xaml.Controls.TextBox editor)
        {
            editor.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);
            editor.BorderBrush = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
            editor.Background = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
            editor.Padding = new Microsoft.UI.Xaml.Thickness(0);
        }

        static void ApplyPicker(Microsoft.UI.Xaml.Controls.CalendarDatePicker picker)
        {
            picker.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);
            picker.BorderBrush = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
            picker.Background = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
            picker.Padding = new Microsoft.UI.Xaml.Thickness(0);
            picker.UseSystemFocusVisuals = false;
            picker.FocusVisualPrimaryBrush = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
            picker.FocusVisualSecondaryBrush = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
        }
#elif ANDROID
        Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping("HikePlannerBorderless", (handler, view) =>
        {
            handler.PlatformView.BackgroundTintList = Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
            handler.PlatformView.SetPadding(0, 0, 0, 0);
        });

        Microsoft.Maui.Handlers.EditorHandler.Mapper.AppendToMapping("HikePlannerBorderless", (handler, view) =>
        {
            handler.PlatformView.BackgroundTintList = Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
        });
#endif
    }
}

