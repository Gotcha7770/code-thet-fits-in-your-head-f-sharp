open Falco
open Falco.Routing
open Microsoft.AspNetCore.Builder

let app = WebApplication.Create()

app.UseRouting()
    .UseFalco([ get "/" (Response.ofPlainText "Hello World!") ])
    .Run(Response.ofPlainText "Not found")