namespace Belin.UI

open System.Text.Json.Serialization

/// Identifies the web storage area.
type StorageArea =
  | [<JsonPropertyName "Local">] Local
  | [<JsonPropertyName "Session">] Session
