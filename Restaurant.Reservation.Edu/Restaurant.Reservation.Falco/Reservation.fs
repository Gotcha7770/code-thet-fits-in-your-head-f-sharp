namespace Restaurant.Reservation.Edu.Reservation

open System

type Reservation =
    { Id: Guid
      Date: DateTime
      Email: string
      Name: string
      Quantity: int }

module Reservation =
    let create(reservation: Reservation) = async { return reservation }
