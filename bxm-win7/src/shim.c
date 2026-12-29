/*
 * Windows 7 SP1 x64 compatibility shims for BxmUnlocker 1.0.7
 * (Qt 6.10.1 / PySide6 / Python 3.12 / Nuitka payload)
 *
 * Build one DLL per TARGET_* define (see build_shims.py).
 * All Win7-missing exports are implemented or stubbed here; every other
 * forwarded name is declared in the generated .def file.
 */
#include <windows.h>
#include <stdint.h>
#include <string.h>
#include <stdlib.h>

#ifndef TARGET_SHIM
#define TARGET_SHIM 0
#endif
#ifndef TARGET_D3D12
#define TARGET_D3D12 0
#endif
#ifndef TARGET_BCRYPTPRIM
#define TARGET_BCRYPTPRIM 0
#endif
#ifndef TARGET_ICUUC
#define TARGET_ICUUC 0
#endif
#ifndef TARGET_PATHCCH
#define TARGET_PATHCCH 0
#endif
#ifndef TARGET_SYNCH12
#define TARGET_SYNCH12 0
#endif
#ifndef TARGET_WINRT
#define TARGET_WINRT 0
#endif
#ifndef TARGET_WINRTSTR
#define TARGET_WINRTSTR 0
#endif
#ifndef TARGET_SHSCALING
#define TARGET_SHSCALING 0
#endif
#ifndef TARGET_SHIM_COMMON
#define TARGET_SHIM_COMMON 1
#endif


/* internal (non-conflicting) symbol names; .def maps the public names */
#define AddDllDirectory my_AddDllDirectory
#define RemoveDllDirectory my_RemoveDllDirectory
#define LoadLibraryExW my_LoadLibraryExW
#define CopyFile2 my_CopyFile2
#define PssCaptureSnapshot my_PssCaptureSnapshot
#define PssQuerySnapshot my_PssQuerySnapshot
#define PssFreeSnapshot my_PssFreeSnapshot
#define GetCurrentPackageFullName my_GetCurrentPackageFullName
#define SetThreadDescription my_SetThreadDescription
#define SetThreadInformation my_SetThreadInformation
#define ResolveDelayLoadedAPI my_ResolveDelayLoadedAPI
#define GetDpiForWindow my_GetDpiForWindow
#define GetSystemMetricsForDpi my_GetSystemMetricsForDpi
#define SystemParametersInfoForDpi my_SystemParametersInfoForDpi
#define AdjustWindowRectExForDpi my_AdjustWindowRectExForDpi
#define SetProcessDpiAwarenessContext my_SetProcessDpiAwarenessContext
#define GetThreadDpiAwarenessContext my_GetThreadDpiAwarenessContext
#define GetWindowDpiAwarenessContext my_GetWindowDpiAwarenessContext
#define AreDpiAwarenessContextsEqual my_AreDpiAwarenessContextsEqual
#define IsValidDpiAwarenessContext my_IsValidDpiAwarenessContext
#define EnableNonClientDpiScaling my_EnableNonClientDpiScaling
#define SetDisplayAutoRotationPreferences my_SetDisplayAutoRotationPreferences
#define GetPointerInfo my_GetPointerInfo
#define GetPointerPenInfo my_GetPointerPenInfo
#define GetPointerPenInfoHistory my_GetPointerPenInfoHistory
#define GetPointerFrameTouchInfo my_GetPointerFrameTouchInfo
#define GetPointerFrameTouchInfoHistory my_GetPointerFrameTouchInfoHistory
#define GetPointerDeviceRects my_GetPointerDeviceRects
#define SkipPointerFrameMessages my_SkipPointerFrameMessages
#define SetCoalescableTimer my_SetCoalescableTimer
#define DnsQueryEx my_DnsQueryEx
#define DnsWriteQuestionToBuffer_W my_DnsWriteQuestionToBuffer_W
#define DnsExtractRecordsFromMessage_W my_DnsExtractRecordsFromMessage_W
#define DnsFree my_DnsFree
#define GetIfTable2Ex my_GetIfTable2Ex
#define GetIfEntry2 my_GetIfEntry2
#define FreeMibTable my_FreeMibTable
#define if_nametoindex my_if_nametoindex
#define if_indextoname my_if_indextoname
#define UiaRaiseNotificationEvent my_UiaRaiseNotificationEvent
#define RoGetActivationFactory my_RoGetActivationFactory
#define D3D12SerializeVersionedRootSignature my_D3D12SerializeVersionedRootSignature
#define D3D12SerializeRootSignature my_D3D12SerializeRootSignature
#define D3D12CreateRootSignatureDeserializer my_D3D12CreateRootSignatureDeserializer
#define D3D12CreateVersionedRootSignatureDeserializer my_D3D12CreateVersionedRootSignatureDeserializer
#define D3D12EnableExperimentalFeatures my_D3D12EnableExperimentalFeatures
#define D3D12GetDebugInterface my_D3D12GetDebugInterface
#define D3D12CreateDevice my_D3D12CreateDevice
#define D3D12GetInterface my_D3D12GetInterface
#define GetBehaviorValue my_GetBehaviorValue
#define D3D12CoreCreateLayeredDevice my_D3D12CoreCreateLayeredDevice
#define ProcessPrng my_ProcessPrng
#define PathCchSkipRoot my_PathCchSkipRoot
#define PathCchCombineEx my_PathCchCombineEx
#define WaitOnAddress my_WaitOnAddress
#define WakeByAddressSingle my_WakeByAddressSingle
#define WakeByAddressAll my_WakeByAddressAll
#define WindowsCreateStringReference my_WindowsCreateStringReference
#define WindowsDeleteString my_WindowsDeleteString
#define WindowsGetStringLen my_WindowsGetStringLen
#define WindowsGetStringRawBuffer my_WindowsGetStringRawBuffer
#define WindowsCreateString my_WindowsCreateString
#define GetDpiForMonitor my_GetDpiForMonitor
#define GetScaleFactorForMonitor my_GetScaleFactorForMonitor

