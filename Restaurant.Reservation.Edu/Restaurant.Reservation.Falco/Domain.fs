module Restaurant.Reservation.Domain

open System

type Error = { Code: string; Message: string }

type Reservation =
    { Id: int
      CreatedAt: DateTime
      Email: string
      Name: string
      Quantity: int }
