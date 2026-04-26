namespace Restaurant.Reservation

open System.Net
open Falco
open Restaurant.Reservation.Domain

module Response =

    let created (value: 'T) : HttpHandler =
        Response.withStatusCode (int HttpStatusCode.Created) >> Response.ofJson value

    let notFound: HttpHandler =
        Response.withStatusCode (int HttpStatusCode.NotFound) >> Response.ofEmpty

    let badRequest (error: Error) : HttpHandler =
        Response.withStatusCode (int HttpStatusCode.BadRequest) >> Response.ofJson error

    let error (error: Error) : HttpHandler =
        Response.withStatusCode error.Code >> Response.ofJson error