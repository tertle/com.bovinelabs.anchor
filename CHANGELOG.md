# Changelog

## [2.0.0-pre.9] - Unreleased

### Changed
* Unity 7000.0.0a23 or newer is required.
* Added Unity Profiler markers for Anchor's code reload initialization hooks.
* Updated BovineLabs dependencies to `2.0.0-pre.9`.

## [2.0.0-pre.8] - 2026-11-28

### Added
* `[ObservableProperty]` now implements partial view-model properties, including restricted setters, `init` accessors, and property initializers.
* Hover over Draw Calls or Instances in Render Stats to see the count for each profiler group.
* Singleton and transient service factory registrations, with generic and type-based overloads, plus generic singleton-instance registration helpers.

### Changed
* The MVVM and system-property generators build against Roslyn 5.6.0, the compiler API shipped with Unity 7000.0.0a22.
* Unity 7000.0.0a22 or newer is required.
* Updated BovineLabs dependencies to `2.0.0-pre.8`.
* Unity App UI 3.0.0-pre.4 or newer is required. Text styling, toolbar controls, and panel density use its current APIs while preserving saved UI scale values.
* Service collections become read-only when a provider is constructed; complete registrations before app initialization. This ports App UI's registration-locking fix to Anchor's container.

### Fixed
* System-property generation recognizes C# aliases of `[SystemProperty]`.

## [2.0.0-pre.7] - 2026-11-10

### Added
* `AnchorApp.UIVisible`, `UIVisibilityChanged`, and Burst-compatible `AnchorApp.Burst.SetUIVisible`/`ToggleUIVisible` hide or show the navigation host without detaching screens, so games can bind a hide UI hotkey.
* A Game UI toggle in the debug toolbar's UI group that follows `AnchorApp.UIVisible`.
* `ToolbarRow`, a debug toolbar row with a label beside a single control.

### Changed
* Unity 7000.0.0a16 or newer is required.
* Updated BovineLabs dependencies to `2.0.0-pre.7`.
* Breaking: renamed `AppUIToolbarViewModel` and `AppUIToolbarView` to `UIToolbarViewModel` and `UIToolbarView`; the view's USS class is now `bl-ui-tab`. The UI group lays out Game UI, Theme, and Scale as label and control rows.
* Breaking: the Quality and Wireframe debug toolbar groups are merged into a Rendering group with Quality and Wireframe rows (`RenderingToolbarViewModel`/`RenderingToolbarView`); `QualityToolbarViewModel`, `QualityToolbarView`, `WireframeToolbarViewModel`, and `WireframeToolbarView` are removed. The counter group is now Render Stats (`RenderStatsToolbarViewModel`/`RenderStatsToolbarView`, USS class `bl-render-stats-tab`).

### Fixed
* Releasing navigation views, application roots, and toolbar elements clears App UI pressable commands before releasing their resources, preventing later command changes from accessing released elements.

## [2.0.0-pre.6] - 2026-10-26

### Added
* Optional UI particle target flights with scatter, Snapshot/Follow destinations, joined emission from source elements, and aggregate arrival feedback; includes inspector preview controls and reward-flight Showcase examples.
* Native UI particle sprite sources with rectangular atlas rotation, aspect and pivot preservation, plus optional grid flipbooks with deterministic rows/start frames, lifetime or frame-rate timing, wrapping/clamping and pixel gutters.
* Conditional particle texture/flipbook authoring and two Showcase examples; ordinary particle and quad storage remain unchanged.
* A reusable UI Toolkit audio feedback component for existing buttons.
* A reusable UI Toolkit pulse component for existing visual elements.
* Composable event commands, grid templates, accordion items, safe-area padding, and timers in the core runtime assembly.
* Bindable integer and floating-point text controls that format attached readouts through UI Toolkit's native text buffer.

### Changed
* Unity 7000.0.0a11 or newer is required.
* Breaking: removed `AnchorButton`, `AnchorActionButton`, `AnchorGridView`, `AnchorAccordion`, `AnchorSafeArea`, and `BovineLabs.Anchor.Elements.Timer`. Use stock controls/containers with `AudioFeedback`, `EventCommand`, `GridItemTemplate`, `AccordionItems`, `SafeArea`, and `BovineLabs.Anchor.Components.Timer`; move attributes and binding targets to their component fields. See the README migration table.
* FPS toolbar readouts bind raw numeric values instead of allocating formatted strings.
* Discarded navigation screens, toolbar visuals, and application visual generations release UI Toolkit resources after their owned lifecycle cleanup and the current UI callback have finished.

