open Falco
open Falco.Routing
open Microsoft.AspNetCore.Builder

let app = WebApplication.Create()

let endpoints =
    [ get "/" (Response.ofPlainText "Hello World!")
      // ^-- associate GET / to plain text HttpHandler
      ]

app
    .UseRouting()
    .UseFalco(endpoints)
    .Run(Response.ofPlainText "Not found")

type Program = class end