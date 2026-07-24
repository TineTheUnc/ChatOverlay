# Projects and dependencies analysis

This document provides a comprehensive overview of the projects and their dependencies in the context of upgrading to .NETCoreApp,Version=v10.0.

## Table of Contents

- [Executive Summary](#executive-Summary)
  - [Highlevel Metrics](#highlevel-metrics)
  - [Projects Compatibility](#projects-compatibility)
  - [Package Compatibility](#package-compatibility)
  - [API Compatibility](#api-compatibility)
  - [Binding Redirect Configuration](#binding-redirect-configuration)
- [Aggregate NuGet packages details](#aggregate-nuget-packages-details)
- [Top API Migration Challenges](#top-api-migration-challenges)
  - [Technologies and Features](#technologies-and-features)
  - [Most Frequent API Issues](#most-frequent-api-issues)
- [Projects Relationship Graph](#projects-relationship-graph)
- [Project Details](#project-details)

  - [ChatOverlay.csproj](#chatoverlaycsproj)


## Executive Summary

### Highlevel Metrics

| Metric | Count | Status |
| :--- | :---: | :--- |
| Total Projects | 1 | All require upgrade |
| Total NuGet Packages | 2 | All compatible |
| Total Code Files | 5 |  |
| Total Code Files with Incidents | 4 |  |
| Total Lines of Code | 839 |  |
| Total Number of Issues | 419 |  |
| Estimated LOC to modify | 418+ | at least 49.8% of codebase |

### Projects Compatibility

| Project | Target Framework | Difficulty | Package Issues | API Issues | Binding Issues | Est. LOC Impact | Description |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: | :--- |
| [ChatOverlay.csproj](#chatoverlaycsproj) | net9.0-windows10.0.26100.0 | 🟡 Medium | 0 | 418 | 0 | 418+ | Wpf, Sdk Style = True |

### Package Compatibility

| Status | Count | Percentage |
| :--- | :---: | :---: |
| ✅ Compatible | 2 | 100.0% |
| ⚠️ Incompatible | 0 | 0.0% |
| 🔄 Upgrade Recommended | 0 | 0.0% |
| ***Total NuGet Packages*** | ***2*** | ***100%*** |

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 414 | High - Require code changes |
| 🟡 Source Incompatible | 4 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 837 |  |
| ***Total APIs Analyzed*** | ***1255*** |  |

## Aggregate NuGet packages details

| Package | Current Version | Suggested Version | Projects | Description |
| :--- | :---: | :---: | :--- | :--- |
| Google.Apis.YouTube.v3 | 1.75.0.4207 |  | [ChatOverlay.csproj](#chatoverlaycsproj) | ✅Compatible |
| Velopack | 1.2.0 |  | [ChatOverlay.csproj](#chatoverlaycsproj) | ✅Compatible |

## Top API Migration Challenges

### Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |
| WPF (Windows Presentation Foundation) | 258 | 61.7% | WPF APIs for building Windows desktop applications with XAML-based UI that are available in .NET on Windows. WPF provides rich desktop UI capabilities with data binding and styling. Enable Windows Desktop support: Option 1 (Recommended): Target net9.0-windows; Option 2: Add <UseWindowsDesktop>true</UseWindowsDesktop>. |
| Windows Forms | 8 | 1.9% | Windows Forms APIs for building Windows desktop applications with traditional Forms-based UI that are available in .NET on Windows. Enable Windows Desktop support: Option 1 (Recommended): Target net9.0-windows; Option 2: Add <UseWindowsDesktop>true</UseWindowsDesktop>; Option 3 (Legacy): Use Microsoft.NET.Sdk.WindowsDesktop SDK. |

### Most Frequent API Issues

| API | Count | Percentage | Category |
| :--- | :---: | :---: | :--- |
| T:System.Windows.Media.Color | 31 | 7.4% | Binary Incompatible |
| T:System.Windows.Media.Colors | 23 | 5.5% | Binary Incompatible |
| T:System.Windows.Threading.DispatcherTimer | 19 | 4.5% | Binary Incompatible |
| T:System.Windows.Visibility | 19 | 4.5% | Binary Incompatible |
| T:System.Windows.Media.Brush | 12 | 2.9% | Binary Incompatible |
| T:System.Windows.Media.ImageSource | 11 | 2.6% | Binary Incompatible |
| T:System.Windows.Media.SolidColorBrush | 11 | 2.6% | Binary Incompatible |
| T:System.Windows.Thickness | 8 | 1.9% | Binary Incompatible |
| T:System.Windows.Media.Brushes | 8 | 1.9% | Binary Incompatible |
| T:System.Windows.RoutedEventHandler | 8 | 1.9% | Binary Incompatible |
| T:System.Windows.MessageBox | 7 | 1.7% | Binary Incompatible |
| T:System.Windows.MessageBoxResult | 7 | 1.7% | Binary Incompatible |
| M:System.Windows.MessageBox.Show(System.String) | 7 | 1.7% | Binary Incompatible |
| T:System.Windows.Application | 7 | 1.7% | Binary Incompatible |
| P:System.Windows.Media.Colors.Red | 7 | 1.7% | Binary Incompatible |
| T:System.Windows.BaselineAlignment | 6 | 1.4% | Binary Incompatible |
| T:System.Windows.VerticalAlignment | 6 | 1.4% | Binary Incompatible |
| T:System.Windows.Threading.Dispatcher | 6 | 1.4% | Binary Incompatible |
| P:System.Windows.Threading.DispatcherObject.Dispatcher | 6 | 1.4% | Binary Incompatible |
| F:System.Windows.Visibility.Visible | 6 | 1.4% | Binary Incompatible |
| T:System.Windows.RoutedEventArgs | 6 | 1.4% | Binary Incompatible |
| T:System.Windows.Media.Imaging.BitmapCacheOption | 6 | 1.4% | Binary Incompatible |
| T:System.Windows.Forms.Screen | 4 | 1.0% | Binary Incompatible |
| T:System.Windows.Documents.InlineCollection | 4 | 1.0% | Binary Incompatible |
| P:System.Windows.Controls.TextBlock.Inlines | 4 | 1.0% | Binary Incompatible |
| T:System.Windows.Threading.DispatcherPriority | 4 | 1.0% | Binary Incompatible |
| E:System.Windows.FrameworkElement.Loaded | 4 | 1.0% | Binary Incompatible |
| E:System.Windows.Threading.DispatcherTimer.Tick | 4 | 1.0% | Binary Incompatible |
| P:System.Windows.Threading.DispatcherTimer.Interval | 4 | 1.0% | Binary Incompatible |
| M:System.Windows.Threading.DispatcherTimer.#ctor | 4 | 1.0% | Binary Incompatible |
| M:System.Windows.Window.#ctor | 4 | 1.0% | Binary Incompatible |
| M:System.TimeSpan.FromMinutes(System.Int64) | 4 | 1.0% | Source Incompatible |
| P:System.Windows.FrameworkElement.Margin | 3 | 0.7% | Binary Incompatible |
| P:System.Windows.Application.Current | 3 | 0.7% | Binary Incompatible |
| M:System.Windows.Threading.DispatcherTimer.Start | 3 | 0.7% | Binary Incompatible |
| P:System.Windows.UIElement.Visibility | 3 | 0.7% | Binary Incompatible |
| P:System.Windows.Media.Brushes.White | 3 | 0.7% | Binary Incompatible |
| T:System.Windows.TextWrapping | 3 | 0.7% | Binary Incompatible |
| M:System.Windows.Media.SolidColorBrush.#ctor(System.Windows.Media.Color) | 3 | 0.7% | Binary Incompatible |
| P:System.Windows.Forms.Screen.WorkingArea | 2 | 0.5% | Binary Incompatible |
| P:System.Windows.Forms.Screen.PrimaryScreen | 2 | 0.5% | Binary Incompatible |
| F:System.Windows.BaselineAlignment.Center | 2 | 0.5% | Binary Incompatible |
| P:System.Windows.Documents.Inline.BaselineAlignment | 2 | 0.5% | Binary Incompatible |
| T:System.Windows.Documents.InlineUIContainer | 2 | 0.5% | Binary Incompatible |
| M:System.Windows.Documents.InlineUIContainer.#ctor(System.Windows.UIElement) | 2 | 0.5% | Binary Incompatible |
| F:System.Windows.VerticalAlignment.Center | 2 | 0.5% | Binary Incompatible |
| P:System.Windows.FrameworkElement.VerticalAlignment | 2 | 0.5% | Binary Incompatible |
| M:System.Windows.Thickness.#ctor(System.Double,System.Double,System.Double,System.Double) | 2 | 0.5% | Binary Incompatible |
| P:System.Windows.FrameworkElement.Height | 2 | 0.5% | Binary Incompatible |
| P:System.Windows.FrameworkElement.Width | 2 | 0.5% | Binary Incompatible |

## Projects Relationship Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart LR
    P1["<b>📦&nbsp;ChatOverlay.csproj</b><br/><small>net9.0-windows10.0.26100.0</small>"]
    click P1 "#chatoverlaycsproj"

```

## Project Details

<a id="chatoverlaycsproj"></a>
### ChatOverlay.csproj

#### Project Info

- **Current Target Framework:** net9.0-windows10.0.26100.0
- **Proposed Target Framework:** net10.0-windows
- **SDK-style**: True
- **Project Kind:** Wpf
- **Dependencies**: 0
- **Dependants**: 0
- **Number of Files**: 7
- **Number of Files with Incidents**: 4
- **Lines of Code**: 839
- **Estimated LOC to modify**: 418+ (at least 49.8% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["ChatOverlay.csproj"]
        MAIN["<b>📦&nbsp;ChatOverlay.csproj</b><br/><small>net9.0-windows10.0.26100.0</small>"]
        click MAIN "#chatoverlaycsproj"
    end

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 414 | High - Require code changes |
| 🟡 Source Incompatible | 4 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 837 |  |
| ***Total APIs Analyzed*** | ***1255*** |  |

#### Project Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |
| Windows Forms | 8 | 1.9% | Windows Forms APIs for building Windows desktop applications with traditional Forms-based UI that are available in .NET on Windows. Enable Windows Desktop support: Option 1 (Recommended): Target net9.0-windows; Option 2: Add <UseWindowsDesktop>true</UseWindowsDesktop>; Option 3 (Legacy): Use Microsoft.NET.Sdk.WindowsDesktop SDK. |
| WPF (Windows Presentation Foundation) | 258 | 61.7% | WPF APIs for building Windows desktop applications with XAML-based UI that are available in .NET on Windows. WPF provides rich desktop UI capabilities with data binding and styling. Enable Windows Desktop support: Option 1 (Recommended): Target net9.0-windows; Option 2: Add <UseWindowsDesktop>true</UseWindowsDesktop>. |

