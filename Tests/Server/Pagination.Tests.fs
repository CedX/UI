namespace Belin.UI

open Belin.Should
open Microsoft.VisualStudio.TestTools.UnitTesting
open System.Web

/// Tests the features of the `Pagination` class.
[<TestClass>]
type PaginationTests() =

  [<TestMethod>]
  member _.CurrentPageIndex() =
    // It should always be greater than or equal to zero.
    Pagination(CurrentPageIndex = -1).CurrentPageIndex |> Should.be 0

  [<TestMethod>]
  member _.HasNextPage() =
    // It should return `false` if there is no next page.
    Pagination().HasNextPage |> Should.beFalse

    // It should return `true` if a next page exists.
    Pagination(CurrentPageIndex = 2, TotalItemCount = 123).HasNextPage |> Should.beTrue

  [<TestMethod>]
  member _.HasPreviousPage() =
    // It should return `false` if there is no previous page.
    Pagination().HasPreviousPage |> Should.beFalse

    // It should return `true` if a previous page exists.
    Pagination(CurrentPageIndex = 5).HasPreviousPage |> Should.beTrue

  [<TestMethod>]
  member _.ItemsPerPage() =
    // It should always be between 1 and 1000.
    Pagination(ItemsPerPage = -1).ItemsPerPage |> Should.be 1
    Pagination(ItemsPerPage = 9999).ItemsPerPage |> Should.be 1_000

  [<TestMethod>]
  member _.LastPageIndex() =
    // It should return the total count divided by the page size rounded up, minus one.
    Pagination(TotalItemCount = 0).LastPageIndex |> Should.be 0
    Pagination(ItemsPerPage = 1, TotalItemCount = 123).LastPageIndex |> Should.be 122
    Pagination(ItemsPerPage = 10, TotalItemCount = 25).LastPageIndex |> Should.be 2

  [<TestMethod>]
  member _.Offset() =
    // It should return the page size multiplied by the page index.
    Pagination().Offset |> Should.be 0
    Pagination(CurrentPageIndex = 4).Offset |> Should.be 100
    Pagination(CurrentPageIndex = 122, ItemsPerPage = 5).Offset |> Should.be 610

  [<TestMethod>]
  member _.TotalItemCount() =
    // It should always be greater than or equal to zero.
    Pagination(TotalItemCount = -1).TotalItemCount |> Should.be 0
    Pagination(TotalItemCount = 123).TotalItemCount |> Should.be 123

  [<TestMethod>]
  member _.OfQuery() =
    // It should create a new pagination from the specified query.
    let pagination = Pagination.ofQueryString 1_000 "Page=100&PerPage=50"
    pagination.CurrentPageIndex |> Should.be 99
    pagination.ItemsPerPage |> Should.be 50

    // It should allow setting a maximum allowed value for the `ItemsPerPage` property.
    let pagination = Pagination.ofQueryString 100 "PerPage=666"
    pagination.CurrentPageIndex |> Should.be 0
    pagination.ItemsPerPage |> Should.be 100
