namespace Restaurant.Reservation

open System
open System.Net
open Microsoft.AspNetCore.Builder
open Falco
open Falco.Routing
open Microsoft.Extensions.DependencyInjection
open Restaurant.Reservation.Domain
open Restaurant.Reservation.Store

module Program =
    let builder = WebApplication.CreateBuilder()
    
    builder.Services
        .AddAntiforgery()
        .AddScoped<IStore<Guid, Reservation>, ReservationStore>()
        |> ignore

    let app = builder.Build()

    let endpoints = [
        get "/" (Response.ofPlainText "Hello World!")
        post "/reservations" (Response.ofCode HttpStatusCode.Created)
    ]

    app.UseRouting()
        .UseFalco(endpoints)
        .Run(Response.notFound)

    type Program = class end