namespace Belin.UI

open System
open System.Collections.Generic
open System.Text.Json.Serialization

/// Specifies the direction of a sorted property.
type SortDirection =
  | [<JsonPropertyName "Ascending">] Ascending
  | [<JsonPropertyName "Descending">] Descending

