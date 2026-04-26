namespace Restaurant.Reservation

open System.Threading.Tasks
open Falco
open Microsoft.AspNetCore.Http
open Restaurant.Reservation.Domain
open Restaurant.Reservation.Store


module Reservation =
            
    let tryReadJson<'T> (ctx: HttpContext) : Task<Result<'T, Error>> =
        task {
            try
                let x = Request.getJson<'T> ctx
                let! value = ctx.Request.ReadFromJsonAsync<'T>()
                return Ok value
            with ex ->
                return Error {
                  Code = 400
                  Message = ex.Message
                }
        }
        
    let create: HttpHandler = fun ctx ->
        task {
            let store = ctx.Plug<ReservationStore>()
            match! tryReadJson<Reservation> ctx with
                | Ok reservation ->
                    match! reservation |> store.Create |> Async.StartAsTask with
                    | Ok id -> return Response.created {| id = id |}
                    | Error e -> return Response.error e
                 | Error e -> return Response.badRequest e
        }
