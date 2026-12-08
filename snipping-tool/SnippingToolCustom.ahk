#NoEnv
#SingleInstance Force
#NoTrayIcon
#KeyHistory 0
;@Ahk2Exe-SetName Snipping Tool (Custom)
;@Ahk2Exe-SetDescription Snipping Tool Launcher
;@Ahk2Exe-SetVersion 1.0.0.0
ListLines Off
SetBatchLines -1
SetWinDelay -1
SetControlDelay -1
SetKeyDelay -1, -1
SendMode Input
SetWorkingDir %A_ScriptDir%
Process, Priority,, High

; فحص لغة واجهة الويندوز تلقائياً عبر متغير A_Language
LangHex := A_Language

if (SubStr(LangHex, 3, 2) = "01") ; اللغة العربية
{
    WinTitle   := "أداة القطع (مخصصة)"
    BtnNew     := "جديد"
    BtnCancel  := "إلغاء الأمر"
    ModeList   := "قص حر|قص مستطيل|قص نافذة|قص ملء الشاشة"
    DelayList  := "بدون تأخير|1 ثانية|2 ثانية|3 ثوانٍ|5 ثوانٍ|10 ثوانٍ"
    TxtReady   := "اختر وضع القص والمؤقت، ثم اضغط على جديد."
    TxtWait    := "سيتم الالتقاط خلال "
    TxtSec     := " ثوانٍ..."
    TxtNow     := "جارٍ الالتقاط الآن..."
    TxtCancel  := "تم الإلغاء. جاهز."
    TxtErr     := "تعذّر تشغيل أداة القطع في ويندوز."
    MenuKey    := "!و"
    IsRTL      := true
}
else if (SubStr(LangHex, 3, 2) = "0C") ; اللغة الفرنسية
{
    WinTitle   := "Outil Capture (Personnalisé)"
    BtnNew     := "&Nouveau"
    BtnCancel  := "Annuler"
    ModeList   := "Forme libre|Rectangulaire|Fenêtre|Plein écran"
    DelayList  := "Aucun délai|1 sec|2 sec|3 sec|5 sec|10 sec"
    TxtReady   := "Choisissez un mode et un délai, puis cliquez sur Nouveau."
    TxtWait    := "Capture dans "
    TxtSec     := " secondes..."
    TxtNow     := "Capture en cours..."
    TxtCancel  := "Annulé. Prêt."
    TxtErr     := "Impossible de lancer l'Outil Capture."
    MenuKey    := "!m"
    IsRTL      := false
}
else ; اللغة الإنجليزية (الافتراضية)
{
    WinTitle   := "Snipping Tool (Custom)"
    BtnNew     := "&New"
    BtnCancel  := "Cancel"
    ModeList   := "Free-form|Rectangular|Window|Full-screen"
    DelayList  := "No Delay|1 sec|2 sec|3 sec|5 sec|10 sec"
    TxtReady   := "Select a mode and delay, then click New."
    TxtWait    := "Capturing in "
    TxtSec     := " seconds..."
    TxtNow     := "Capturing now..."
    TxtCancel  := "Cancelled. Ready."
    TxtErr     := "Could not launch Windows Snipping Tool."
    MenuKey    := "!m"
    IsRTL      := false
}

DelaySec := 0

; تصميم الواجهة
Gui, +AlwaysOnTop -MaximizeBox -MinimizeBox +ToolWindow
Gui, Color, F0F4F9
Gui, Font, s9, Segoe UI

if (IsRTL)
{
    Gui, +E0x400000
    Gui, Add, Button, x240 y10 w65 h26 gStartSnip, %BtnNew%
    Gui, Add, DropDownList, x155 y11 w80 vSelectedMode AltSubmit Choose2, %ModeList%
    Gui, Add, DropDownList, x75 y11 w75 vSelectedDelay gChangeDelay AltSubmit Choose1, %DelayList%
    Gui, Add, Button, x10 y10 w60 h26 gCancelSnip, %BtnCancel%
    Gui, Add, Text, x10 y44 w295 h20 vStatusText c333333 Right, %TxtReady%
}
else
{
    Gui, Add, Button, x10 y10 w65 h26 gStartSnip, %BtnNew%
    Gui, Add, DropDownList, x80 y11 w80 vSelectedMode AltSubmit Choose2, %ModeList%
    Gui, Add, DropDownList, x165 y11 w80 vSelectedDelay gChangeDelay AltSubmit Choose1, %DelayList%
    Gui, Add, Button, x250 y10 w60 h26 gCancelSnip, %BtnCancel%
    Gui, Add, Text, x10 y44 w300 h20 vStatusText c333333, %TxtReady%
}

Gui, Show, w315 h70, %WinTitle%
return

; تحديث مدة المؤقت بناءً على رقم الخيار (AltSubmit)
ChangeDelay:
Gui, Submit, NoHide
if (SelectedDelay = 1)
    DelaySec := 0
else if (SelectedDelay = 2)
    DelaySec := 1
else if (SelectedDelay = 3)
    DelaySec := 2
else if (SelectedDelay = 4)
    DelaySec := 3
else if (SelectedDelay = 5)
    DelaySec := 5
else if (SelectedDelay = 6)
    DelaySec := 10
return

; بدء عملية الالتقاط
StartSnip:
Gui, Submit, NoHide
if (DelaySec > 0)
{
    Loop, %DelaySec%
    {
        Remaining := DelaySec - A_Index + 1
        GuiControl,, StatusText, %TxtWait%%Remaining%%TxtSec%
        Sleep, 1000
    }
}

GuiControl,, StatusText, %TxtNow%
Gui, Hide

Run, SnippingTool.exe
WinWaitActive, ahk_class Microsoft-Windows-Tablet-SnipperToolbar,, 3
if ErrorLevel
{
    MsgBox, 16, Error, %TxtErr%
    Gui, Show
    return
}

; اختيار نوع القص (1=حر، 2=مستطيل، 3=نافذة، 4=ملء الشاشة)
Sleep, 40
Send, %MenuKey%{Down %SelectedMode%}{Enter}

; انتظار إغلاق أداة القطع لإعادة إظهار النافذة
WinWaitClose, ahk_class Microsoft-Windows-Tablet-SnipperEditor
WinWaitClose, ahk_class Microsoft-Windows-Tablet-SnipperToolbar
GuiControl,, StatusText, %TxtReady%
Gui, Show
return

CancelSnip:
GuiControl,, StatusText, %TxtCancel%
return

GuiClose:
ExitApp
