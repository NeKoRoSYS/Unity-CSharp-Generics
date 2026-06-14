using UnityEngine;
using System.IO;

public static class RuntimeConsoleListener
{
    public static readonly string logFilePath = Path.Combine(Application.persistentDataPath, "RuntimeLog.txt");

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        File.WriteAllText(logFilePath, "Log Started\n");
        Application.logMessageReceived += HandleLog;
    }

    private static void OnApplicationQuit() => Application.logMessageReceived -= HandleLog;

    private static void HandleLog(string logString, string stackTrace, LogType type)
    {
        string logEntry = $"{System.DateTime.Now}: {logString}\n";
        if (type == LogType.Error || type == LogType.Exception)
            logEntry += $"Stack Trace:\n{stackTrace}\n";
        File.AppendAllText(logFilePath, logEntry);
    }
}
