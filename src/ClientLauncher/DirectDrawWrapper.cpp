#include <windows.h>
#include <ddraw.h>
#include <d3d.h>
#include <cstdio>

// Original DirectDraw function pointers
typedef HRESULT(WINAPI* DirectDrawCreateProc)(GUID FAR* lpGUID, LPDIRECTDRAW FAR* lplpDD, IUnknown FAR* pUnkOuter);
DirectDrawCreateProc pOriginalDirectDrawCreate = nullptr;

// Hook for IDirectDraw interface
class DirectDrawHook : public IDirectDraw
{
private:
    IDirectDraw* m_pOriginal;
    ULONG m_refCount;

public:
    DirectDrawHook(IDirectDraw* pOriginal) : m_pOriginal(pOriginal), m_refCount(1) {}

    // IUnknown methods
    HRESULT STDMETHODCALLTYPE QueryInterface(REFIID riid, void** ppvObject) override
    {
        return m_pOriginal->QueryInterface(riid, ppvObject);
    }

    ULONG STDMETHODCALLTYPE AddRef(void) override
    {
        return ++m_refCount;
    }

    ULONG STDMETHODCALLTYPE Release(void) override
    {
        if (--m_refCount == 0)
        {
            delete this;
            return 0;
        }
        return m_refCount;
    }

    // IDirectDraw methods - key method for fullscreen fix
    HRESULT STDMETHODCALLTYPE SetCooperativeLevel(HWND hwnd, DWORD dwFlags) override
    {
        // Remove fullscreen exclusive flag, force windowed mode
        DWORD modifiedFlags = dwFlags;
        if (dwFlags & DDSCL_FULLSCREEN)
        {
            modifiedFlags &= ~DDSCL_FULLSCREEN;
            modifiedFlags |= DDSCL_NORMAL;
        }

        OutputDebugStringA("[DDraw Hook] SetCooperativeLevel called - forcing windowed mode\n");
        return m_pOriginal->SetCooperativeLevel(hwnd, modifiedFlags);
    }

    // Delegate other methods
    HRESULT STDMETHODCALLTYPE CreateSurface(LPDDSURFACEDESC lpDDSurfaceDesc, LPDIRECTDRAWSURFACE FAR* lplpDDSurface, IUnknown FAR* pUnkOuter) override
    {
        return m_pOriginal->CreateSurface(lpDDSurfaceDesc, lplpDDSurface, pUnkOuter);
    }

    HRESULT STDMETHODCALLTYPE CreatePalette(DWORD dwFlags, LPPALETTEENTRY lpColorTable, LPDIRECTDRAWPALETTE FAR* lplpDDPalette, IUnknown FAR* pUnkOuter) override
    {
        return m_pOriginal->CreatePalette(dwFlags, lpColorTable, lplpDDPalette, pUnkOuter);
    }

    HRESULT STDMETHODCALLTYPE CreateClipper(DWORD dwFlags, LPDIRECTDRAWCLIPPER FAR* lplpDDClipper, IUnknown FAR* pUnkOuter) override
    {
        return m_pOriginal->CreateClipper(dwFlags, lplpDDClipper, pUnkOuter);
    }

    HRESULT STDMETHODCALLTYPE DuplicateSurface(LPDIRECTDRAWSURFACE lpDDSurface, LPDIRECTDRAWSURFACE FAR* lplpDupSurface) override
    {
        return m_pOriginal->DuplicateSurface(lpDDSurface, lplpDupSurface);
    }

    HRESULT STDMETHODCALLTYPE EnumDisplayModes(DWORD dwFlags, LPDDSURFACEDESC lpDDSurfaceDesc, LPVOID lpContext, LPDDENUMMODESCALLBACK lpEnumModesCallback) override
    {
        return m_pOriginal->EnumDisplayModes(dwFlags, lpDDSurfaceDesc, lpContext, lpEnumModesCallback);
    }

    HRESULT STDMETHODCALLTYPE EnumSurfaces(DWORD dwFlags, LPDDSURFACEDESC lpDDSD, LPVOID lpContext, LPDDENUMSURFACESCALLBACK lpEnumSurfacesCallback) override
    {
        return m_pOriginal->EnumSurfaces(dwFlags, lpDDSD, lpContext, lpEnumSurfacesCallback);
    }

    HRESULT STDMETHODCALLTYPE FlipToGDISurface(void) override
    {
        return m_pOriginal->FlipToGDISurface();
    }

    HRESULT STDMETHODCALLTYPE GetCaps(LPDDCAPS lpDDCaps1, LPDDCAPS lpDDCaps2) override
    {
        return m_pOriginal->GetCaps(lpDDCaps1, lpDDCaps2);
    }

    HRESULT STDMETHODCALLTYPE GetDisplayMode(LPDDSURFACEDESC lpDDSurfaceDesc) override
    {
        return m_pOriginal->GetDisplayMode(lpDDSurfaceDesc);
    }