### Fixed
* Grid item templates read their serialized UXML attributes when creating rows, preventing "Template Not Found" after component deserialization.
* Anchor enables UI Components authoring on Editor initialization and restores it when disabled; the setting does not gate component compilation or runtime APIs.
* Immediate navigation completion runs once, and button-driven navigation or toolbar removal no longer destroys native element resources while App UI is still processing activation.
* Debug toolbar camera resizing checks the camera renderer directly, allowing supported overlay camera stacks to resize without a global render-pipeline gate.

## [2.0.0-pre.5] - 2026-10-07

### Changed
* Unity 7000.0.0a7 or newer is required.
* Updated the Unity App UI dependency from `3.0.0-pre.1` to `2.2.4`.
* Upgraded Anchor Showcase UI importer metadata for Unity 7, preserving asset GUIDs.

### Fixed
* Anchor Showcase generation reimports UXML after the sample assembly loads so view-model types resolve on a fresh sample import.

## [2.0.0-pre.4] - 2026-10-07

### Added
* A compact Wireframe debug toolbar group using URP's Rendering Debugger modes, including Entities Graphics support.
* Bindable native UI particles with visibility policies, panel-space birth transforms, completion events, bounded panel capacity, emission scaling, and visual-generation cleanup.
* Particle effect inspector preview, authored sample effects, and lifecycle/performance fixtures.

### Changed
* Unity 6000.7.0b3 or newer is required.
* One Anchor Showcase import replaces the Basic UI and Native UI particles samples, with a generated scene and button bar for bindings, collections, particles, animations and Burst ECS examples.
* `AnchorLinearProgress` now loads its shader from `AnchorSettings.LinearProgressShader`; assign the package shader on existing settings assets that previously relied on Resources loading.
* Private instance fields now use underscore prefixes. Migrate external Anchor settings, navigation/audio assets and serialized view-model data directly to the new keys before importing this source; generated/public binding names are unchanged. No serialization aliases were added.
* Optional localization integration now targets the Localization Runtime module; App UI language contexts and the localization toolbar use module initialization, locales, and Smart Strings.

### Fixed
* The debug toolbar resizes the main camera without dereferencing a missing URP renderer when the active render pipeline is absent or invalid.

## [2.0.0-pre.3] - 2026-09-18

### Added
* Scoped App UI styling for Core's Bovine Works and The Curator themes in the Basic UI sample

### Changed
* The system property source generator now embeds CodeGenHelpers source instead of depending on a separate helper assembly
* Updated the BovineLabs Core dependency to `2.0.0-pre.3`
* Unity 6000.7.0b1 or newer is required

### Fixed
* Missing or null UXML templates now report a diagnostic and instantiate an empty element instead of throwing
* Linear progress shaders no longer write to uniforms, fixing DXC compilation

## [2.0.0-pre.2] - 2026-09-04

### Changed
* Updated the BovineLabs Core dependency to `2.0.0-pre.2`
* Unity App UI 3.0.0-pre.1 or newer is required
* `AnchorTouchSliderFloat` and `AnchorTouchSliderInt` now extend App UI's concrete touch sliders instead of maintaining copied implementations
* `AnchorLinearProgress` now extends App UI's `LinearProgress` and uses its renderer when directional or texture features are not active
* Managed navigation accepts either one `AnchorNavArgument` or an explicit argument array instead of `params`, avoiding implicit argument-array
  allocations at call sites

### Fixed
* Anchor touch sliders now inherit App UI's localized labels, blinking text cursor, runtime context menu, and current numeric parsing behavior while
  retaining Anchor's border-aware overflow correction, select-all editing, and binding notifications

## [2.0.0-pre.1] - 2026-08-22

### Added
* Rendering debug toolbar with triangles, vertices, draw calls, SetPass calls, and instances
* Basic UI sample with a ready-to-run scene and default UXML screen
* SIL Open Font License 1.1 attribution and license text for the bundled Inter font

