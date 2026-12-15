module Store.Program

open System.Windows.Forms

[<EntryPoint>]
let main _ =
    Application.EnableVisualStyles()
    Application.SetCompatibleTextRenderingDefault(false)
    Application.Run(new Store.MainForm.MainForm())
    0
