
using System.Collections.Generic;

public static class HotConfig
{
    private static readonly string[] AOT_NAMES =
    {
        "mscorlib.dll",
        "MainAOT.dll",
        "Newtonsoft.Json.dll",
        "System.dll",
        "System.Core.dll",
        "UnityEngine.CoreModule.dll",
        "YooAsset.dll",
    };

    public static List<string> GetAOTList()
    {
        // 直接返回文件名列表，不要拼接任何 AOT_DIR！
        return new List<string>(AOT_NAMES);
    }
}