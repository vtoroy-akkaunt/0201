#define _CRT_SECURE_NO_WARNINGS
#include <windows.h>
#include <tlhelp32.h>
#include <stdio.h>
#include <wchar.h>

SERVICE_STATUS g_ServiceStatus = { 0 };
SERVICE_STATUS_HANDLE g_StatusHandle = NULL;
HANDLE g_ServiceStopEvent = INVALID_HANDLE_VALUE;

const char* LOG_PATH = "C:\\Users\\234912\\source\\repos\\ServiceFile.log";
const wchar_t* TARGET_PROCESS = L"notepad.exe";
const wchar_t* TARGET_PATH = L"C:\\Windows\\System32\\notepad.exe";

void WriteLog(const char* message) {
    FILE* logFile = fopen(LOG_PATH, "a");
    if (logFile != NULL) {
        fprintf(logFile, "%s\n", message);
        fclose(logFile);
    }
}

BOOL IsProcessRunning(const wchar_t* processName) {
    BOOL exists = FALSE;
    PROCESSENTRY32W entry;
    entry.dwSize = sizeof(PROCESSENTRY32W);
    HANDLE snapshot = CreateToolhelp32Snapshot(TH32CS_SNAPPROCESS, 0);
    if (snapshot != INVALID_HANDLE_VALUE) {
        if (Process32FirstW(snapshot, &entry)) {
            do {
                if (_wcsicmp(entry.szExeFile, processName) == 0) {
                    exists = TRUE;
                    break;
                }
            } while (Process32NextW(snapshot, &entry));
        }
        CloseHandle(snapshot);
    }
    return exists;
}

BOOL StartTargetProcess(const wchar_t* appPath) {
    STARTUPINFOW si = { sizeof(si) };
    PROCESS_INFORMATION pi = { 0 };
    wchar_t cmd[MAX_PATH];
    wcsncpy(cmd, appPath, MAX_PATH - 1);
    cmd[MAX_PATH - 1] = L'\0';
    if (CreateProcessW(NULL, cmd, NULL, NULL, FALSE, 0, NULL, NULL, &si, &pi)) {
        CloseHandle(pi.hProcess);
        CloseHandle(pi.hThread);
        return TRUE;
    }
    return FALSE;
}

VOID WINAPI ServiceCtrlHandler(DWORD CtrlCode) {
    switch (CtrlCode) {
    case SERVICE_CONTROL_STOP:
        if (g_ServiceStatus.dwCurrentState != SERVICE_RUNNING) {
            break;
        }
        g_ServiceStatus.dwControlsAccepted = 0;
        g_ServiceStatus.dwCurrentState = SERVICE_STOP_PENDING;
        g_ServiceStatus.dwWin32ExitCode = 0;
        g_ServiceStatus.dwCheckPoint = 4;
        SetServiceStatus(g_StatusHandle, &g_ServiceStatus);
        SetEvent(g_ServiceStopEvent);
        break;
    default:
        break;
    }
}

VOID WINAPI ServiceMain(DWORD argc, LPSTR* argv) {
    char logBuf[128];
    int nCount = 0;

    g_StatusHandle = RegisterServiceCtrlHandlerA("DemoService", ServiceCtrlHandler);
    if (g_StatusHandle == NULL) {
        return;
    }

    g_ServiceStatus.dwServiceType = SERVICE_WIN32_OWN_PROCESS;
    g_ServiceStatus.dwControlsAccepted = 0;
    g_ServiceStatus.dwCurrentState = SERVICE_START_PENDING;
    g_ServiceStatus.dwWin32ExitCode = 0;
    g_ServiceStatus.dwServiceSpecificExitCode = 0;
    g_ServiceStatus.dwCheckPoint = 0;
    SetServiceStatus(g_StatusHandle, &g_ServiceStatus);

    g_ServiceStopEvent = CreateEventA(NULL, TRUE, FALSE, NULL);
    if (g_ServiceStopEvent == NULL) {
        g_ServiceStatus.dwControlsAccepted = 0;
        g_ServiceStatus.dwCurrentState = SERVICE_STOPPED;
        g_ServiceStatus.dwWin32ExitCode = GetLastError();
        g_ServiceStatus.dwCheckPoint = 1;
        SetServiceStatus(g_StatusHandle, &g_ServiceStatus);
        return;
    }

    g_ServiceStatus.dwControlsAccepted = SERVICE_ACCEPT_STOP;
    g_ServiceStatus.dwCurrentState = SERVICE_RUNNING;
    g_ServiceStatus.dwWin32ExitCode = 0;
    g_ServiceStatus.dwCheckPoint = 0;
    SetServiceStatus(g_StatusHandle, &g_ServiceStatus);

    WriteLog("Служба запущена");

    while (WaitForSingleObject(g_ServiceStopEvent, 3000) == WAIT_TIMEOUT) {
        nCount++;
        snprintf(logBuf, sizeof(logBuf), "nCount = %d", nCount);
        WriteLog(logBuf);

        if (IsProcessRunning(TARGET_PROCESS)) {
            WriteLog("Приложение: запущено");
        }
        else {
            WriteLog("Приложение: не запущено");
            if (StartTargetProcess(TARGET_PATH)) {
                WriteLog("Приложение: перезапущено");
            }
        }
    }

    WriteLog("Служба остановлена");
    CloseHandle(g_ServiceStopEvent);

    g_ServiceStatus.dwControlsAccepted = 0;
    g_ServiceStatus.dwCurrentState = SERVICE_STOPPED;
    g_ServiceStatus.dwWin32ExitCode = 0;
    g_ServiceStatus.dwCheckPoint = 3;
    SetServiceStatus(g_StatusHandle, &g_ServiceStatus);
}

int main(void) {
    char serviceName[] = "DemoService";
    char logBuf[128];
    SERVICE_TABLE_ENTRYA ServiceTable[] = {
        { serviceName, (LPSERVICE_MAIN_FUNCTIONA)ServiceMain },
        { NULL, NULL }
    };

    if (StartServiceCtrlDispatcherA(ServiceTable) == FALSE) {
        DWORD err = GetLastError();
        snprintf(logBuf, sizeof(logBuf), "Ошибка старта диспетчера служб: %lu", err);
        WriteLog(logBuf);
        return (int)err;
    }

    return 0;
}