/* ------------------------------------------------------------------ */
#if TARGET_SHIM
/* ============ w7s.dll : replaces kernel32/user32/dxgi/dnsapi/ */
/* ============ iphlpapi/uiautomationcore imports for payload  */
static void **get_proc(const char *dll, const char *fn)
{
    HMODULE h = GetModuleHandleA(dll);
    if (!h) h = LoadLibraryA(dll);
    if (!h) return NULL;
    return (void **)GetProcAddress(h, fn);
}

/* --- kernel32 additions (Windows 8+) --- */
static wchar_t g_dll_dirs[16][260];
static int g_dll_dir_count = 0;
static int g_os_is_win7 = -1;

static int os_is_win7(void)
{
    if (g_os_is_win7 < 0) {
        DWORD v = GetVersion();
        g_os_is_win7 = ((v & 0xff) < 6 || ((v & 0xff) == 6 && ((v >> 8) & 0xff) < 2));
    }
    return g_os_is_win7;
}

void *AddDllDirectory(const wchar_t *path)
{
    if (path && g_dll_dir_count < 16) {
        wcsncpy(g_dll_dirs[g_dll_dir_count], path, 259);
        g_dll_dirs[g_dll_dir_count][259] = 0;
        g_dll_dir_count++;
    }
    return (void *)(uintptr_t)(g_dll_dir_count ? g_dll_dir_count : 1);
}

BOOL RemoveDllDirectory(void *cookie)
{
    (void)cookie;
    return TRUE;
}

/* LoadLibraryExW wrapper: on Win7 strip LOAD_LIBRARY_SEARCH_* flags that
 * only exist from Windows 8 / KB2533623 on. Callers (CPython) pass full
 * paths, so the plain loader still finds them. */
HMODULE LoadLibraryExW(const wchar_t *name, HANDLE file, DWORD flags)
{
    typedef HMODULE (WINAPI *PFN)(const wchar_t *, HANDLE, DWORD);
    static PFN real = NULL;
    if (!real) {
        HMODULE k = GetModuleHandleA("kernel32.dll");
        if (!k) k = LoadLibraryA("kernel32.dll");
        real = (PFN)GetProcAddress(k, "LoadLibraryExW");
        if (!real) return NULL;
    }
    if (os_is_win7() && (flags & 0x0000FF00u)) {
        /* LOAD_LIBRARY_SEARCH_DLL_LOAD_DIR=0x100 ... 0x1000 */
        DWORD strip = flags & 0x0000FF00u;
        flags &= ~strip;
        /* LOAD_LIBRARY_AS_DATAFILE 0x2 stays */
    }
    return real(name, file, flags);
}

typedef struct {
    DWORD cbSize;
    DWORD dwFileAttributes;
    DWORD dwCreationTime;
    DWORD dwLastAccessTime;
    DWORD dwLastWriteTime;
    DWORD dwFileSizeHigh;
    DWORD dwFileSizeLow;
} MY_COPYFILE2_PARAMS;

typedef struct {
    DWORD cbSize;
    DWORD dwFlags;
    void *pvReserved;
    void *pfCancel;
    void *pProgressRoutine;
    void *pvCallbackContext;
    void *pProgressRoutine2;
    void *pvCallbackContext2;
} MY_COPYFILE2_EXT;

HRESULT CopyFile2(const wchar_t *src, const wchar_t *dst, void *params)
{
    (void)params;
    if (CopyFileW(src, dst, FALSE)) return 0;
    {
        HRESULT hr = HRESULT_FROM_WIN32(GetLastError());
        return hr;
    }
}

