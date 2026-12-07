using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaUI.Ribbon;
using AvaloniaUI.Ribbon.Desktop;
using Dock.Avalonia.Controls;
using Kapok.View;
using Kapok.View.Avalonia.ValueConverter;
using ToDoAvaloniaApp.View;

namespace ToDoAvaloniaApp;

/// <summary>
/// Headless check of the main window as a user drives it: real clicks on the navigation entries and
/// real key presses. Throws on a wrong result, so the scenario exits non-zero.
/// </summary>
internal static class MainPageNavigationVerification
{
    public static void Run(Window window, MainPage mainPage)
    {
        var closed = false;
        window.Closed += (_, _) => closed = true;
        Pump();

        Click(window, "Open ToDo List");
        Expect(mainPage.DocumentPages.Count == 1, "menu click opens a document tab");
        var taskLists = mainPage.CurrentDocumentPage;

        Click(window, "Open ToDos");
        Expect(mainPage.DocumentPages.Count == 2, "second menu entry opens a second tab");
        var tasks = mainPage.CurrentDocumentPage;
        ExpectRibbonOf(window, mainPage, tasks!);

        ClickTab(window, taskLists!.Title!);
        Expect(mainPage.CurrentDocumentPage == taskLists, "clicking a tab selects its page");
        ExpectRibbonOf(window, mainPage, taskLists);

        ClickTab(window, tasks!.Title!);
        ExpectRibbonOf(window, mainPage, tasks);

        Click(window, "Open ToDo List");
        Expect(mainPage.DocumentPages.Count == 2 && mainPage.CurrentDocumentPage == taskLists,
            "clicking an open entry again selects its tab");
        ExpectRibbonOf(window, mainPage, taskLists);

        var list = (TaskLists)taskLists;
        ExpectStacked(window, list, list.EditEntryAction, list.DeleteEntryAction);
        var rowsBefore = list.DataSet!.Collection.Count;
        ClickText(Ribbon(window), window, Caption(Leaves(list).First(l => l.Action == list.CreateNewEntryAction).Item), "ribbon button");
        Expect(list.DataSet.Collection.Count == rowsBefore + 1, "ribbon button acts on the selected page");
        // Move focus off the ribbon: a key press there makes it open its key-tip popups, which the
        // headless platform cannot create.
        ClickTab(window, taskLists.Title!);

        Press(window, PhysicalKey.Escape, RawInputModifiers.None);
        Expect(!closed && mainPage.DocumentPages.Count == 2, "Escape leaves the main window open");

        Press(window, PhysicalKey.W, RawInputModifiers.Control);
        Expect(!closed && mainPage.DocumentPages.Count == 1, "Ctrl+W closes only the current tab");
        ExpectRibbonOf(window, mainPage, mainPage.CurrentDocumentPage!);

        Press(window, PhysicalKey.W, RawInputModifiers.Control);
        Expect(!closed && mainPage.DocumentPages.Count == 0, "Ctrl+W closes the last tab");
        Expect(Ribbon(window).Tabs.Count == 1, "ribbon drops the page's tabs when no page is open");

        Press(window, PhysicalKey.W, RawInputModifiers.Control);
        Expect(!closed, "Ctrl+W without a tab leaves the main window open");

        Expect(!window.GetVisualDescendants().OfType<Button>().Any(b => b.IsEffectivelyVisible && b.Content as string == "OK"),
            "main window has no OK button");

        Click(window, "Open ToDo List");
        Expect(mainPage.DocumentPages.Count == 1, "a closed entry can be opened again");
    }

