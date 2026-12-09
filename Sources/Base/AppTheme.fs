namespace Belin.UI

open System.Runtime.CompilerServices
open System.Text.Json.Serialization

/// Enumerates different themes an operating system or application can show.
type AppTheme =
  | [<JsonPropertyName "System">] System
  | [<JsonPropertyName "Light">] Light
  | [<JsonPropertyName "Dark">] Dark

/// Provides extension members for application themes.
[<AutoOpen>]
module AppThemeExtensions =
  type AppTheme with

    /// The icon corresponding to this theme.
    member this.Icon: string =
      match this with
      | System -> "contrast"
      | Light -> "light_mode"
      | Dark -> "dark_mode"

    /// The icon corresponding to this theme.
    member this.Text: string =
      match this with
      | System -> "Auto"
      | Light -> "Clair"
      | Dark -> "Sombre"

/// Provides extension members for application themes.
[<Extension>]
type AppThemeExtensions =

  /// Gets the icon corresponding to the specified theme.
  [<Extension>]
  static member Icon(this: AppTheme) = this.Icon

  /// Gets the icon corresponding to the specified theme.
  [<Extension>]
  static member Text(this: AppTheme) = this.Text
