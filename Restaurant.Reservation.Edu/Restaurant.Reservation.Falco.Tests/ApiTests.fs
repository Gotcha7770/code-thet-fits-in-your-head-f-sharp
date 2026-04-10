module Tests

open System.Net
open Microsoft.AspNetCore.Mvc.Testing
open Restaurant.Reservation.Program
open Xunit
open Swensen.Unquote

type Tests(factory: WebApplicationFactory<Program>) =
    interface IClassFixture<WebApplicationFactory<Program>>

    [<Fact>]
    member this.``Home should return 200``() =
        task {
            let client = factory.CreateClient()

            let! response = client.GetAsync("/")

            let! body = response.Content.ReadAsStringAsync()
            test <@ response.StatusCode = HttpStatusCode.OK @>
            test <@ body = "Hello World!" @>
        }
        
    [<Fact>]
    member this.``Not defined path should return 404``() =
        task {
            let client = factory.CreateClient()

            let! response = client.GetAsync("/not-defined")

            test <@ response.StatusCode = HttpStatusCode.NotFound @>
        }
