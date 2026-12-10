namespace Belin.UI

open Belin.Should
open Microsoft.VisualStudio.TestTools.UnitTesting
open System.Collections.Generic

/// Tests the features of the `Sort` class.
[<TestClass>]
type SortTests() =

  [<TestMethod>]
  member _.Constructor() =
    // It should create an empty collection by default.
    let sort = Sort()
    Should.beEmpty sort

    // It should create a collection from a single sorted property.
    let sort = Sort { Property = "ID"; Direction = Descending }
    sort.Count |> Should.be 1

    let sortedProperty = Seq.head sort
    sortedProperty.Property |> Should.be "ID"
    sortedProperty.Direction |> Should.be Descending

    // It should create a collection from a list of sorted properties.
    let sort = Sort({ Property = "ID"; Direction = Descending }, { Property = "Name"; Direction = Ascending })
    sort.Count |> Should.be 2

    let sortedProperty = Seq.last sort
    sortedProperty.Property |> Should.be "Name"
    sortedProperty.Direction |> Should.be Ascending

    // It should create a collection from a sequence of order-like arguments.
    let sort = Sort ["FirstName", Ascending; "LastName", Descending]
    sort.Count |> Should.be 2
    sort |> Seq.map _.Property |> Should.beSequence ["FirstName"; "LastName"]
    sort |> Seq.map _.Direction |> Should.beSequence [Ascending; Descending]

    let sort = Sort [| "FirstName"; "LastName" |]
    sort.Count |> Should.be 2
    sort |> Seq.map _.Property |> Should.beSequence ["FirstName"; "LastName"]
    sort |> Seq.map _.Direction |> Should.beSequence [Ascending; Ascending]

  [<TestMethod>]
  member _.Indexer() =
    let sort = Sort ["ID", Descending; "Name", Ascending]

    // It should return the sorted property with the specified name.
    let sortedProperty = sort["ID"]
    sortedProperty.Property |> Should.be "ID"
    sortedProperty.Direction |> Should.be Descending
    sort[0] |> Should.be sortedProperty

    // It should throw an error if the specified property does not exist.
    Should.throw<KeyNotFoundException> (fun () -> sort["foo"] |> ignore<SortedProperty>)

  [<TestMethod>]
  member _.Add() =
    let sort = Sort()
    Should.beEmpty sort

    let sortedProperty = sort.Add("Name1", Descending)
    sort.Count |> Should.be 1
    sortedProperty.Property |> Should.be "Name1"
    sortedProperty.Direction |> Should.be Descending

    let sortedProperty = sort.Add "Name2"
    sort.Count |> Should.be 2
    sortedProperty.Property |> Should.be "Name2"
    sortedProperty.Direction |> Should.be Ascending

  [<TestMethod>]
  member _.Contains() =
    let sort = Sort { Property = "Key"; Direction = Ascending }
    sort.Contains "Key" |> Should.beTrue
    sort.Contains "KEY" |> Should.beFalse
    sort.Contains "foo" |> Should.beFalse

  [<TestMethod>]
  member _.GetDirection() =
    let sort = Sort ["ID", Descending; "Name", Ascending]
    sort.GetDirection "ID" |> Should.be (Some Descending)
    sort.GetDirection "Name" |> Should.be (Some Ascending)
    sort.GetDirection "foo" |> Should.be None

  [<TestMethod>]
  member _.GetIcon() =
    let sort = Sort ["ID", Descending; "Name", Ascending]
    sort.GetIcon "ID" |> Should.be "arrow_downward"
    sort.GetIcon "Name" |> Should.be "arrow_upward"
    sort.GetIcon "foo" |> Should.be "swap_vert"

  [<TestMethod>]
  member _.IndexOf() =
    let sort = Sort ["ID", Descending; "Name", Ascending]
    sort.IndexOf "ID" |> Should.be 0
    sort.IndexOf "Name" |> Should.be 1
    sort.IndexOf "foo" |> Should.be -1

  [<TestMethod>]
  member _.Parse() =
    Sort.Parse "" |> Should.beEmpty
    Sort.Parse "foo, -bar" |> Should.beSequence (Sort ["foo", Ascending; "bar", Descending])

  [<TestMethod>]
  member _.RemoveAt() =
    // It should remove the property with the specified name.
    let sort = Sort ["ID", Descending; "Name", Ascending]
    sort.Count |> Should.be 2
    sort.RemoveAt "Name"
    sort.Count |> Should.be 1
    sort.RemoveAt "ID"
    Should.beEmpty sort

    // It should throw an error if the specified property does not exist.
    let sort = Sort ["ID", Descending; "Name", Ascending]
    Should.throw<KeyNotFoundException> (fun () -> sort.RemoveAt "foo")

  [<TestMethod>]
  member _.TestToString() =
    Sort() |> string |> Should.beEmpty
    Sort [("foo", Ascending)]|> string |> Should.be "foo"
    Sort.Parse "foo, -bar" |> string |> Should.be "foo,-bar"
