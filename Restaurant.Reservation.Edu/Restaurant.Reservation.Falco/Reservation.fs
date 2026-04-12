namespace Restaurant.Reservation

open Domain

module Reservation =
    let create(reservation: Reservation) = async { return reservation }