    /// <summary>
    /// The ribbon must hold the host's own tab plus the selected page's tabs, and show that page's
    /// actions.
    /// </summary>
    private static void ExpectRibbonOf(Window window, MainPage mainPage, IPage page)
    {
        var interactivePage = (InteractivePage)page;
        var ribbon = Ribbon(window);
        var expectedTabs = 1 + interactivePage.Menu[UIMenu.BaseMenuName].MenuItems.Count;
        Expect(mainPage.CurrentDocumentPage == page && ribbon.Tabs.Count == expectedTabs,
            $"ribbon has {expectedTabs} tabs for '{page.Title}' (found {ribbon.Tabs.Count})");

        var shown = ribbon.GetVisualDescendants().OfType<TextBlock>()
            .Where(t => t.IsEffectivelyVisible).Select(t => t.Text).ToHashSet();
        var missing = Leaves(interactivePage).Where(l => l.Item.IsVisible)
            .Select(l => Caption(l.Item)).Where(c => !shown.Contains(c)).ToList();
        Expect(missing.Count == 0, $"ribbon shows the actions of '{page.Title}' (missing: [{string.Join(", ", missing)}])");
    }

    /// <summary>Secondary actions sit in one column, each with its small icon.</summary>
    private static void ExpectStacked(Window window, InteractivePage page, params object[] actions)
    {
        var buttons = actions
            .Select(action => Caption(Leaves(page).First(l => l.Action == action).Item))
            .Select(caption => Ribbon(window).GetVisualDescendants().OfType<RibbonButton>()
                .Single(b => b.IsEffectivelyVisible && b.Content as string == caption))
            .ToList();
        var positions = buttons.Select(b => b.TranslatePoint(default, window)!.Value).ToList();

        Expect(positions.Select(p => p.X).Distinct().Count() == 1 && positions.Select(p => p.Y).Distinct().Count() == buttons.Count,
            $"secondary actions are stacked ({string.Join(" / ", positions)})");
        Expect(buttons.All(b => b.GetVisualDescendants().OfType<Image>().Any(i => i.IsEffectivelyVisible && i.Bounds.Width > 0)),
            "secondary actions show their icon");
    }

    private static Ribbon Ribbon(Window window) => ((RibbonWindow)window).Ribbon!;

    /// <summary>The actions on the first ribbon tab of a page, which is the one selected.</summary>
    private static IEnumerable<(UIMenuItem Item, object? Action)> Leaves(InteractivePage page)
        => page.Menu[UIMenu.BaseMenuName].MenuItems[0].SubMenuItems
            .SelectMany(group => group.SubMenuItems)
            .Select(item => (item, item.GetType().GetProperty("Action")?.GetValue(item)));

    private static string Caption(UIMenuItem item)
        => (string)new CaptionConverter().Convert(item.Label, typeof(string), null, CultureInfo.CurrentUICulture)!;

    // Each click searches its own area only: captions repeat across the window (e.g. "Tasks" is
    // both a document tab and a ribbon button of the task lists page).
    private static void Click(Window window, string text)
        => ClickText(window.GetVisualDescendants().OfType<UserControl>().Single(c => c.GetType().Name == "NavigationBar"),
            window, text, "navigation entry");

    private static void ClickTab(Window window, string text)
        => ClickText(window.GetVisualDescendants().OfType<DocumentTabStrip>().Single(), window, text, "document tab");

    private static void ClickText(Visual area, Window window, string text, string kind)
    {
        var label = area.GetVisualDescendants().OfType<TextBlock>()
            .FirstOrDefault(t => t.Text == text && t.IsEffectivelyVisible);
        Expect(label != null, $"{kind} '{text}' is shown");

        var point = label!.TranslatePoint(new Point(label.Bounds.Width / 2, label.Bounds.Height / 2), window)!.Value;
        window.MouseDown(point, MouseButton.Left);
        window.MouseUp(point, MouseButton.Left);
        Pump();
    }

    private static void Press(Window window, PhysicalKey key, RawInputModifiers modifiers)
    {
        window.KeyPressQwerty(key, modifiers);
        window.KeyReleaseQwerty(key, modifiers);
        Pump();
    }

    private static void Pump()
    {
        for (var i = 0; i < 5; i++)
        {
            Dispatcher.UIThread.RunJobs();
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        }
    }

    private static void Expect(bool condition, string description)
    {
        Console.WriteLine($"KAPOK_MAIN_PAGE_NAVIGATION: {(condition ? "ok  " : "FAIL")} {description}");
        if (!condition)
            throw new InvalidOperationException($"Verification failed: {description}");
    }
}
