namespace Belin.UI

open System.Runtime.CompilerServices
open System.Text.Json.Serialization

/// Defines the size of an element.
type Size =
  | [<JsonPropertyName "ExtraSmall">] ExtraSmall
  | [<JsonPropertyName "Small">] Small
  | [<JsonPropertyName "Medium">] Medium
  | [<JsonPropertyName "Large">] Large
  | [<JsonPropertyName "ExtraLarge">] ExtraLarge
  | [<JsonPropertyName "ExtraExtraLarge">] ExtraExtraLarge

/// Provides extension members for element sizes.
[<AutoOpen>]
module SizeExtensions =
  type Size with

    /// The CSS class of this size.
    member this.CssClass: string =
      match this with
      | ExtraSmall -> "xs"
      | Small -> "sm"
      | Medium -> "md"
      | Large -> "lg"
      | ExtraLarge -> "xl"
      | ExtraExtraLarge -> "xxl"

/// Provides extension members for element sizes.
[<Extension>]
type SizeExtensions =

  /// Gets the CSS class of the specified size.
  [<Extension>]
  static member CssClass(this: Size) = this.CssClass
