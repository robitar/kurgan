namespace Kurgan.App.Core

open System

[<AutoOpen>]
module OptionCE =
    type OptionBuilder() =
        member inline _.Bind(x, [<InlineIfLambda>] f) =
            Option.bind f x

        member inline _.BindReturn(x, [<InlineIfLambda>] f) =
            Option.map f x

        member inline _.Return x =
            Some x

        member inline _.ReturnFrom x =
            x

        member inline _.Zero() =
            Some ()

        member inline _.Delay([<InlineIfLambda>] f: unit -> 'a option) =
            f

        member inline _.Combine(m, [<InlineIfLambda>] f) =
            Option.bind f m

        member inline this.Combine(m1, m2) =
            this.Bind(m1, fun () -> m2)

        member inline _.TryWith([<InlineIfLambda>] computation, handler) =
            try
                computation ()
            with e ->
                handler e

        member inline _.TryFinally([<InlineIfLambda>] computation, compensation) =
            try
                computation ()
            finally
                compensation ()

        member inline this.Using(resource: #IDisposable, [<InlineIfLambda>] binder) =
            this.TryFinally(
                (fun () -> binder resource),
                (fun () ->
                    if not (obj.ReferenceEquals(resource, null)) then
                        resource.Dispose()
                )
            )

        member inline _.While([<InlineIfLambda>] guard, [<InlineIfLambda>] generator) =
            let mutable continue' = true
            let mutable result = Some()

            while continue' && guard() do
                match generator () with
                | Some () -> ()
                | None ->
                    continue' <- false
                    result <- None
            result

        member inline this.For(sequence: #seq<'a> option, [<InlineIfLambda>] binder) =
            sequence
            |> Option.bind (fun sequence ->
                this.Using(
                    sequence.GetEnumerator(),
                    fun enumerator ->
                        this.While(enumerator.MoveNext, this.Delay(fun () -> binder enumerator.Current))
                )
            )

        member inline _.Source(o: 'a option) = o

        member inline _.Source(o: 'a) =
            Option.ofObj o

        member inline _.Source(o: Nullable<'a>) =
            Option.ofNullable o

        member inline _.Source(s: #seq<'value>) =
            Option.ofObj s

        member inline _.Run(f: unit -> 'a option) =
            f ()

    let option = OptionBuilder()
