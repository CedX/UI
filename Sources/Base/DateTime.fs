namespace Belin.UI

open System
open System.Globalization
open System.Runtime.CompilerServices

/// Provides extension members for dates and times.
[<AutoOpen>]
module DateTimeExtensions =
  type DateTime with

    /// The quarter corresponding to this date.
    member this.Quarter: int = (this.Month - 1) / 3 + 1

    /// The ISO week number corresponding to this date.
    member this.WeekOfYear: int = ISOWeek.GetWeekOfYear this

/// Provides extension members for dates and times.
[<Extension>]
type DateTimeExtensions =

  /// Gets the quarter corresponding to the specified date.
  [<Extension>]
  static member Quarter(this: DateTime) = this.Quarter

  /// Gets the ISO week number corresponding to the specified date.
  [<Extension>]
  static member WeekOfYear(this: DateTime) = this.WeekOfYear
