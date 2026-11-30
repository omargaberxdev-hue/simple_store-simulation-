// OWNER: M7. Runs the real app and feeds it text, so E2E tests work like a user.
module Store.Tests.E2EHelper

open System
open System.Diagnostics
open System.IO

/// Example: runApp "2\nPen\n6\n" returns everything the app printed.
let runApp (input: string) : string =
    let dll = Path.Combine(AppContext.BaseDirectory, "Store.dll")
    let psi = ProcessStartInfo("dotnet", $"\"{dll}\"")
    psi.RedirectStandardInput <- true
    psi.RedirectStandardOutput <- true
    psi.UseShellExecute <- false
    use p = Process.Start psi
    p.StandardInput.Write input
    p.StandardInput.Close()
    let output = p.StandardOutput.ReadToEnd()
    if not (p.WaitForExit 15000) then
        p.Kill()
        failwith "App did not exit in time"
    output.Replace("\r\n", "\n")
