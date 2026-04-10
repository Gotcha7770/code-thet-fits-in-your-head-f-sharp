module Restaurant.Reservation.Edu.Tests.ReservationTests

open System
open Restaurant.Reservation.Edu.Reservation
open Xunit
open Swensen.Unquote

[<Fact>]
let ``Should create Reservation`` () =

    let reservation =
        { Id = Guid.NewGuid()
          Date = DateTime(2023, 03, 10, 19, 00, 00)
          Email = "katinka@example.com"
          Name = "Katinka"
          Quantity = 2 }

    async {
        let! result = Reservation.create reservation
        test <@ reservation = result @>
    }
