#r "nuget: FSharp.Data, 6.3.0"
#r "nuget: FsHttp, 11.1.1"
#r "nuget: Thoth.Json.Net, 12.0.0"

open System
open System.Globalization
open FSharp.Data
open FsHttp
open Thoth.Json.Net

type CanivaEvent = {
    Id : int
    Name : string
    Og : string
    DateStart : DateTime
    DateEnd : DateTime
    Link : string
}
module CanivaEvent =
    let decoder : Decoder<CanivaEvent> =
        Decode.object (fun get ->
            {
                Id = get.Required.Field "iId" Decode.int
                Name = get.Required.Field "name" Decode.string
                Og = get.Required.Field "og" Decode.string
                DateStart = 
                    get.Required.Field "dateStart" Decode.string
                    |> DateTime.Parse
                DateEnd = 
                    get.Required.Field "dateEnd" Decode.string
                    |> DateTime.Parse
                Link = get.Required.Field "link" Decode.string
            }
        )

type CanivaEvents = {CanivaEvents : CanivaEvent list}
module CanivaEvents =
    let decoder : Decoder<CanivaEvents> =
        Decode.object (fun get ->
            let events = get.Required.Field "events" (Decode.list CanivaEvent.decoder)
            { CanivaEvents = events }
        )

type CanivaArchive = {CanivaEvents : CanivaEvent list}
module CanivaArchive =
    let decoder : Decoder<CanivaArchive> =
        Decode.object (fun get ->
            let events = get.Required.Field "events" (Decode.list CanivaEvent.decoder)
            { CanivaEvents = events }
        )

type CanivaUnreleased = {CanivaEvents : CanivaEvent list}
module CanivaUnreleased =
    let decoder : Decoder<CanivaUnreleased> =
        Decode.object (fun get ->
            let events = get.Required.Field "events" (Decode.list CanivaEvent.decoder)
            { CanivaEvents = events }
        )

type CanivaResponse = {
    CanivaEvents : CanivaEvents
    CanivaArchive : CanivaArchive
    CanivaUnreleased : CanivaUnreleased
}
module CanivaResponse =
    let decoder : Decoder<CanivaResponse> =
        Decode.object (fun get ->
            {
                CanivaEvents = get.Required.Field "events" CanivaEvents.decoder
                CanivaArchive = get.Required.Field "archive" CanivaArchive.decoder
                CanivaUnreleased = get.Required.Field "unreleased" CanivaUnreleased.decoder
            }
        )

let queryData = [
    "name", "ÖRV"
    "start", "15.12.2025"
    "clubs[]", "141"
    "eventsPage", "0"
    "eventsScope","50"
    "eventsSorting","dateStart.asc"
    "archivePage", "0"
    "archiveScope","50"
    "archiveSorting","dateStart.asc"
    "unreleasedPage", "0"
    "unreleasedScope","50"
    "unreleasedSorting","dateStart.asc"
]

let canivaEndpoint = "https://www.caniva.com/api/event"

let canivaEvents endPoint decoder (data:(string*string) List)  =
    let httpResponse =
        http {
            GET endPoint
            header "X-Requested-With" "XMLHttpRequest"
            query data
        }
        |> Request.send
    match httpResponse.statusCode with 
    | Net.HttpStatusCode.OK -> httpResponse|> Response.toText|> Decode.fromString decoder
    | _ -> Error (httpResponse.statusCode.ToString())

let getCanivaEvents =
    canivaEvents canivaEndpoint CanivaResponse.decoder queryData

printfn "%A" getCanivaEvents