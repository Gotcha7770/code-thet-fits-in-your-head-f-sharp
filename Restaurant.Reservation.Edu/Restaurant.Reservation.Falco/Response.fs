namespace Restaurant.Reservation.Edu.Response

open System.Net
open System.Threading.Tasks
open Falco
open Microsoft.AspNetCore.Http

module Response =
        let ofCode (status: HttpStatusCode) =
            Response.withStatusCode (int status)
            >> Response.ofEmpty
        let notFound: HttpContext -> Task =
            ofCode HttpStatusCode.NotFound
