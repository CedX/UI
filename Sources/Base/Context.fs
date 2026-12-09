namespace Belin.UI

open System.Runtime.CompilerServices
open System.Text.Json.Serialization

/// Defines contextual modifiers.
type Context =
  | [<JsonPropertyName "Danger">] Danger
  | [<JsonPropertyName "Warning">] Warning
  | [<JsonPropertyName "Info">] Info
  | [<JsonPropertyName "Success">] Success

/// Provides extension members for contextual modifiers.
[<AutoOpen>]
module ContextExtensions =
  type Context with

    /// The CSS class of this context.
    member this.CssClass: string =
      (string this).ToLowerInvariant()

    /// The icon corresponding to this context.
    member this.Icon: string =
      match this with
      | Danger -> "error"
      | Warning -> "warning"
      | Info -> "info"
      | Success -> "check_circle"

/// Provides extension members for contextual modifiers.
[<Extension>]
type ContextExtensions =

  /// Gets the CSS class of the specified context.
  [<Extension>]
  static member CssClass(this: Context) = this.CssClass

  /// Gets the icon corresponding to the specified context.
  [<Extension>]
  static member Icon(this: Context) = this.Icon
