namespace Restaurant.Reservation

open Falco
open Falco.Routing
open Microsoft.AspNetCore.Builder
open Microsoft.Extensions.DependencyInjection
open Restaurant.Reservation.SqlDataProviderStore
open Restaurant.Reservation.Store

module Program =

    let builder = WebApplication.CreateBuilder()

    builder.Services
        .AddAntiforgery()
        .AddScoped<ReservationStore>(fun sp -> SqlDataProviderReservationStore.create())
        |> ignore

    let app = builder.Build()

    let endpoints = [
        get "/" (Response.ofPlainText "Hello World!")
        post "/reservations" Reservation.create
    ]

    app.UseAntiforgery()
        .UseRouting()
        .UseFalco(endpoints)
        .Run(Response.notFound)

    type Program = class end