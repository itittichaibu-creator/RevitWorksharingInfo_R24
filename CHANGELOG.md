# Changelog

All notable changes to this project will be documented in this file.

## [1.0.0] - 2026-06-17
### Added
- Initial project setup for `RevitWorksharingInfo_R24`.
- Added `App.cs` to create Ribbon Tab ("MTC Tools") and Panel ("Worksharing").
- Added `Command.cs` to launch the modeless UI.
- Added `WorksharingEventHandler.cs` to safely query `WorksharingUtils.GetWorksharingTooltipInfo` via `IExternalEventHandler`.
- Added `UI/WorksharingWindow.xaml` and `UI/WorksharingWindow.xaml.cs` for a real-time display of the element's Creator, Last Modified By, and Current Owner.
- Used `DispatcherTimer` (500ms) to poll selection changes effectively.
- Applied MTC Clean Gray with Pink/Rose Accents UI theme and copyright attributions.
