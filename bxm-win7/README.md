# BxmUnlocker 1.0.7 — تشغيل على Windows 7 SP1 64-bit

الأداة الأصلية `BxmUnlocker-V1.0.7.exe` مبنية بـ Nuitka (onefile) مع Python 3.12.10 + PySide6/Qt 6.10.1،
لذلك لا تعمل على Windows 7 بسبب:
1. استيراد دوال موجودة فقط في Windows 8/8.1/10 من `KERNEL32/USER32/dxgi/dnsapi/iphlpapi/UIAutomationCore`.
2. حزم API Sets غير المتوفرة على Win7 (`api-ms-win-core-path-*`, `api-ms-win-core-synch-l1-2-0`, `*-winrt-*`, `shcore-scaling`) و `bcryptprimitives.dll` و `d3d12.dll`.
3. `qt6core.dll` الجديد (Qt 6.10.1) يستورد `icuuc.dll` غير الموجود أصلاً في Win7.
4. الـ bootstrap الخاص بـ Nuitka onefile يُجمَّع لـ Windows 7 لكن ينهار عند تحميل الحمولة.

## الحل
`BxmUnlocker-Win7-V1.0.7.zip` = الحمولة (Program.dll + كل المكتبات) مفكوكة + طبقة توافق:

| مكتبة التوافق | تحل محل | ماذا تفعل |
|---|---|---|
| `w7k32.dll` | KERNEL32 في `python312/qt6core/qt6pdf/qt6gui/qt6widgets` | AddDllDirectory, CopyFile2, Pss*, SetThreadDescription, GetCurrentPackageFullName, ResolveDelayLoadedAPI... (إعادة توجيه للباقي) |
| `w7u32.dll` | USER32 | واجهات DPI/Pointer الحديثة |
| `w7dx.dll` | dxgi | CreateDXGIFactory2 → DXGI_ERROR_UNSUPPORTED (يرجع Qt6 لـ D3D11) |
| `w7dns.dll` | dnsapi | DnsQueryEx... |
| `w7iphl.dll` | iphlpapi | GetIfTable2Ex, if_nametoindex... |
| `w7uia.dll` | UIAutomationCore | UiaRaiseNotificationEvent |
| `api-ms-win-core-path-l1-1-0.dll` | — | PathCchCombineEx/PathCchSkipRoot (مطبقة فعلياً) |
| `api-ms-win-core-synch-l1-2-0.dll` | — | WaitOnAddress/WakeByAddress* |
| `api-ms-win-core-winrt(-string)-l1-1-0.dll` | — | RoGetActivationFactory/WindowsCreateString* (stub) |
| `api-ms-win-shcore-scaling-l1-1-1.dll` | — | GetDpiForMonitor |
| `bcryptprimitives.dll` | — | ProcessPrng → RtlGenRandom |
| `d3d12.dll` | — | stubs (Win7 لا يدعم D3D12) |
| `icuuc.dll` | — | 20 دالة ICU مبنية على Win32 CodePage APIs |

`BxmUnlocker.exe` في الحزمة هو مشغّل صغير (بدل bootstrap) يحمّل `Program.dll` ويستدعي `run_code`،
ويضبط `NUITKA_ONEFILE_DIRECTORY` و`QT_PLUGIN_PATH` و`SetDllDirectory`.

جدول استيرادات 10 ملفات PE عُدِّل ليشير إلى `w7*.dll` بدل الـ DLL الأصلية
(انظر `patch_imports.py`).

## البناء
```bash
apt install gcc-mingw-w64-x86-64
python3 build_shims.py          # ينتج shims/*.dll من src/shim.c
x86_64-w64-mingw32-windres launcher.rc -O coff -o launcher.res
x86_64-w64-mingw32-gcc -municode -mwindows -O2 -s -o launcher.exe src/launcher.c launcher.res \
  -Wl,--major-subsystem-version,6,--minor-subsystem-version,1
cp -r work/extracted build/app && cp shims/*.dll build/app && cp launcher.exe build/app/BxmUnlocker.exe
python3 patch_imports.py build/app
```

## ملاحظات مهمة
- **لم يُختبر على جهاز Windows 7 حقيقي** (البيئة الحالية Linux). التحقق تم ثابتياً: مقارنة
  الاستيرادات مع قائمة تصديرات kernel32/user32/ntdll/ole32/ws2_32 الرسمية لـ Win7
  (6.1.7600 x64) وبناء الطبقات بنجاح.
- للتشغيل على Win7 يفضَّل تثبيت آخر تحديثات: **KB2533623** (مطلوب لـ LoadLibraryEx flags) و
  **KB2999226** (UCRT) + حزمة VC++ 2015-2022 x64 (الحزمة تحوي `vcruntime140.dll` أصلاً).
- إن ظهرت مشاكل في الشاشة (QWindows) الجرّب تعيين `QT_QPA_PLATFORM=windows` أو
  `QT_OPENGL=software`/`QT_ANGLE_PLATFORM=warp` لأن Win7 لا يدعم D3D12/DXGI1.2.
