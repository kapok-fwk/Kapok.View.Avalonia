# Changelog

## 0.2.0 (2026-12-07)

The first release carrying the complete port. 0.1.0 shipped only the scaffolding and the plain
(non-docked, non-Ribbon) window path, so everything below is new to consumers of the package.

- :tada: *feat* Ribbon integration — `RibbonWindow`/`DesktopRibbon` driven by `IDataSetView`'s
  menu model, on `AvaloniaControls.Ribbon(.Desktop).Flowery` (the maintained Avalonia 12.x fork;
  the original `AvaloniaControls.Ribbon` compiles but throws `MissingMethodException` at runtime)
- :tada: *feat* Dock integration — `Kapok.View.Avalonia.Dock` with real multi-document docking,
  `DockPageWindow`, `DocumentPageCollectionWindow`, and `DetailPages` wired into the tool dock
- :tada: *feat* `CustomDataGrid` — `ColumnsSource`-driven dynamic column generation, per-column
  filters, `DataSet.SelectedEntries` two-way selection sync, lookup/tree columns with drill-down,
  Excel-style clipboard paste and cell navigation, drag & drop row reordering, row colouring and
  row activation
- :tada: *feat* `DataGridImageColumn` / `DataGridInfoImageColumn`
- :tada: *feat* `IHierarchyDataSetView<TEntry>` hierarchy navigation
- :tada: *feat* `ListPageView`'s own toolbar — sort buttons and list-view menu
- :tada: *feat* `LookupComboBox` / `CustomComboBox`, `PopupListPageWindow` and
  `DataPickerExtension`
- :tada: *feat* `PopupThumbResizeBehavior` and `UIElementDropBehavior`, on
  `Xaml.Behaviors.Interactivity` (the Avalonia 12.x package ID; the older
  `Avalonia.Xaml.Interactivity` compiles but throws `TypeLoadException` when a behavior attaches)
- :tada: *feat* `Report/` windows, including `ReportParameterList`'s ComboBox/DatePicker editors
- :tada: *feat* `ResxManager` — the Avalonia equivalent of `Infralution.Localization.Wpf`
- :rocket: *change* consume `Kapok.Acl`/`Core`/`Report`/`View` 0.2.0 as published packages from the
  kapok-fwk feed instead of ProjectReferences into a sibling checkout, so a single-repo CI build
  works
- :rocket: *change* icon PNGs are duplicated into this module and re-exposed via `avares://`
  rather than WPF's `pack://` URIs
- :rocket: CI — build/test matrix on `ubuntu-latest`, plus a Linux headless verification job that
  actually runs every scenario of `ToDoAvaloniaApp`'s harness rather than only compiling it
- :bug: *fix* `LookupComboBox` dropdown rendering no columns/rows
- :bug: *fix* `PageControlStyling`
- :bug: *fix* guard the REPORT verification scenario's `ExecuteReport` call against a
  `Kapok.Report` race

## 0.1.0 (2026-08-16)

- initial version — scaffolding, core `AvaloniaViewDomain`, plain windows
