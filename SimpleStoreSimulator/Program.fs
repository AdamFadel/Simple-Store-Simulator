namespace SimpleStoreSimulator

open System
open System.Windows.Forms

module Program =

    [<STAThread; EntryPoint>]
    let main _ =
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(false)
        Application.Run(MainForm.createMainForm ())
        0