LONG PssCaptureSnapshot(void *process, DWORD flags, DWORD threadCtx, void **snapshot)
{
    (void)process; (void)flags; (void)threadCtx;
    if (snapshot) *snapshot = NULL;
    return 50; /* ERROR_NOT_SUPPORTED */
}
LONG PssQuerySnapshot(void *snapshot, DWORD infoClass, void *buffer, DWORD bufferLength, DWORD *returned)
{
    (void)snapshot; (void)infoClass; (void)buffer; (void)bufferLength;
    if (returned) *returned = 0;
    return 50;
}
LONG PssFreeSnapshot(void *process, void *snapshot)
{
    (void)process; (void)snapshot;
    return 50;
}

LONG GetCurrentPackageFullName(UINT32 *len, wchar_t *name)
{
    (void)name;
    if (len) *len = 0;
    return 15700; /* APPMODEL_ERROR_NO_PACKAGE */
}

HRESULT SetThreadDescription(HANDLE thread, const wchar_t *desc)
{
    (void)thread; (void)desc;
    return 0x80004001; /* E_NOTIMPL */
}

BOOL SetThreadInformation(HANDLE thread, DWORD infoClass, void *info, DWORD len)
{
    (void)thread; (void)infoClass; (void)info; (void)len;
    return TRUE;
}

/* Kernel32 delay-load helper (Windows 8+). Minimal functional version. */
typedef struct {
    DWORD Attributes;
    DWORD DllNameRVA;
    DWORD ModuleHandleRVA;
    DWORD ImportAddressTableRVA;
    DWORD ImportNameTableRVA;
    DWORD BoundImportAddressTableRVA;
    DWORD UnloadInformationTableRVA;
    DWORD TimeDateStamp;
} MY_DELAY_DESC;

void *ResolveDelayLoadedAPI(void *parentBase, void *failureDllHook, void *failureSystemHook,
                            void *delayedFailureSystemHook, MY_DELAY_DESC *desc,
                            void *thunkAddress, DWORD flags)
{
    char *base = (char *)parentBase;
    HMODULE hm;
    char *dllName;
    (void)failureDllHook; (void)failureSystemHook; (void)delayedFailureSystemHook; (void)flags;
    if (!base || !desc) return NULL;
    dllName = desc->DllNameRVA ? base + desc->DllNameRVA : NULL;
    hm = dllName ? LoadLibraryA(dllName) : NULL;
    if (hm && desc->ImportAddressTableRVA && desc->ImportNameTableRVA) {
        uintptr_t iat = (uintptr_t)(base + desc->ImportAddressTableRVA);
        uintptr_t ilt = (uintptr_t)(base + desc->ImportNameTableRVA);
        size_t i;
        size_t count = 0;
        while (((uintptr_t *)ilt)[count]) count++;
        for (i = 0; i < count; i++) {
            uintptr_t slot = iat + i * sizeof(void *);
            if ((void *)slot == thunkAddress || thunkAddress == NULL) {
                uintptr_t v = ((uintptr_t *)ilt)[i];
                FARPROC p = NULL;
                if (v & (1ull << 63)) {
                    p = GetProcAddress(hm, (LPCSTR)(uintptr_t)(v & 0xffff));
                } else {
                    char *nm = base + v;
                    nm += 2; /* skip hint */
                    p = GetProcAddress(hm, nm);
                }
                *(FARPROC *)slot = p;
                return (void *)p;
            }
        }
    }
    return NULL;
}

/* --- user32 additions (Windows 8/10) --- */
UINT GetDpiForWindow(HWND hwnd)
{
    (void)hwnd;
    HDC dc = GetDC(NULL);
    UINT dpi = 96;
    if (dc) {
        int x = GetDeviceCaps(dc, LOGPIXELSX);
        if (x > 0) dpi = (UINT)x;
        ReleaseDC(NULL, dc);
    }
    return dpi;
}
int GetSystemMetricsForDpi(int index, UINT dpi)
{
    (void)dpi;
    return GetSystemMetrics(index);
}
BOOL SystemParametersInfoForDpi(UINT action, UINT param, void *pv, UINT winIni, UINT dpi)
{
    (void)dpi;
    return SystemParametersInfoW(action, param, pv, winIni);
}
BOOL AdjustWindowRectExForDpi(RECT *r, DWORD style, BOOL menu, DWORD exStyle, UINT dpi)
{
    (void)dpi;
    return AdjustWindowRectEx(r, style, menu, exStyle);
}
BOOL SetProcessDpiAwarenessContext(void *ctx)
{
    (void)ctx;
    return TRUE;
}
void *GetThreadDpiAwarenessContext(void) { return (void *)0; }
void *GetWindowDpiAwarenessContext(HWND h) { (void)h; return (void *)0; }
BOOL AreDpiAwarenessContextsEqual(void *a, void *b) { (void)a; (void)b; return TRUE; }
BOOL IsValidDpiAwarenessContext(void *a) { (void)a; return TRUE; }
BOOL EnableNonClientDpiScaling(HWND h) { (void)h; return TRUE; }
BOOL SetDisplayAutoRotationPreferences(DWORD o) { (void)o; return TRUE; }

