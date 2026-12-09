namespace Belin.UI

open System.Runtime.CompilerServices
open System.Text.Json.Serialization

/// Defines the position of an element.
type Position =
  | [<JsonPropertyName "TopStart">] TopStart
  | [<JsonPropertyName "TopCenter">] TopCenter
  | [<JsonPropertyName "TopEnd">] TopEnd
  | [<JsonPropertyName "MiddleStart">] MiddleStart
  | [<JsonPropertyName "MiddleCenter">] MiddleCenter
  | [<JsonPropertyName "MiddleEnd">] MiddleEnd
  | [<JsonPropertyName "BottomStart">] BottomStart
  | [<JsonPropertyName "BottomCenter">] BottomCenter
  | [<JsonPropertyName "BottomEnd">] BottomEnd

/// Provides extension members for element positions.
[<AutoOpen>]
module PositionExtensions =
  type Position with

    /// The CSS class of this position.
    member this.CssClass: string =
      match this with
      | TopStart -> "top-0 start-0"
      | TopCenter -> "top-0 start-50 translate-middle-x"
      | TopEnd -> "top-0 end-0"
      | MiddleStart -> "top-50 start-0 translate-middle-y"
      | MiddleCenter -> "top-50 start-50 translate-middle"
      | MiddleEnd -> "top-50 end-0 translate-middle-y"
      | BottomStart -> "bottom-0 start-0"
      | BottomCenter -> "bottom-0 start-50 translate-middle-x"
      | BottomEnd -> "bottom-0 end-0"

/// Provides extension members for element positions.
[<Extension>]
type PositionExtensions =

  /// Gets the CSS class of the specified position.
  [<Extension>]
  static member CssClass(this: Position) = this.CssClass
