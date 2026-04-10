namespace Restaurant.Reservation

open System.Net
open Microsoft.AspNetCore.Builder
open Falco
open Falco.Routing
open Microsoft.Extensions.DependencyInjection
open Restaurant.Reservation.Edu.Response

module Program =
    let builder = WebApplication.CreateBuilder()
    
    builder.Services
        .AddAntiforgery()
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