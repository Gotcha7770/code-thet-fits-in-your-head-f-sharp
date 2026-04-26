module Restaurant.Reservation.Store

open System
open Domain

type ReservationStore = {
    List: unit -> Async<Reservation list>
    Create: Reservation -> Async<Result<int, Error>>
    Read: Guid -> Async<Reservation option>
    Delete: Guid -> Async<Result<unit, Error>>
}