#NoEnv
; usage: embed.ahk <bin> <script> <out>
bin := A_Args[1], scr := A_Args[2], out := A_Args[3]
FileCopy, %bin%, %out%, 1
f := FileOpen(scr, "r"), sz := f.Length
VarSetCapacity(buf, sz), f.RawRead(buf, sz), f.Close()
h := DllCall("BeginUpdateResourceW", "WStr", out, "Int", 0, "Ptr")
if !h
    ExitApp, 2
r := DllCall("UpdateResourceW", "Ptr", h, "Ptr", 10, "WStr", ">AUTOHOTKEY SCRIPT<", "UShort", 0x409, "Ptr", &buf, "UInt", sz)
r2 := DllCall("EndUpdateResourceW", "Ptr", h, "Int", 0)
FileAppend, % "update=" r " end=" r2 "`n", *
ExitApp, (r && r2) ? 0 : 1
