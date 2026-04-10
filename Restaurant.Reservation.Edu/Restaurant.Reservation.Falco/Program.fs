namespace Restaurant.Reservation

module Program =
    open Microsoft.AspNetCore.Builder
    open Falco
    open Falco.Routing
    open Restaurant.Reservation.Edu.Response

    let app = WebApplication.Create()

    let endpoints = [ get "/" (Response.ofPlainText "Hello World!") ]

    app.UseRouting().UseFalco(endpoints).Run(Response.notFound)

    type Program = class end