# Changelog

## 0.2.0 (2026-12-07)

- :tada: *feat* `CustomDataGrid` — `ColumnsSource`-driven dynamic column generation, per-column
  filters, `DataSet.SelectedEntries` two-way selection sync, lookup/tree columns with drill-down,
  Excel-style clipboard paste and cell navigation, drag & drop row reordering, row colouring and
  row activation
- :tada: *feat* real multi-document docking — `DocumentPageCollectionWindow` hosts several
  document pages at once, with active-tab sync and close handling
- :tada: *feat* `PopupListPageWindow` and `DataPickerExtension`, the last pieces that existed
  only in Kapok.View.Wpf
- :tada: *feat* `IHierarchyDataSetView<TEntry>` hierarchy navigation
- :tada: *feat* `DataGridImageColumn` / `DataGridInfoImageColumn`
- :tada: *feat* `ListPageView`'s own toolbar — sort buttons and list-view menu
- :rocket: CI — a Linux headless verification job that actually runs every scenario of
  `ToDoAvaloniaApp`'s harness rather than only compiling it
- :rocket: real unit tests in `Kapok.View.Avalonia.UnitTest`
- :bug: *fix* `LookupComboBox` dropdown rendering no columns/rows
- :bug: *fix* `TestPage`; verified `DetailPages` -> tool dock wiring and `ReportParameterList`'s
  ComboBox/DatePicker editors
- :bug: *fix* guard the REPORT verification scenario's `ExecuteReport` call against a
  `Kapok.Report` race

## 0.1.0 (2026-08-16)

Initial version — the port up to and including its first full verification pass.

- :tada: *feat* core `AvaloniaViewDomain` and the plain (non-docked) window path
- :tada: *feat* Ribbon integration — `RibbonWindow`/`DesktopRibbon` driven by `IDataSetView`'s
  menu model, on `AvaloniaControls.Ribbon(.Desktop).Flowery` (the maintained Avalonia 12.x fork;
  the original `AvaloniaControls.Ribbon` compiles but throws `MissingMethodException` at runtime)
- :tada: *feat* `Kapok.View.Avalonia.Dock` — `DockPageWindow` and single-document hosting
- :tada: *feat* `LookupComboBox` / `CustomComboBox`
- :tada: *feat* `PopupThumbResizeBehavior` and `UIElementDropBehavior`, on
  `Xaml.Behaviors.Interactivity` (the Avalonia 12.x package ID; the older
  `Avalonia.Xaml.Interactivity` compiles but throws `TypeLoadException` when a behavior attaches)
- :tada: *feat* `Report/` windows
- :tada: *feat* `ResxManager` — the Avalonia equivalent of `Infralution.Localization.Wpf`
- :rocket: *change* `CustomDataGrid` builds on `Avalonia.Controls.DataGrid`, whose column
  sort/resize/reorder, multi-select `SelectedItems`, clipboard copy and cell/row edit lifecycle
  hooks replace the WPF implementations of the same
- :rocket: *change* consume `Kapok.Acl`/`Core`/`Report`/`View` 0.2.0 as published packages from
  the kapok-fwk feed instead of ProjectReferences into a sibling checkout, so a single-repo CI
  build works
- :rocket: *change* icon PNGs are duplicated into this module and re-exposed via `avares://`
  rather than WPF's `pack://` URIs
- :rocket: CI — build/test matrix on `ubuntu-latest`
