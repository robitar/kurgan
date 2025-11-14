module Kurgan.App.Core.Guid

open System
open System.Numerics
open System.Globalization

let private parse (value: Guid) =
    let s = value.ToString "N"
    BigInteger.Parse($"0x{s}", NumberStyles.HexNumber)

let private getBytes value =
    let b = Array.create 16 0uy
    let mutable x = value
    for i = 15 downto 0 do
        b[i] <- byte (x &&& 255I)
        x <- x >>> 8
    b

let private format (bytes: byte array) =
    if bytes.Length <> 16 then
        failwithf "Expected 16 bytes but found %i" bytes.Length

    // Version 4, Variant 10..
    bytes[6] <- (bytes[6] &&& 0x0Fuy) ||| 0x40uy
    bytes[8] <- (bytes[8] &&& 0x3Fuy) ||| 0x80uy

    let range =
        let hex = bytes |> Array.map (fun b -> b.ToString("x2"))
        fun a b -> hex[a..b] |> String.Concat

    Guid $"{range 0 3}-{range 4 5}-{range 6 7}-{range 8 9}-{range 10 15}"

let combine first second =
    let a = parse first
    let b = parse second

    let m = 11400714819323198485I
    let mask = (1I <<< 128) - 1I

    (m * a + b) &&& mask
    |> getBytes
    |> format

let toBase64 guid =
    guid
    |> parse
    |> getBytes
    |> Convert.ToBase64String
    |> fun s ->
        s[0..21]
        |> _.Replace('+', '-')
        |> _.Replace('/', '_')

let fromBase64 (value: string) =
    if value.Length <> 22 then None
    else
        let value =
            $"{value}=="
            |> _.Replace('-', '+')
            |> _.Replace('_', '/')

        try
            Convert.FromBase64String(value)
            |> format
            |> Some
        with _ ->
            None

let (|Base64|_|) = fromBase64