BOOL GetPointerInfo(UINT32 id, void *info) { (void)id; (void)info; return FALSE; }
BOOL GetPointerPenInfo(UINT32 id, void *info) { (void)id; (void)info; return FALSE; }
BOOL GetPointerPenInfoHistory(UINT32 id, UINT32 *cnt, void *info) { (void)id; if (cnt) *cnt = 0; (void)info; return FALSE; }
BOOL GetPointerFrameTouchInfo(UINT32 id, UINT32 *cnt, void *info) { (void)id; if (cnt) *cnt = 0; (void)info; return FALSE; }
BOOL GetPointerFrameTouchInfoHistory(UINT32 id, UINT32 *cnt, void *info) { (void)id; if (cnt) *cnt = 0; (void)info; return FALSE; }
BOOL GetPointerDeviceRects(HANDLE dev, RECT *r1, RECT *r2) { (void)dev; (void)r1; (void)r2; return FALSE; }
BOOL SkipPointerFrameMessages(UINT32 id) { (void)id; return FALSE; }
UINT_PTR SetCoalescableTimer(HWND hwnd, UINT_PTR id, UINT elapse, TIMERPROC proc, ULONG tolerance)
{
    (void)tolerance;
    return SetTimer(hwnd, id, elapse, proc);
}

/* --- dnsapi additions (Windows 8+) --- */
DWORD DnsQueryEx(void *request, void *result, void *cancel)
{
    (void)request; (void)result; (void)cancel;
    return 50; /* ERROR_NOT_SUPPORTED */
}
BOOL DnsWriteQuestionToBuffer_W(void *buf, DWORD *bufSize, PCWSTR name, WORD type, WORD xid, BOOL recurse)
{
    (void)buf; (void)bufSize; (void)name; (void)type; (void)xid; (void)recurse;
    return FALSE;
}
BOOL DnsExtractRecordsFromMessage_W(void *msg, WORD msgLen, void *record)
{
    (void)msg; (void)msgLen; (void)record;
    return FALSE;
}
void DnsFree(void *pData, DWORD type)
{
    (void)pData; (void)type;
}

/* --- iphlpapi additions (Windows 8+) --- */
DWORD GetIfTable2Ex(DWORD level, void **table)
{
    (void)level;
    if (table) *table = NULL;
    return 50;
}
DWORD GetIfEntry2(void *row) { (void)row; return 50; }
void FreeMibTable(void *table) { (void)table; }
DWORD if_nametoindex(PCSTR name) { (void)name; return 0; }
PCHAR if_indextoname(DWORD idx, PCHAR name) { (void)idx; if (name) name[0] = 0; return NULL; }

/* --- uiautomationcore addition (Windows 10) --- */
HRESULT UiaRaiseNotificationEvent(void *provider, int type, int processing, void *id,
                                  void *text, void *activity)
{
    (void)provider; (void)type; (void)processing; (void)id; (void)text; (void)activity;
    return 0; /* S_OK */
}

/* --- WinRT activation factory (no WinRT on Win7) --- */
HRESULT RoGetActivationFactory(void *classId, void *iid, void **factory)
{
    (void)classId; (void)iid;
    if (factory) *factory = NULL;
    return 0x80004002; /* E_NOINTERFACE */
}
#endif /* TARGET_SHIM */


/* --- remaining stubs referenced by the .def files --- */
BOOL my_GetPointerType_stub_placeholder(void) { return 0; }
UINT32 my_GetPointerType(UINT32 id, UINT32 *pt) { (void)id; if (pt) *pt = 0; return 0; }

HRESULT my_CreateDXGIFactory2(DWORD flags, const void *riid, void **factory)
{
    (void)flags; (void)riid;
    if (factory) *factory = NULL;
    return 0x887A0004; /* DXGI_ERROR_UNSUPPORTED (Win7: no DXGI 1.2) */
}

