namespace Belin.UI

open Belin.Should
open Belin.UI
open Microsoft.VisualStudio.TestTools.UnitTesting
open System

/// A sample discriminated union.
type private TestUnion =
  | Start
  | Middle
  | End

/// Tests the features of the `FSharpUnion` class.
[<TestClass>]
type FSharpUnionTests() =

  [<TestMethod>]
  member _.GetCases() =
    let cases = FSharpUnion.GetCases<TestUnion>()
    cases.Length |> Should.be 3
    cases |> Seq.map _.Name |> Should.beSequence ["Start"; "Middle"; "End"]

  [<TestMethod>]
  member _.GetValues() =
    let cases = FSharpUnion.GetValues<TestUnion>()
    cases.Length |> Should.be 3
    cases |> Should.beSequence [Start; Middle; End]

  [<TestMethod>]
  member _.Parse() =
    FSharpUnion.Parse<TestUnion>("Middle", ignoreCase = false) |> Should.be Middle
    FSharpUnion.Parse<TestUnion>("mIDDLE", ignoreCase = true) |> Should.be Middle
    (fun () -> FSharpUnion.Parse<TestUnion>("mIDDLE", ignoreCase = false) |> ignore<TestUnion>) |> Should.throw<InvalidOperationException>

  [<TestMethod>]
  member _.TryParse() =
    let result, unionCase  = FSharpUnion.TryParse<TestUnion>("Middle", ignoreCase = false)
    Should.beTrue result
    unionCase |> Should.be Middle

    let result, unionCase  = FSharpUnion.TryParse<TestUnion>("mIDDLE", ignoreCase = true)
    Should.beTrue result
    unionCase |> Should.be Middle

    let result, unionCase  = FSharpUnion.TryParse<TestUnion>("mIDDLE", ignoreCase = false)
    Should.beFalse result
    Should.beNull unionCase
