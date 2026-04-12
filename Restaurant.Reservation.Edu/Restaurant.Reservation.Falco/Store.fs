module Restaurant.Reservation.Store

open System
open Domain
open FSharp.Data.Sql

type IStore<'id, 'entity> =
    abstract member List : unit   -> 'entity list
    abstract member Create : 'entity -> Result<unit, Error>
    abstract member Read : 'id -> 'entity option
    abstract member Delete : 'id -> Result<unit, Error>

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

type ReservationStore =
    interface IStore<Guid, Reservation> with
        member this.List() =
            query {
                for reservation in ctx.Public.Reservations do
                    select reservation
            }
            |> Seq.map mapReservation
            |> Seq.toList

        member this.Create(var0) = failwith "todo"
        member this.Read(var0) = failwith "todo"
        member this.Delete(var0) = failwith "todo"