/* ------------------------------------------------------------------ */
#if TARGET_D3D12
HRESULT D3D12SerializeVersionedRootSignature(void *desc, void **blob, void **err)
{
    (void)desc;
    if (blob) *blob = NULL;
    if (err) *err = NULL;
    return 0x80004001; /* E_NOTIMPL */
}
HRESULT D3D12SerializeRootSignature(void *desc, DWORD ver, void **blob, void **err)
{
    (void)desc; (void)ver;
    if (blob) *blob = NULL;
    if (err) *err = NULL;
    return 0x80004001;
}
HRESULT D3D12CreateRootSignatureDeserializer(void *data, SIZE_T size, void *iid, void **out)
{
    (void)data; (void)size; (void)iid;
    if (out) *out = NULL;
    return 0x80004001;
}
HRESULT D3D12CreateVersionedRootSignatureDeserializer(void *data, SIZE_T size, void *iid, void **out)
{
    (void)data; (void)size; (void)iid;
    if (out) *out = NULL;
    return 0x80004001;
}
HRESULT D3D12EnableExperimentalFeatures(UINT count, const void *iids, void *conf, void *mask)
{
    (void)count; (void)iids; (void)conf; (void)mask;
    return 0x80004001;
}
HRESULT D3D12GetDebugInterface(void *iid, void **dbg)
{
    (void)iid;
    if (dbg) *dbg = NULL;
    return 0x80004001;
}
HRESULT D3D12CreateDevice(void *adapter, DWORD minFeatureLevel, void *iid, void **device)
{
    (void)adapter; (void)minFeatureLevel; (void)iid;
    if (device) *device = NULL;
    return 0x887A0004; /* DXGI_ERROR_UNSUPPORTED */
}
HRESULT D3D12GetInterface(void *clsid, void *iid, void **out)
{
    (void)clsid; (void)iid;
    if (out) *out = NULL;
    return 0x80004002;
}
DWORD GetBehaviorValue(void) { return 0; }
LONG D3D12CoreCreateLayeredDevice(void *a, ULONG b, void *c, void *d, void *e)
{
    (void)a; (void)b; (void)c; (void)d; (void)e;
    return 0x80004001;
}
#endif

/* ------------------------------------------------------------------ */
#if TARGET_BCRYPTPRIM
typedef BOOLEAN (WINAPI *PFN_RtlGenRandom)(PVOID, ULONG);
BOOL ProcessPrng(unsigned char *pbData, SIZE_T cbData)
{
    static PFN_RtlGenRandom p = NULL;
    if (!p) {
        HMODULE a = LoadLibraryA("advapi32.dll");
        if (a) p = (PFN_RtlGenRandom)GetProcAddress(a, "SystemFunction036");
    }
    if (p && cbData) return p(pbData, (ULONG)cbData) ? TRUE : FALSE;
    if (pbData && cbData) {
        /* last resort */
        for (SIZE_T i = 0; i < cbData; i++)
            pbData[i] = (unsigned char)(rand() & 0xff);
        return TRUE;
    }
    return FALSE;
}
#endif

/* ------------------------------------------------------------------ */
#if TARGET_PATHCCH
#include <wchar.h>
HRESULT PathCchSkipRoot(const wchar_t *path, const wchar_t **rootEnd)
{
    const wchar_t *p = path;
    if (!path || !rootEnd) return 0x80070057; /* E_INVALIDARG */
    if (p[0] == L'\\' && p[1] == L'\\') {
        /* UNC: \\server\share\ */
        const wchar_t *q = p + 2;
        int part = 0;
        while (*q && part < 2) {
            if (*q == L'\\') part++;
            q++;
        }
        *rootEnd = (part >= 2) ? q : p;
        return 0;
    }
    if (((p[0] >= L'A' && p[0] <= L'Z') || (p[0] >= L'a' && p[0] <= L'z')) && p[1] == L':') {
        if (p[2] == L'\\' || p[2] == L'/') {
            *rootEnd = p + 3;
        } else {
            *rootEnd = p + 2;
        }
        return 0;
    }
    if (p[0] == L'\\') {
        *rootEnd = p + 1;
        return 0;
    }
    *rootEnd = p;
    return 0;
}

#define HRESULT_FROM_WIN32(x) ((HRESULT)(((x) & 0x0000FFFF) | (7 << 16) | 0x80000000))
HRESULT PathCchCombineEx(wchar_t *out, size_t cchOut, const wchar_t *dir,
                         const wchar_t *file, ULONG flags)
{
    size_t dlen = 0, flen = 0;
    (void)flags;
    if (!out || cchOut == 0) return 0x80070057;
    if (!dir && !file) { out[0] = 0; return 0x80070057; }
    if (file) {
        /* absolute file? drive/UNC/root */
        if ((file[0] == L'\\' && file[1] == L'\\') ||
            (file[0] == L'\\') ||
            ((file[0] >= L'A' && file[0] <= L'Z') && file[1] == L':') ||
            ((file[0] >= L'a' && file[0] <= L'z') && file[1] == L':')) {
            flen = wcslen(file);
            if (flen + 1 > cchOut) return HRESULT_FROM_WIN32(122);
            memcpy(out, file, (flen + 1) * sizeof(wchar_t));
            return 0;
        }
    }
    if (dir) dlen = wcslen(dir);
    if (file) flen = wcslen(file);
    {
        size_t need = dlen + (flen ? 1 : 0) + flen + 1;
        size_t pos = 0;
        if (need > cchOut) return HRESULT_FROM_WIN32(122);
        if (dlen) { memcpy(out, dir, dlen * sizeof(wchar_t)); pos = dlen; }
        if (flen) {
            if (pos > 0 && out[pos - 1] != L'\\' && out[pos - 1] != L'/') out[pos++] = L'\\';
            memcpy(out + pos, file, flen * sizeof(wchar_t));
            pos += flen;
        }
        out[pos] = 0;
    }
    return 0;
}
#endif

