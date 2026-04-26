module Restaurant.Reservation.SqlDataProviderStore

open FSharp.Data.Sql
open Domain
open Restaurant.Reservation.Store

[<Literal>]
let connectionString = 
    "Host=localhost;Database=reservations;Username=postgres;Password=postgres"
    
[<Literal>]
let resolutionPath = __SOURCE_DIRECTORY__

type sql = 
    SqlDataProvider<
        DatabaseVendor = Common.DatabaseProviderTypes.POSTGRESQL,
        ConnectionString = connectionString,
        ResolutionPath = resolutionPath,
        IndividualsAmount = 1000,
        UseOptionTypes = Common.NullableColumnType.OPTION
    >

let ctx = sql.GetDataContext()

type DbReservation = sql.dataContext.``public.reservationsEntity``

let mapReservation (source: DbReservation) =
    {
        Id = source.Id
        CreatedAt = source.At
        Email = source.Email
        Name = source.Name
        Quantity = source.Quantity
    }

module SqlDataProviderReservationStore =
    let create () : ReservationStore =
        { List = fun () -> async { return [] }
          Create = fun x -> async {
              try
                let row = ctx.Public.Reservations.Create()
                row.At <- x.CreatedAt
                row.Email <- x.Email
                row.Name <- x.Name
                row.Quantity <- x.Quantity
                let! res = ctx.SubmitUpdatesAsync() |> Async.AwaitTask
                  
                return Ok row.Id
              with ex ->
                return Error {
                    Code = 500
                    Message = ex.Message
                }
          }
          Read = fun _ -> async { return None }
          Delete = fun _ -> async { return Ok () } }
        
// type ReservationStore =
//     interface IStore<Guid, Reservation> with
//         member this.List() =
//             query {
//                 for reservation in ctx.Public.Reservations do
//                     select reservation
//             }
//             |> Seq.map mapReservation
//             |> Seq.toList
//
//         member this.Create(var0) = failwith "todo"
//         member this.Read(var0) = failwith "todo"
//         member this.Delete(var0) = failwith "todo"