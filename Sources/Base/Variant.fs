namespace Belin.UI

open System.Runtime.CompilerServices
open System.Text.Json.Serialization

/// Defines tone variants.
type Variant =
  | [<JsonPropertyName "Danger">] Danger
  | [<JsonPropertyName "Warning">] Warning
  | [<JsonPropertyName "Info">] Info
  | [<JsonPropertyName "Success">] Success
  | [<JsonPropertyName "Primary">] Primary
  | [<JsonPropertyName "Secondary">] Secondary
  | [<JsonPropertyName "Light">] Light
  | [<JsonPropertyName "Dark">] Dark

/// Provides extension members for tone variants.
[<AutoOpen>]
module VariantExtensions =
  type Variant with

    /// The CSS class of this variant.
    member this.CssClass: string =
      (string this).ToLowerInvariant()

/// Provides extension members for tone variants.
[<Extension>]
type VariantExtensions =

  /// Gets the CSS class of the specified variant.
  [<Extension>]
  static member CssClass(this: Variant) = this.CssClass