/* ------------------------------------------------------------------ */
#if TARGET_SYNCH12
void WaitOnAddress(volatile void *address, void *compareAddress, SIZE_T addressSize,
                   DWORD dwMilliseconds)
{
    DWORD waited = 0;
    while (memcmp((const void *)address, compareAddress, addressSize) == 0) {
        if (dwMilliseconds != 0xFFFFFFFF && waited >= dwMilliseconds) break;
        Sleep(1);
        waited++;
    }
    SetLastError(0);
}
void WakeByAddressSingle(void *address) { (void)address; }
void WakeByAddressAll(void *address) { (void)address; }
#endif

/* ------------------------------------------------------------------ */
#if TARGET_WINRT
HRESULT RoGetActivationFactory(void *classId, void *iid, void **factory)
{
    (void)classId; (void)iid;
    if (factory) *factory = NULL;
    return 0x80004002; /* E_NOINTERFACE */
}
HRESULT WindowsCreateStringReference(const wchar_t *src, UINT32 len, void *header, void **hstr)
{
    (void)src; (void)len;
    if (hstr) *hstr = header ? header : NULL;
    return 0;
}
HRESULT WindowsDeleteString(void *hstr) { (void)hstr; return 0; }
UINT32 WindowsGetStringLen(void *hstr) { (void)hstr; return 0; }
const wchar_t *WindowsGetStringRawBuffer(void *hstr, UINT32 *len)
{
    (void)hstr;
    if (len) *len = 0;
    return L"";
}
HRESULT WindowsCreateString(const wchar_t *src, UINT32 len, void **hstr)
{
    (void)src; (void)len;
    if (hstr) *hstr = NULL;
    return 0x80004001;
}
#endif

/* ------------------------------------------------------------------ */
#if TARGET_SHSCALING
HRESULT GetDpiForMonitor(HMONITOR mon, int dpiType, UINT *dpiX, UINT *dpiY)
{
    (void)mon; (void)dpiType;
    if (dpiX) *dpiX = 96;
    if (dpiY) *dpiY = 96;
    return 0; /* S_OK */
}
HRESULT GetScaleFactorForMonitor(HMONITOR mon, int *scale)
{
    (void)mon;
    if (scale) *scale = 100;
    return 0;
}
#endif

/* ------------------------------------------------------------------ */
#if TARGET_ICUUC
/* Minimal ICU converter shim backed by Win32 codepage APIs.
 * Qt 6.10 QStringConverter only needs these 20 entry points. */
typedef int32_t UErrorCode;
typedef uint16_t UChar;
typedef int8_t UBool;
typedef uint32_t UChar32;

#define U_ZERO_ERROR 0
#define U_BUFFER_OVERFLOW_ERROR 15

typedef void (*UConverterToUCallback)(const void *, struct UConverterToUnicodeArgs *, const char *, int32_t, int, UErrorCode *);
typedef void (*UConverterFromUCallback)(const void *, struct UConverterFromUnicodeArgs *, const UChar *, int32_t, UChar32, int, UErrorCode *);

struct UConverterToUnicodeArgs {
    int32_t structSize;
    const char *converter;
    const char *source;
    const char *sourceLimit;
    UChar *target;
    UChar *targetLimit;
    const int32_t *offsets;
    UBool flush;
};
struct UConverterFromUnicodeArgs {
    int32_t structSize;
    const char *converter;
    const UChar *source;
    const UChar *sourceLimit;
    char *target;
    char *targetLimit;
    const int32_t *offsets;
    UChar32 codePoint;
    UBool flush;
};

typedef struct {
    int codepage;
    int maxCharSize;
    char name[64];
    UConverterToUCallback toCb;
    const void *toCtx;
    UConverterFromUCallback fromCb;
    const void *fromCtx;
} MY_CONV;

typedef struct {
    const char *icuName;
    int codepage;
    int maxCharSize;
} CP_ENTRY;

static const CP_ENTRY cp_table[] = {
    {"UTF-8", 65001, 4},
    {"US-ASCII", 20127, 1},
    {"ISO-8859-1", 28591, 1},
    {"ISO-8859-2", 28592, 1},
    {"ISO-8859-5", 28595, 1},
    {"ISO-8859-6", 28596, 1},
    {"ISO-8859-7", 28597, 1},
    {"ISO-8859-15", 28605, 1},
    {"windows-1250", 1250, 1},
    {"windows-1251", 1251, 1},
    {"windows-1252", 1252, 1},
    {"windows-1253", 1253, 1},
    {"windows-1254", 1254, 1},
    {"windows-1255", 1255, 1},
    {"windows-1256", 1256, 1},
    {"windows-1257", 1257, 1},
    {"windows-1258", 1258, 1},
    {"Shift_JIS", 932, 2},
    {"GBK", 936, 2},
    {"GB18030", 54936, 4},
    {"EUC-KR", 949, 2},
    {"Big5", 950, 2},
    {"IBM437", 437, 1},
    {"KOI8-R", 20866, 1},
    {"KOI8-U", 21866, 1},
};

