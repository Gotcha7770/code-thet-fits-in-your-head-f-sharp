module Restaurant.Reservation.Domain

open System

type Error = { Code: int; Message: string }

type Reservation =
    { Id: int
      CreatedAt: DateTime
      Email: string
      Name: string
      Quantity: int }