### Changed
* Unity 6.7+ only
* BovineLabs Core 2.0.0-pre.1 or newer is required
* Unity App UI 2.2.1 or newer is required
* Universal Render Pipeline 17.7.0 or newer is required
* `UISystemTypes` navigation mappings now use Core `ComponentAsset` references; reassign existing 1.x component asset type selections after upgrading
* Anchor app setup now separates durable app initialization from replaceable visual generations through
  `OnVisualGenerationInitialized` and `OnVisualGenerationShuttingDown`
* Debug toolbar panels now register durable `IToolbarElement` models that create fresh visual elements instead of registering `View<T>` instances
* Anchor app services, navigation state, toolbar registrations, and persisted toolbar state now survive panel reloads while the visual tree is recreated
* Memory and rendering toolbar values now use compact GB and K/M/B formatting
* Rendering toolbar draw-call and instance totals now aggregate Unity 6.7's standard, SRP Batcher, BRG, and null-geometry counters

### Fixed
* Documentation for the supported panel customization and builder shutdown hooks
* Basic UI sample now opens its screen without importing a duplicate `AnchorSettings` singleton
* `UIArray<T>.CopyTo` now copies into compatible arrays and validates invalid destinations
* Navigation aliases that share a marker now keep that marker active when moving between mapped destinations
* Burst list binding now preserves the native element alignment when resizing `NativeList<T>` storage
* Service construction now falls back from cyclic constructors, detects alias cycles, and disposes resolved singletons safely in reverse order
* Visual reload restores the captured route without first entering the configured start destination
* Long toolbar tab names no longer throw or collide when exposed to fixed-string ECS state
* Debug toolbar recreation now restarts ECS registrations, restores modified camera rectangles, and retains the intended memory polling interval
* Bulk observable collection notifications, sequence comparer hashing, delayed class binding cancellation, and null navigation animations now follow their
  public contracts
* Reflection-discovered navigation actions, services, view models, and custom panels now document or carry the required managed-stripping preservation

### Removed
* `APP_UI_EDITOR_ONLY` is no longer supported
* `BL_DEBUG` no longer enables the debug toolbar; select an Instrumented, Checked, or Debug Managed Code Variant instead
* `AnchorSettings.ToolbarOnly` and toolbar-only app initialization have been removed
* The `AnchorApp.ShuttingDown` event and panel-construction override points have been removed; configure custom panels through
  `AnchorAppBuilder.PanelType`
* Visual elements can no longer be registered as services to ensure live reload support
* Package-distributed Codex skills and the `Plugins~/skills.json` catalog

## [1.5.0] - 2026-07-13

### Breaking
* Unity 6.3+ only
* AppUI is now optional instead of a required package dependency
* BovineLabs.Anchor runtime no longer depends on AppUI app, MVVM, or navigation types
* AppUI controls moved into BovineLabs.Anchor.Adapters
* AnchorAppBuilder no longer derives from the AppUI builder stack
* Navigation APIs now use AnchorNavArgument
* IInitializable renamed to ILoadable
* ILocalStorageService now only supports primitive preference values

### Added
* BovineLabs.Anchor.Adapters assembly for optional AppUI integrations
* Anchor-owned dependency injection with AnchorServiceCollection and AnchorServiceProvider
* Anchor-owned MVVM runtime and generators
* `ICommandAttribute.CanExecuteProperty` and MVVM dependency notifications for generated observable properties and relay command can-execute updates, including backing field declarations
* IAnchorPanel and AnchorPanel
* IAnchorNavHost for navigation host abstraction
* AnchorNavAnimation assets with built-in fade and scale fade animations
* `AnchorNavHost.Toggle` and `AnchorNavHost.Burst.Toggle` for action-resolved popup toggles
* OptionPager
* AnchorTouchSliderFloat and AnchorTouchSliderInt
* AnchorSafeArea with configurable safe-area edges
* AnchorScreenMetrics and ScreenMetricsChanged for runtime safe-area updates
* `AnchorLinearProgress` for horizontal or vertical App UI progress with optional fill textures and alpha masking
* Anchor UI audio feedback for `AnchorButton` and `AnchorActionButton` hover and activation cues through `IAudioService`, with opt-in named profiles and per-element cue overrides
* `GroupedMenuBuilder` and `GroupedMenuBuilderOptions` for building sorted, grouped menu trees
* PanelRenderer ViewModel editor toolbar
* Anchor No AppUI.tss
* Automated test coverage across app, binding, navigation, services, toolbar, and utilities
* Packaged Anchor workflow skills for app hosting, navigation, MVVM binding, adapter elements, and debug toolbar usage

