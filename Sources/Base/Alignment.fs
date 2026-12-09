namespace Belin.UI

open System.Text.Json.Serialization

/// Defines the alignment of a component.
type Alignment =
  | [<JsonPropertyName "Start">] Start
  | [<JsonPropertyName "Center">] Center
  | [<JsonPropertyName "End">] End