    HRESULT STDMETHODCALLTYPE GetFourCCCodes(LPDWORD lpNumCodes, LPDWORD lpCodes) override
    {
        return m_pOriginal->GetFourCCCodes(lpNumCodes, lpCodes);
    }

    HRESULT STDMETHODCALLTYPE GetMonitorFrequency(LPDWORD lpdwFrequency) override
    {
        return m_pOriginal->GetMonitorFrequency(lpdwFrequency);
    }

    HRESULT STDMETHODCALLTYPE GetScanLine(LPDWORD lpdwScanLine) override
    {
        return m_pOriginal->GetScanLine(lpdwScanLine);
    }

    HRESULT STDMETHODCALLTYPE GetVerticalBlankStatus(LPBOOL lpbIsInVB) override
    {
        return m_pOriginal->GetVerticalBlankStatus(lpbIsInVB);
    }

    HRESULT STDMETHODCALLTYPE Initialize(GUID FAR* lpGUID) override
    {
        return m_pOriginal->Initialize(lpGUID);
    }

    HRESULT STDMETHODCALLTYPE RestoreAllSurfaces(void) override
    {
        return m_pOriginal->RestoreAllSurfaces();
    }

    HRESULT STDMETHODCALLTYPE SetDisplayMode(DWORD dwWidth, DWORD dwHeight, DWORD dwBPP) override
    {
        return m_pOriginal->SetDisplayMode(dwWidth, dwHeight, dwBPP);
    }

    HRESULT STDMETHODCALLTYPE WaitForVerticalBlank(DWORD dwFlags, HANDLE hEvent) override
    {
        return m_pOriginal->WaitForVerticalBlank(dwFlags, hEvent);
    }

    HRESULT STDMETHODCALLTYPE GetAvailableVidMem(LPDDSCAPS lpDDSCaps, LPDWORD lpdwTotal, LPDWORD lpdwFree) override
    {
        return m_pOriginal->GetAvailableVidMem(lpDDSCaps, lpdwTotal, lpdwFree);
    }

    HRESULT STDMETHODCALLTYPE GetGDISurface(LPDIRECTDRAWSURFACE FAR* lplpGDISurface) override
    {
        return m_pOriginal->GetGDISurface(lplpGDISurface);
    }

    HRESULT STDMETHODCALLTYPE RestoreSurface(void) override
    {
        return m_pOriginal->RestoreSurface();
    }

    HRESULT STDMETHODCALLTYPE Compact(void) override
    {
        return m_pOriginal->Compact();
    }

    HRESULT STDMETHODCALLTYPE GetSurfaceFromDC(HDC hdc, LPDIRECTDRAWSURFACE FAR* lplpDDSurface) override
    {
        return m_pOriginal->GetSurfaceFromDC(hdc, lplpDDSurface);
    }

    HRESULT STDMETHODCALLTYPE RestoreDisplay(void) override
    {
        return m_pOriginal->RestoreDisplay();
    }

    HRESULT STDMETHODCALLTYPE WaitForVerticalBlank(DWORD dwFlags) override
    {
        return m_pOriginal->WaitForVerticalBlank(dwFlags, nullptr);
    }
};

// Hook for DirectDrawCreate
HRESULT WINAPI HookedDirectDrawCreate(GUID FAR* lpGUID, LPDIRECTDRAW FAR* lplpDD, IUnknown FAR* pUnkOuter)
{
    HRESULT hr = pOriginalDirectDrawCreate(lpGUID, lplpDD, pUnkOuter);
    
    if (SUCCEEDED(hr) && lplpDD != nullptr)
    {
        // Wrap the original DirectDraw with our hook
        IDirectDraw* pOriginal = *lplpDD;
        *lplpDD = new DirectDrawHook(pOriginal);
        OutputDebugStringA("[DDraw Hook] DirectDrawCreate hooked successfully\n");
    }

    return hr;
}

// DLL Entry Point
BOOL APIENTRY DllMain(HMODULE hModule, DWORD ul_reason_for_call, LPVOID lpReserved)
{
    if (ul_reason_for_call == DLL_PROCESS_ATTACH)
    {
        // Load the real ddraw.dll from system32
        HMODULE hRealDDraw = LoadLibraryA("C:\\Windows\\System32\\ddraw.dll");
        
        if (hRealDDraw)
        {
            pOriginalDirectDrawCreate = (DirectDrawCreateProc)GetProcAddress(hRealDDraw, "DirectDrawCreate");
            OutputDebugStringA("[DDraw Hook] DirectDraw wrapper loaded\n");
        }
    }
    return TRUE;
}

// Export DirectDrawCreate for the wrapper
extern "C"
{
    __declspec(dllexport) HRESULT WINAPI DirectDrawCreate(GUID FAR* lpGUID, LPDIRECTDRAW FAR* lplpDD, IUnknown FAR* pUnkOuter)
    {
        return HookedDirectDrawCreate(lpGUID, lplpDD, pUnkOuter);
    }
}

