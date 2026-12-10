module Store.Program

open System.Windows.Forms

[<EntryPoint>]
let main _ =
    Application.EnableVisualStyles()
    Application.SetCompatibleTextRenderingDefault(false)
    Application.Run(Store.MainForm.MainForm())
    0