static int my_stricmp(const char *a, const char *b)
{
    while (*a && *b) {
        char ca = *a, cb = *b;
        if (ca >= 'A' && ca <= 'Z') ca = (char)(ca + 32);
        if (cb >= 'A' && cb <= 'Z') cb = (char)(cb + 32);
        if (ca != cb) return ca - cb;
        a++; b++;
    }
    return (unsigned char)*a - (unsigned char)*b;
}

void *ucnv_open(const char *name, UErrorCode *err)
{
    MY_CONV *c;
    size_t i;
    int cp = 0, maxc = 1;
    const char *chosen = NULL;
    if (!name) { if (err) *err = 1; return NULL; }
    for (i = 0; i < sizeof(cp_table) / sizeof(cp_table[0]); i++) {
        if (my_stricmp(name, cp_table[i].icuName) == 0) {
            cp = cp_table[i].codepage;
            maxc = cp_table[i].maxCharSize;
            chosen = cp_table[i].icuName;
            break;
        }
    }
    if (cp == 0) {
        /* accept "cp1256", "windows-1256" variants and pure labels */
        if (name[0] == 'c' || name[0] == 'C') {
            if (name[1] == 'p' || name[1] == 'P') cp = atoi(name + 2);
        }
        if (cp <= 0 && (strstr(name, "1256") || strstr(name, "arabic"))) cp = 1256;
        if (cp <= 0) {
            if (err) *err = 1;
            return NULL;
        }
        maxc = (cp == 65001) ? 4 : ((cp == 932 || cp == 936 || cp == 949 || cp == 950 || cp == 54936) ? 2 : 1);
        chosen = name;
    }
    c = (MY_CONV *)calloc(1, sizeof(MY_CONV));
    if (!c) { if (err) *err = 1; return NULL; }
    c->codepage = cp;
    c->maxCharSize = maxc;
    strncpy(c->name, chosen, 63);
    if (err) *err = 0;
    return (void *)c;
}

void ucnv_close(void *conv) { if (conv) free(conv); }

const char *ucnv_getName(const void *conv, UErrorCode *err)
{
    if (err) *err = 0;
    if (!conv) return NULL;
    return ((const MY_CONV *)conv)->name;
}

const char *ucnv_getStandardName(const char *name, const char *standard, UErrorCode *err)
{
    (void)standard;
    if (err) *err = 0;
    return name;
}

int8_t ucnv_getMaxCharSize(const void *conv)
{
    return conv ? (int8_t)((const MY_CONV *)conv)->maxCharSize : (int8_t)1;
}

void ucnv_reset(void *conv) { (void)conv; }

int32_t ucnv_toUCountPending(const void *conv, UErrorCode *err) { (void)conv; if (err) *err = 0; return 0; }
int32_t ucnv_fromUCountPending(const void *conv, UErrorCode *err) { (void)conv; if (err) *err = 0; return 0; }

void ucnv_setToUCallBack(void *conv, UConverterToUCallback cb, const void *ctx,
                         UConverterToUCallback *oldCb, const void **oldCtx, UErrorCode *err)
{
    MY_CONV *c = (MY_CONV *)conv;
    if (!c) return;
    if (oldCb) *oldCb = c->toCb;
    if (oldCtx) *oldCtx = c->toCtx;
    c->toCb = cb;
    c->toCtx = ctx;
    if (err) *err = 0;
}
void ucnv_getToUCallBack(const void *conv, UConverterToUCallback *cb, const void **ctx)
{
    const MY_CONV *c = (const MY_CONV *)conv;
    if (!c) return;
    if (cb) *cb = c->toCb;
    if (ctx) *ctx = c->toCtx;
}
void ucnv_setFromUCallBack(void *conv, UConverterFromUCallback cb, const void *ctx,
                           UConverterFromUCallback *oldCb, const void **oldCtx, UErrorCode *err)
{
    MY_CONV *c = (MY_CONV *)conv;
    if (!c) return;
    if (oldCb) *oldCb = c->fromCb;
    if (oldCtx) *oldCtx = c->fromCtx;
    c->fromCb = cb;
    c->fromCtx = ctx;
    if (err) *err = 0;
}
void ucnv_getFromUCallBack(const void *conv, UConverterFromUCallback *cb, const void **ctx)
{
    const MY_CONV *c = (const MY_CONV *)conv;
    if (!c) return;
    if (cb) *cb = c->fromCb;
    if (ctx) *ctx = c->fromCtx;
}

