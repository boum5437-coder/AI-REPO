import json, os, subprocess
W='work'
imp=json.load(open(f'{W}/imports.json'))
OUT='shims'; os.makedirs(OUT, exist_ok=True)

MISSING = {
 'kernel32.dll': {'AddDllDirectory','RemoveDllDirectory','PssQuerySnapshot','PssFreeSnapshot',
   'PssCaptureSnapshot','CopyFile2','GetCurrentPackageFullName','SetThreadInformation',
   'SetThreadDescription','ResolveDelayLoadedAPI'},
 'user32.dll': {'AdjustWindowRectExForDpi','SetDisplayAutoRotationPreferences','GetPointerDeviceRects',
   'SkipPointerFrameMessages','GetPointerPenInfoHistory','GetPointerPenInfo','GetPointerFrameTouchInfoHistory',
   'GetPointerFrameTouchInfo','GetPointerType','GetDpiForWindow','GetSystemMetricsForDpi',
   'SetProcessDpiAwarenessContext','EnableNonClientDpiScaling','IsValidDpiAwarenessContext',
   'AreDpiAwarenessContextsEqual','GetWindowDpiAwarenessContext','GetThreadDpiAwarenessContext',
   'SystemParametersInfoForDpi','GetPointerInfo','SetCoalescableTimer'},
 'dxgi.dll': {'CreateDXGIFactory2'},
 'dnsapi.dll': {'DnsQueryEx','DnsWriteQuestionToBuffer_W','DnsExtractRecordsFromMessage_W'},
 'iphlpapi.dll': {'GetIfTable2Ex','if_nametoindex','if_indextoname','FreeMibTable','GetIfEntry2'},
 'uiautomationcore.dll': {'UiaRaiseNotificationEvent'},
}
PATCH = {
 'w7k32.dll': ('kernel32.dll', ['python312.dll','qt6core.dll','qt6pdf.dll','qt6gui.dll','qt6widgets.dll']),
 'w7u32.dll': ('user32.dll', ['qt6core.dll','qt6gui.dll','qt6widgets.dll',
                              'PySide6/qt-plugins/platforms/qwindows.dll',
                              'PySide6/qt-plugins/platforms/qdirect2d.dll']),
 'w7dx.dll': ('dxgi.dll', ['qt6gui.dll']),
 'w7dns.dll': ('dnsapi.dll', ['qt6network.dll']),
 'w7iphl.dll': ('iphlpapi.dll', ['_socket.pyd','psutil/_psutil_windows.pyd','qt6network.dll']),
 'w7uia.dll': ('uiautomationcore.dll', ['PySide6/qt-plugins/platforms/qwindows.dll',
                                        'PySide6/qt-plugins/platforms/qdirect2d.dll']),
}
FORWARD_TO = {
 'kernel32.dll':'KERNEL32','user32.dll':'USER32','dxgi.dll':'DXGI',
 'dnsapi.dll':'DNSAPI','iphlpapi.dll':'IPHLPAPI','uiautomationcore.dll':'UIAutomationCore',
}

def build(lib, entries, defines):
    dpath=f'{OUT}/{lib}.def'
    with open(dpath,'w') as fh:
        fh.write(f'LIBRARY {lib}\nEXPORTS\n'+"\n".join(entries)+"\n")
    out=f'{OUT}/{lib}'
    r=subprocess.run(['x86_64-w64-mingw32-gcc','-shared','-O2','-s','-o',out,'src/shim.c',dpath,'-lgdi32','-luser32']+defines.split(),
                     capture_output=True, text=True)
    ok = r.returncode==0 and os.path.exists(out)
    print(('OK   ' if ok else 'FAIL ')+lib, os.path.getsize(out) if ok else '')
    if not ok: print(r.stderr[:2500])
    return ok

# ---- 1) patched-name shims (w7*.dll) with forwarding ----
for lib,(dl,files) in PATCH.items():
    names=set()
    for f,d in imp.items():
        if f in files:
            for k,ns in d.items():
                if k.lower()==dl: names.update(n for n in ns if not n.startswith('ord_'))
    miss=MISSING[dl]
    entries=[]
    for n in sorted(names|miss):
        entries.append(f'{n} = my_{n}' if n in miss else f'{n} = {FORWARD_TO[dl]}.{n}')
    build(lib, entries, '-DTARGET_SHIM=1')

# ---- 2) api-set / special shims : every export is our own impl ----
API_SHIMS = {
 'api-ms-win-core-path-l1-1-0.dll': ('-DTARGET_PATHCCH=1', ['PathCchCombineEx','PathCchSkipRoot']),
 'api-ms-win-core-synch-l1-2-0.dll': ('-DTARGET_SYNCH12=1', ['WaitOnAddress','WakeByAddressAll','WakeByAddressSingle']),
 'api-ms-win-core-winrt-l1-1-0.dll': ('-DTARGET_WINRT=1', ['RoGetActivationFactory']),
 'api-ms-win-core-winrt-string-l1-1-0.dll': ('-DTARGET_WINRT=1',
      ['WindowsCreateStringReference','WindowsDeleteString','WindowsGetStringLen',
       'WindowsGetStringRawBuffer','WindowsCreateString']),
 'api-ms-win-shcore-scaling-l1-1-1.dll': ('-DTARGET_SHSCALING=1', ['GetDpiForMonitor','GetScaleFactorForMonitor']),
 'bcryptprimitives.dll': ('-DTARGET_BCRYPTPRIM=1', ['ProcessPrng']),
 'd3d12.dll': ('-DTARGET_D3D12=1',
      ['D3D12SerializeVersionedRootSignature','D3D12SerializeRootSignature',
       'D3D12CreateRootSignatureDeserializer','D3D12CreateVersionedRootSignatureDeserializer',
       'D3D12EnableExperimentalFeatures','D3D12GetDebugInterface','D3D12CreateDevice',
       'D3D12GetInterface','GetBehaviorValue','D3D12CoreCreateLayeredDevice']),
}
for lib,(dfn,funcs) in API_SHIMS.items():
    build(lib, [f'{n} = my_{n}' for n in funcs], dfn)

# ---- 3) icuuc.dll : 20 symbols Qt needs ----
icu = sorted({n for f,d in imp.items() for k,ns in d.items()
              if k.lower()=='icuuc.dll' for n in ns if not n.startswith('ord_')})
entries=[]
for n in icu:
    entries.append(n if n.startswith(('ucnv_','UCNV_')) else f'{n} = {n}')
build('icuuc.dll', entries, '-DTARGET_ICUUC=1')
