using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Kapok.View.Avalonia.ValueConverter;

namespace Kapok.View.Avalonia.Dock;

/// <summary>
/// Navigation bar of <see cref="DocumentPageCollectionWindow"/>, the counterpart of the left-hand
/// menu in WPF's MainPageWindow.xaml. WPF shows one Outlook-style tab per top-level menu item with a
/// tree below it; this shows the same hierarchy as one scrollable, always expanded list.
///
/// Built once from the menu's structure, like RibbonMenuBuilder; IsVisible stays live.
/// </summary>
internal sealed class NavigationBar : UserControl
{
    public NavigationBar()
    {
        Width = 230;
    }

    public void Show(UIMenu? menu)
    {
        IsVisible = menu?.MenuItems.Count > 0;
        if (!IsVisible)
        {
            Content = null;
            return;
        }

        var items = new StackPanel { Margin = new Thickness(4) };
        foreach (var item in menu!.MenuItems)
            items.Children.Add(Build(item, 0));

        Content = new ScrollViewer { Content = items };
    }

    private static Control Build(UIMenuItem item, int depth)
    {
        var panel = new StackPanel();
        panel.Bind(IsVisibleProperty, new Binding(nameof(UIMenuItem.IsVisible)) { Source = item });

        var header = BuildHeader(item);
        var indent = new Thickness(depth * 8, 0, 0, 0);

        if (item is UIMenuItemAction action)
        {
            panel.Children.Add(new Button
            {
                Content = header,
                Command = new ActionCommand(action),
                Background = Brushes.Transparent,
                HorizontalAlignment = HorizontalAlignment.Stretch,
                Margin = indent
            });
        }
        else
        {
            header.Margin = indent + new Thickness(0, 4);
            if (depth == 0)
            {
                foreach (var text in header.Children.OfType<TextBlock>())
                    text.FontWeight = FontWeight.Bold;
            }
            panel.Children.Add(header);
        }

        foreach (var child in item.SubMenuItems)
            panel.Children.Add(Build(child, depth + 1));

        return panel;
    }

    private static StackPanel BuildHeader(UIMenuItem item)
    {
        var header = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4 };

        if (item.Image != null &&
            new ImageNameToImageSourceConverter().Convert(item.Image, typeof(Bitmap), "Small", CultureInfo.CurrentUICulture) is Bitmap icon)
        {
            header.Children.Add(new Image { Source = icon, Width = 16, Height = 16 });
        }

        header.Children.Add(new TextBlock
        {
            Text = (string?)new CaptionConverter().Convert(item.Label, typeof(string), null, CultureInfo.CurrentUICulture),
            VerticalAlignment = VerticalAlignment.Center
        });

        return header;
    }
}
