namespace Belin.UI

open System
open System.Collections.Generic
open System.Text.Json.Serialization

/// Specifies the direction of a sorted property.
type SortDirection =
  | [<JsonPropertyName "Ascending">] Ascending
  | [<JsonPropertyName "Descending">] Descending

/// Holds the name of a property and the direction to sort by.
type SortedProperty = {

  /// The name of the property to sort.
  Property: string

  /// The sort direction.
  Direction: SortDirection
}

/// A collection of hints describing the sort order of properties.
type Sort([<ParamArray>] properties: SortedProperty array) =
  inherit ResizeArray<SortedProperty>(properties)

  /// Searches for an order hint that has the specified property name, and returns the first occurrence.
  static let findByProperty (property: string): SortedProperty -> bool =
    fun sortedProperty -> sortedProperty.Property = property

  /// Creates a new sort from the specified sequence of properties.
  new(properties: SortedProperty seq) =
    Sort(Array.ofSeq properties)

  /// Creates a new sort from the specified sequence of properties.
  new(properties: (string * SortDirection) seq) =
    Sort(properties |> Seq.map(fun (property, direction) -> { Property = property; Direction = direction }) |> Array.ofSeq)

  /// Creates a new sort from the specified sequence of property names.
  new(properties: string seq) =
    Sort(properties |> Seq.map(fun property -> { Property = property; Direction = Ascending }) |> Array.ofSeq)

  /// Gets the property with the specified name.
  member this.Item with get(property: string) =
    match this.Find(findByProperty property) with
    | Null -> raise (KeyNotFoundException property)
    | NonNull sortedProperty -> sortedProperty

  /// Adds a new property to the end of this sort.
  /// Returns the newly added property.
  member this.Add(property: string, ?direction: SortDirection): SortedProperty =
    let sortedProperty = { Property = property; Direction = defaultArg direction Ascending }
    this.Add sortedProperty
    sortedProperty

  /// Gets a value indicating whether a property in this sort has the specified name.
  member this.Contains(property: string): bool =
    this.Exists(findByProperty property)

  /// Gets the direction corresponding to the specified property.
  member this.GetDirection(property: string): SortDirection option =
    match this.Find(findByProperty property) with
    | Null -> None
    | NonNull sortedProperty -> Some sortedProperty.Direction

  /// Gets the icon corresponding to the specified property.
  member this.GetIcon(property: string): string =
    match this.GetDirection property with
    | None -> "swap_vert"
    | Some Ascending -> "arrow_upward"
    | Some Descending -> "arrow_downward"

  /// Returns the index of the property with the specified name.
  member this.IndexOf(property: string): int =
    this.FindIndex(findByProperty property)

  /// Creates a new sort from the specified string.
  static member Parse(value: string): Sort =
    value.Split(',', StringSplitOptions.RemoveEmptyEntries ||| StringSplitOptions.TrimEntries)
    |> Array.map (fun token ->
      let direction = if token.StartsWith '-' then Descending else Ascending
      let property = if direction = Descending then token[1..] else token
      { Property = property; Direction = direction })
    |> Sort

  /// Removes the property with the specified name from this sort.
  member this.RemoveAt(property: string) =
    try this.IndexOf property |> this.RemoveAt
    with :? ArgumentOutOfRangeException as ex -> raise (KeyNotFoundException(property, ex))

  /// Returns a string representation of this object.
  override this.ToString() =
    this
    |> Seq.map (fun sortedProperty -> $"""{if sortedProperty.Direction = Descending then "-" else ""}{sortedProperty.Property}""")
    |> String.concat ","
