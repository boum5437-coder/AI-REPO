/* BxmUnlocker Windows 7 launcher (replaces the Nuitka onefile bootstrap) */
#include <windows.h>
#include <stdio.h>
#include <wchar.h>

static void err(const wchar_t *msg) {
    MessageBoxW(NULL, msg, L"BxmUnlocker", MB_ICONERROR);
}

int wmain(int argc, wchar_t **argv) {
    wchar_t exe[MAX_PATH * 4];
    wchar_t dir[MAX_PATH * 4];
    wchar_t dll[MAX_PATH * 4];
    wchar_t tmp[MAX_PATH * 4];
    wchar_t *p;
    HMODULE h;
    typedef int (*run_code_t)(int, wchar_t **, const wchar_t *);
    run_code_t rc;

    if (!GetModuleFileNameW(NULL, exe, MAX_PATH * 4)) { err(L"Cannot locate launcher."); return 1; }
    wcscpy(dir, exe);
    p = wcsrchr(dir, L'\\');
    if (p) *p = 0;

    /* environment expected by the Nuitka compiled payload */
    SetEnvironmentVariableW(L"NUITKA_ONEFILE_DIRECTORY", dir);
    SetEnvironmentVariableW(L"NUITKA_ORIGINAL_ARGV0", exe);

    /* Qt plugin path (Qt6 plugins shipped under PySide6\qt-plugins) */
    swprintf(tmp, MAX_PATH * 4, L"%s\\PySide6\\qt-plugins", dir);
    SetEnvironmentVariableW(L"QT_PLUGIN_PATH", tmp);
    swprintf(tmp, MAX_PATH * 4, L"%s\\PySide6\\qt-plugins\\platforms", dir);
    SetEnvironmentVariableW(L"QT_QPA_PLATFORM_PLUGIN_PATH", tmp);

    /* make the app directory the DLL search root */
    SetDllDirectoryW(dir);

    swprintf(dll, MAX_PATH * 4, L"%s\\Program.dll", dir);
    h = LoadLibraryExW(dll, NULL, LOAD_WITH_ALTERED_SEARCH_PATH);
    if (!h) {
        wchar_t m[1024];
        swprintf(m, 1024, L"Failed to load Program.dll (error %lu).", GetLastError());
        err(m);
        return 1;
    }
    rc = (run_code_t)GetProcAddress(h, "run_code");
    if (!rc) { err(L"Entry point run_code not found."); return 1; }
    return rc(argc, argv, dll);
}
