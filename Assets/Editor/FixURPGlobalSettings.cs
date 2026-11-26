
using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class FixURPGlobalSettings
{
    [MenuItem("Tools/URP/Fix Global Settings")]
    public static void Fix()
    {
        Type urpType = null;

        foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            urpType = assembly.GetType(
                "UnityEngine.Rendering.Universal.UniversalRenderPipelineGlobalSettings"
            );

            if (urpType != null)
                break;
        }

        if (urpType == null)
        {
            Debug.LogError("Nie znaleziono klasy URP Global Settings.");
            return;
        }

        MethodInfo ensureMethod = urpType.GetMethod(
            "Ensure",
            BindingFlags.Static | BindingFlags.NonPublic
        );

        if (ensureMethod == null)
        {
            Debug.LogError("Nie znaleziono metody migracji Ensure.");
            return;
        }

        try
        {
            object result = ensureMethod.Invoke(null, new object[] { true });

            if (result == null)
            {
                Debug.LogError("Migracja nie powiod³a siê.");
                return;
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("URP Global Settings: migracja zakoñczona.");
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
    }
}
