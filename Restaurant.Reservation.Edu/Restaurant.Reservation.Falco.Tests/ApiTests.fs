module Tests

open System.Net
open Microsoft.AspNetCore.Mvc.Testing
open Program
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