/* Replacement callbacks (exported as symbols, as Qt references them) */
void UCNV_TO_U_CALLBACK_SUBSTITUTE(const void *context, struct UConverterToUnicodeArgs *args,
                                   const char *codeUnits, int32_t length, int reason,
                                   UErrorCode *err)
{
    UChar q = 0xFFFD;
    (void)context; (void)codeUnits; (void)length; (void)reason;
    if (args && args->target && args->target < args->targetLimit) {
        *args->target++ = q;
    }
    if (err) *err = 0;
}

__declspec(dllexport) void ucnv_cbToUWriteUChars(struct UConverterToUnicodeArgs *args,
                                                const UChar *src, int32_t len,
                                                int32_t offsetIndex, UErrorCode *err)
{
    int32_t i;
    (void)offsetIndex;
    if (!args || !src) return;
    for (i = 0; i < len; i++) {
        if (args->target < args->targetLimit) *args->target++ = src[i];
    }
    if (err) *err = 0;
}

void UCNV_FROM_U_CALLBACK_SUBSTITUTE(const void *context, struct UConverterFromUnicodeArgs *args,
                                     const UChar *codeUnits, int32_t length, UChar32 codePoint,
                                     int reason, UErrorCode *err)
{
    (void)context; (void)codeUnits; (void)length; (void)codePoint; (void)reason;
    if (args && args->target && args->target < args->targetLimit) {
        *args->target++ = '?';
    }
    if (err) *err = 0;
}

__declspec(dllexport) void ucnv_cbFromUWriteUChars(struct UConverterFromUnicodeArgs *args,
                                                  const UChar **src, const UChar *srcLimit,
                                                  int32_t offsetIndex, UErrorCode *err)
{
    (void)offsetIndex;
    if (!args || !src) return;
    while (*src < srcLimit) {
        if (args->target < args->targetLimit) *args->target++ = '?';
        (*src)++;
    }
    if (err) *err = 0;
}

void ucnv_toUnicode(void *conv, UChar **target, const UChar *targetLimit,
                    const char **source, const char *sourceLimit,
                    int32_t *offsets, UBool flush, UErrorCode *err)
{
    MY_CONV *c = (MY_CONV *)conv;
    (void)flush; (void)offsets;
    if (!c || !target || !source) {
        if (err) *err = 1;
        return;
    }
    if (*source < sourceLimit) {
        int inLen = (int)(sourceLimit - *source);
        int wlen = MultiByteToWideChar((UINT)c->codepage, 0, *source, inLen, NULL, 0);
        if (wlen <= 0) {
            /* invalid sequence: skip one byte and emit replacement */
            if (*target < targetLimit) *(*target)++ = 0xFFFD;
            (*source)++;
            if (err) *err = 0;
            return;
        }
        if ((*target) + wlen > targetLimit) {
            if (err) *err = U_BUFFER_OVERFLOW_ERROR;
            return;
        }
        MultiByteToWideChar((UINT)c->codepage, 0, *source, inLen, *target, wlen);
        *target += wlen;
        *source = sourceLimit;
    }
    if (err) *err = 0;
}

void ucnv_fromUnicode(void *conv, char **target, const char *targetLimit,
                      const UChar **source, const UChar *sourceLimit,
                      int32_t *offsets, UBool flush, UErrorCode *err)
{
    MY_CONV *c = (MY_CONV *)conv;
    (void)flush; (void)offsets;
    if (!c || !target || !source) {
        if (err) *err = 1;
        return;
    }
    if (*source < sourceLimit) {
        int inLen = (int)(sourceLimit - *source);
        int nlen = WideCharToMultiByte((UINT)c->codepage, 0, (const wchar_t *)*source, inLen, NULL, 0, NULL, NULL);
        if (nlen <= 0) {
            if (*target < targetLimit) *(*target)++ = '?';
            (*source)++;
            if (err) *err = 0;
            return;
        }
        if ((*target) + nlen > targetLimit) {
            if (err) *err = U_BUFFER_OVERFLOW_ERROR;
            return;
        }
        WideCharToMultiByte((UINT)c->codepage, 0, (const wchar_t *)*source, inLen, *target, nlen, NULL, NULL);
        *target += nlen;
        *source = sourceLimit;
    }
    if (err) *err = 0;
}

int32_t ucnv_countAvailable(void)
{
    return (int32_t)(sizeof(cp_table) / sizeof(cp_table[0]));
}
const char *ucnv_getAvailableName(int32_t n)
{
    if (n < 0 || n >= (int32_t)(sizeof(cp_table) / sizeof(cp_table[0]))) return NULL;
    return cp_table[n].icuName;
}
#endif /* TARGET_ICUUC */