### Changed
* Updated dependencies, including Core 1.6.4 as a mandatory dependency
* AnchorApp lifecycle standardized around AnchorApp.Current, Services, RootVisualElement, and ShuttingDown
* AnchorAppBuilder now restores navigation state without AppUI builder types and uses PanelRenderer on Unity 6.5+ or UIDocument on Unity 6.3 and 6.4
* Navigation stack reworked with ID based animations, popup base arguments, menu support, and improved saved state handling
* Anchor navigation assets now use Core `BovineLabs.Core.Asset` and no longer require Nerve
* AnchorNamedAction renamed to AnchorAction
* Popup toggles now dismiss the matched popup and any active popup descendants above it
* Toolbar hosting reworked around IAnchorToolbarHost so core systems stay AppUI independent
* Safe-area padding centralized in AnchorSafeAreaUtility, including toolbar safe-area handling
* Debug toolbar view models now use the simplified notification flow
* Theme entry points split between AppUI and non AppUI setups
* AnchorActionButton updated for App UI 2.2.0-pre.8
* Package metadata, workflow skills, README, setup guides, and API documentation updated for the current optional AppUI workflows
* Exposed ToolbarView ribbon visibility

### Fixed
* Navigation stack and animation edge cases
* Burst navigation trampolines now initialize through editor and runtime load hooks instead of the static constructor
* Toolbar only mode
* Toolbar canvas offset lifecycle
* Panel sizing when not stretched full
* First frame and toolbar panel sizing NaN issues
* PhysicsToolbarSystem compatibility with Quill
* Tests without AppUI installed
* URP support
* Root picking on the app host
* Unity 6.5+ PanelRenderer setup and reload callback compatibility
* Reflection-discovered Anchor app, debug toolbar, service, and view-model types are now preserved for managed stripping
* Anchor UI audio host objects are hidden in the editor and kept across scene loads during play mode
* Burst object notification delegates now declare the unmanaged calling convention required by Unity 6.6
* `GroupedMenuBuilder` is guarded behind `UNITY_APPUI` so the core runtime continues to compile without App UI installed
* `SystemObservableObject` pinning now works with serialized data and CoreCLR
* Errors when using ToolbarOnly

### Removed
* Hard package dependency on com.unity.dt.app-ui
* NavigationView
* AnchorDestinationTemplate
* Legacy DependencyInjection namespace
* ToolbarHostBridge
* JSON and byte storage helpers from ILocalStorageService
* Obsolete `IView` app interface

## [1.3.0] - 2025-10-03

### Breaking
* Now requires BovineLabs Core, no longer optional

### Added
* Support for APP_UI_EDITOR_ONLY
* Full custom AnchorNavHost replacing AppUI NavHost. Automates a lot of ViewModel workflow and adds support for popups, UI Toolkit Live Reloading, asset based transitions
* IAnchorNavigationScreen that works on ViewModel
* IUXMLService workflow for managing VisualTreeAsset
* AnchorAccordion - Accordion with itemTemplate uxml and itemsSource binding
* AnchorActionButton - ActionButton with clickable binding and commandWithEventInfo
* AnchorButton - Button with commandWithEventInfo
* AnchorGridView - GridView with itemTemplate uxml and selectIndex, selectedIndices, itemsSource, columnCount, makeItem, bindItem binding. makeItem and bindItem also have default implementations that auto bind to the itemsSource
* AnchorObservableCollection - ObservableCollection with Replace and AddRange methods to stop per element events
* A few built in converts for DisplayStyle and inverting bools

### Changed
* Updated to AppUI 2.0.0-pre.22

## [1.2.1] - 2025-06-07

### Fixed
* Source generators when using the same field on multiple view models
* URP

### Removed
* Logging package
* Support for non notify binding, doesn't work with observable pattern and should be avoided

### Changed
* Core dependency 1.4.3
* Moved generators into asmdef to limit scope
* UISystemTypes now uses ComponentAsset from Core
