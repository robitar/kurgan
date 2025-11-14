module Kurgan.App.Core.Native

open Fable.Core.JS
open Fable.Core.JsInterop

open Kurgan.App.Core.String

module Number =
    let inline create x = emitJsExpr x "Number($0)"

module BigInt =
    let inline create x = emitJsExpr<int64> x "BigInt($0)"

module Json =
    let inline parse text = JSON.parse text

    let inline stringify x = JSON.stringify x

module JsParse =
    let jsArray o =
        if Constructors.Array.isArray o then
            Some (unbox<obj array> o)
        else
            None

    let jsObject o =
        let (|JsArray|_|) = jsArray
        match o with
        | JsArray _ -> None
        | null -> None
        | o -> Some o

    let jsEntries o =
        if jsTypeof o = "object" then 
            Constructors.Object.entries o 
            |> seq
        else Seq.empty

    let inline jsField<'t when 't : not struct> (name: string) (o: 't) =
        emitJsExpr<obj option> (o, name) "$0[$1]"

    let inline jsString o =
        if jsTypeof o = "string" then Some (unbox<string> o)
        else None

    let inline jsNumber o =
        if jsTypeof o = "number" then Some (unbox<float> o)
        else None

    let jsInt o =
        jsNumber o
        |> Option.map int

    let jsInt64 o =
        jsNumber o
        |> Option.map int64

    let jsBigInt64 o =
        try Some (BigInt.create o)
        with _ -> None

    let jsGuid o =
        match jsString o with
        | Some s when s.Length = 22 -> Guid.fromBase64 s
        | s -> Option.bind (|Guid|_|) s

    let jsDateTime o =
        jsString o
        |> Option.bind (|DateTime|_|)

    let inline ( @ ) o n = jsField n o

    let inline ( @?^ ) o n = jsField n o |> Option.bind jsInt
    
    let inline ( @?% ) o n = jsField n o |> Option.bind jsNumber

    let inline ( @?* ) o n = jsField n o |> Option.bind jsString

    let inline ( @?- ) o n = jsField n o |> Option.bind jsGuid

    let inline ( @?/ ) o n = jsField n o |> Option.bind jsDateTime
